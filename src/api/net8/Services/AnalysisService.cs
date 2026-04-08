using System.Text;
using System.Text.Json;
using Supabase;
using MediScan.Api.DTOs;
using MediScan.Api.Models;

namespace MediScan.Api.Services;

public interface IAnalysisService
{
    Task<AnalysisResultDto> StartAnalysisAsync(int userId, StartAnalysisRequest request);
    Task<AnalysisProgressDto> GetProgressAsync(string analysisId);
    Task<AnalysisResultDto?> GetResultAsync(int reportId);
    Task<List<ReportListDto>> GetHistoryAsync(int userId, int page, int limit);
    Task StreamOpenAIAnalysisAsync(Stream output, string apiKey, string model, string imageUrl, string type, Func<AnalysisParseResult, Task>? onComplete = null);
    Task<string> AnalyzeAndSaveAsync(string apiKey, string model, string imageUrl, string type);
    AnalysisParseResult ParseAnalysisResult(string rawResult);
}

public class AnalysisService : IAnalysisService
{
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;
    private static readonly Dictionary<string, AnalysisProgress> _progress = new();

    public AnalysisService(ISupabaseService supabaseService, IConfiguration config)
    {
        _supabaseService = supabaseService;
        _config = config;
        _httpClient = new HttpClient();
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<AnalysisResultDto> StartAnalysisAsync(int userId, StartAnalysisRequest request)
    {
        var userResult = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();
        var user = userResult.Models.FirstOrDefault();

        if (user == null)
            throw new Exception("用户不存在");

        if (user.Balance <= 0 && user.FreeTimes <= 0)
            throw new Exception("余额不足，请先充值");

        var report = new AnalysisReport
        {
            UserId = userId,
            Type = request.Type,
            CheckPart = request.CheckPart,
            CheckTime = request.CheckTime,
            Remarks = request.Remarks,
            Status = 1
        };

        var insertResult = await _supabase.From<AnalysisReport>().Insert(report);
        var insertedReport = insertResult.Models.FirstOrDefault();
        
        if (insertedReport == null || insertedReport.Id == 0)
            throw new Exception("创建报告失败");

        foreach (var url in request.ImageUrls)
        {
            var image = new ReportImage
            {
                ReportId = insertedReport.Id,
                Url = url,
                UploadTime = DateTime.Now
            };
            await _supabase.From<ReportImage>().Insert(image);
        }

        if (user.Balance > 0)
        {
            user.Balance--;
        }
        else
        {
            user.FreeTimes--;
        }
        await _supabase.From<User>().Update(user);

        var analysisId = $"analysis_{insertedReport.Id}_{DateTime.Now.Ticks}";
        _progress[analysisId] = new AnalysisProgress
        {
            ReportId = insertedReport.Id,
            Progress = 0,
            Status = "processing"
        };

        _ = Task.Run(async () => await ProcessAnalysisWithOpenAIAsync(analysisId, request.ImageUrls, request.Type, request.ModelTier));

        return new AnalysisResultDto
        {
            AnalysisId = analysisId,
            Id = insertedReport.Id,
            Type = insertedReport.Type,
            RiskLevel = "processing"
        };
    }

    private async Task ProcessAnalysisWithOpenAIAsync(string analysisId, List<string> imageUrls, string imageType, string modelTier)
    {
        if (!_progress.TryGetValue(analysisId, out var progress))
            return;

        try
        {
            progress.Progress = 10;
            await Task.Delay(500);

            var imageUrl = imageUrls.FirstOrDefault();
            if (string.IsNullOrEmpty(imageUrl))
            {
                throw new Exception("未找到图片");
            }

            progress.Progress = 30;
            await Task.Delay(500);

            var apiKey = _config["OpenAI:ApiKey"];
            var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("未配置OpenAI API Key");
            }

            var model = GetModelForTier(modelTier);
            var analysisResult = await CallOpenAIAsync(baseUrl, apiKey, model, imageUrl, imageType);

            progress.Progress = 70;
            await Task.Delay(500);

            var parsedResult = ParseAnalysisResult(analysisResult);

            progress.Progress = 90;
            await Task.Delay(500);

            var reportResult = await _supabase.From<AnalysisReport>()
                .Where(x => x.Id == progress.ReportId)
                .Get();
            var report = reportResult.Models.FirstOrDefault();

            if (report != null)
            {
                report.Status = 2;
                report.RiskLevel = parsedResult.RiskLevel;
                report.Findings = parsedResult.Findings;
                report.Diagnosis = parsedResult.Diagnosis;
                report.HomeCare = parsedResult.HomeCare;
                report.RecheckAdvice = parsedResult.RecheckAdvice;
                report.HospitalGuide = parsedResult.HospitalGuide;
                report.Terms = JsonSerializer.Serialize(parsedResult.Terms);
                await _supabase.From<AnalysisReport>().Update(report);
            }

            progress.Progress = 100;
            progress.Status = "completed";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OpenAI Analysis Error: {ex.Message}");
            progress.Status = "failed";
            progress.Error = ex.Message;
        }
    }

    private string GetModelForTier(string tier)
    {
        return tier switch
        {
            "basic" => _config["OpenAI:ModelBasic"] ?? "gpt-4o-mini",
            "advanced" => _config["OpenAI:ModelAdvanced"] ?? "gpt-4o",
            "expert" => _config["OpenAI:ModelExpert"] ?? "gpt-4-turbo",
            _ => _config["OpenAI:ModelBasic"] ?? "gpt-4o-mini"
        };
    }

    private async Task<string> CallOpenAIAsync(string baseUrl, string apiKey, string model, string imageUrl, string imageType)
    {
        var systemPrompt = @"你是一位专业的医学影像分析AI助手。请分析用户上传的医疗影像图片，并返回专业的分析结果。

请以JSON格式返回分析结果，包含以下字段：
- riskLevel: 风险等级，0表示低风险，1表示中风险，2表示高风险
- findings: 影像学发现描述
- diagnosis: 综合诊断建议
- homeCare: 居家护理建议
- recheckAdvice: 复查建议
- hospitalGuide: 就医指导
- terms: 医学术语解释列表，每个术语包含name和explanation字段

注意：
1. 这仅供参考，不能替代专业医生的诊断
2. 如果发现严重异常，建议立即就医
3. 请使用专业但易懂的语言描述
4. 如果图片质量不佳或无法分析，请明确说明";

        var userPrompt = $"请分析这张医疗影像图片（类型：{imageType}）：{imageUrl}";

        var requestBody = new
        {
            model = model,
            stream = false,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = new object[]
                    {
                        new { type = "text", text = userPrompt },
                        new { type = "image_url", image_url = new { url = imageUrl } }
                    }
                }
            },
            max_tokens = 2000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"OpenAI API调用失败: {responseBody}");
        }

        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;
        var choices = root.GetProperty("choices");
        var message = choices[0].GetProperty("message");
        var analysisResult = message.GetProperty("content").GetString();

        return analysisResult ?? "";
    }

    private string EscapeJson(string text)
    {
        if (string.IsNullOrEmpty(text))
            return "";
        return text
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "\\r")
            .Replace("\t", "\\t");
    }

    public Task<AnalysisProgressDto> GetProgressAsync(string analysisId)
    {
        if (_progress.TryGetValue(analysisId, out var progress))
        {
            return Task.FromResult(new AnalysisProgressDto
            {
                AnalysisId = analysisId,
                Progress = progress.Progress,
                Status = progress.Status
            });
        }
        
        var parts = analysisId.Split('_');
        if (parts.Length >= 2 && int.TryParse(parts[1], out _))
        {
            return Task.FromResult(new AnalysisProgressDto
            {
                AnalysisId = analysisId,
                Progress = 100,
                Status = "completed"
            });
        }

        return Task.FromResult(new AnalysisProgressDto
        {
            AnalysisId = analysisId,
            Progress = 100,
            Status = "completed"
        });
    }

    public async Task<AnalysisResultDto?> GetResultAsync(int reportId)
    {
        var reportResult = await _supabase.From<AnalysisReport>()
            .Where(x => x.Id == reportId)
            .Get();
        var report = reportResult.Models.FirstOrDefault();

        if (report == null) return null;

        var imagesResult = await _supabase.From<ReportImage>()
            .Where(x => x.ReportId == reportId)
            .Get();
        var images = imagesResult.Models;

        var lesions = string.IsNullOrEmpty(report.Lesions)
            ? new List<LesionDto>()
            : JsonSerializer.Deserialize<List<LesionDto>>(report.Lesions);

        var terms = string.IsNullOrEmpty(report.Terms)
            ? GetDefaultTerms()
            : JsonSerializer.Deserialize<List<TermDto>>(report.Terms);

        var annotations = string.IsNullOrEmpty(report.Annotations)
            ? new List<AnnotationDto>()
            : JsonSerializer.Deserialize<List<AnnotationDto>>(report.Annotations);

        var riskLevelStr = report.RiskLevel switch
        {
            0 => "low",
            1 => "medium",
            2 => "high",
            _ => "low"
        };

        return new AnalysisResultDto
        {
            Id = report.Id,
            Type = report.Type,
            CheckPart = report.CheckPart,
            CheckTime = report.CheckTime,
            RiskLevel = riskLevelStr,
            Findings = report.Findings,
            Diagnosis = report.Diagnosis,
            HomeCare = report.HomeCare,
            RecheckAdvice = report.RecheckAdvice,
            HospitalGuide = report.HospitalGuide,
            Lesions = lesions,
            Terms = terms,
            Annotations = annotations,
            ImageUrl = images.FirstOrDefault()?.Url,
            CreateTime = report.CreateTime
        };
    }

    public async Task StreamOpenAIAnalysisAsync(Stream output, string apiKey, string model, string imageUrl, string type, Func<AnalysisParseResult, Task>? onComplete = null)
    {
        var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";

        var systemPrompt = @"你是一位专业的医学影像分析AI助手。请分析用户上传的医疗影像图片。

重要：请先用自然语言详细分析影像，然后返回一个结构化的JSON分析结果，格式如下：
```json
{
""riskLevel"":0,
""findings"":""影像学发现"",
""diagnosis"":""诊断建议"",
""homeCare"":""居家护理建议"",
""recheckAdvice"":""复查建议"",
""hospitalGuide"":""就医指导""
}
```
风险等级：0表示低风险，1表示中风险，2表示高风险。";

        var userPrompt = $"请分析这张医疗影像图片（类型：{type}）：{imageUrl}";

        var requestBody = new
        {
            model = model,
            stream = true,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = new object[]
                    {
                        new { type = "text", text = userPrompt },
                        new { type = "image_url", image_url = new { url = imageUrl } }
                    }
                }
            },
            max_tokens = 2000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            var errorMsg = $"[ERROR]OpenAI API调用失败: {errorBody}";
            await output.WriteAsync(System.Text.Encoding.UTF8.GetBytes(errorMsg));
            return;
        }

        await using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);
        var fullContent = new System.Text.StringBuilder();

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrEmpty(line))
                continue;

            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6).Trim();
                if (data == "[DONE]")
                    break;

                try
                {
                    using var doc = JsonDocument.Parse(data);
                    var root = doc.RootElement;
                    var choices = root.GetProperty("choices");
                    if (choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0)
                    {
                        var delta = choices[0].GetProperty("delta");
                        if (delta.TryGetProperty("content", out var contentToken))
                        {
                            var chunk = contentToken.GetString();
                            if (!string.IsNullOrEmpty(chunk))
                            {
                                fullContent.Append(chunk);
                                await output.WriteAsync(System.Text.Encoding.UTF8.GetBytes(chunk));
                                await output.FlushAsync();
                            }
                        }
                    }
                }
                catch
                {
                }
            }
        }

        await output.WriteAsync(System.Text.Encoding.UTF8.GetBytes("\n[DONE]"));

        var analysisResult = fullContent.ToString();
        var parsedResult = ParseAnalysisResult(analysisResult);

        if (onComplete != null)
        {
            await onComplete(parsedResult);
        }
    }

    public async Task<string> AnalyzeAndSaveAsync(string apiKey, string model, string imageUrl, string type)
    {
        var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";

        var systemPrompt = @"你是一位专业的医学影像分析AI助手。请分析用户上传的医疗影像图片，直接返回JSON格式分析结果，不要有任何前缀文字，格式如下：
{
""riskLevel"":0,
""findings"":""影像学发现"",
""diagnosis"":""诊断建议"",
""homeCare"":""居家护理建议"",
""recheckAdvice"":""复查建议"",
""hospitalGuide"":""就医指导""
}
风险等级：0表示低风险，1表示中风险，2表示高风险。";

        var userPrompt = $"请分析这张医疗影像图片（类型：{type}）：{imageUrl}";

        var requestBody = new
        {
            model = model,
            stream = false,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = new object[]
                    {
                        new { type = "text", text = userPrompt },
                        new { type = "image_url", image_url = new { url = imageUrl } }
                    }
                }
            },
            max_tokens = 2000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new Exception($"OpenAI API调用失败: {errorBody}");
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;
        var choices = root.GetProperty("choices");
        var message = choices[0].GetProperty("message");
        var result = message.GetProperty("content").GetString();

        return result ?? "";
    }

    public AnalysisParseResult ParseAnalysisResult(string rawResult)
    {
        try
        {
            var result = JsonSerializer.Deserialize<AnalysisParseResult>(rawResult, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return result ?? GetDefaultResult(rawResult);
        }
        catch
        {
            return GetDefaultResult(rawResult);
        }
    }

    private AnalysisParseResult GetDefaultResult(string rawResult)
    {
        return new AnalysisParseResult
        {
            RiskLevel = 0,
            Findings = rawResult,
            Diagnosis = "已完成AI影像分析，建议咨询专业医生获取详细解读。",
            HomeCare = "保持健康生活方式",
            RecheckAdvice = "如有不适，请及时复查",
            HospitalGuide = "建议咨询专业医生",
            Terms = new List<TermItem>()
        };
    }

    private List<TermDto> GetDefaultTerms()
    {
        return new List<TermDto>
        {
            new() { Name = "肺纹理", Explanation = "肺纹理是指肺门向肺野呈放射状分布的条纹状阴影" },
            new() { Name = "纵隔", Explanation = "纵隔是左右肺之间的区域，包含心脏、大血管等重要器官" }
        };
    }

    private async Task<(System.Text.StringBuilder FullContent, List<string> Chunks)> ReadStreamChunksAsync(Stream stream)
    {
        var fullContent = new System.Text.StringBuilder();
        var chunks = new List<string>();
        using var reader = new StreamReader(stream);
        
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrEmpty(line) || !line.StartsWith("data: "))
                continue;

            var data = line.Substring(6).Trim();
            if (data == "[DONE]")
                break;

            try
            {
                using var doc = JsonDocument.Parse(data);
                var root = doc.RootElement;
                var choices = root.GetProperty("choices");
                if (choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0)
                {
                    var delta = choices[0].GetProperty("delta");
                    if (delta.TryGetProperty("content", out var contentToken))
                    {
                        var chunk = contentToken.GetString();
                        if (!string.IsNullOrEmpty(chunk))
                        {
                            fullContent.Append(chunk);
                            chunks.Add(chunk);
                        }
                    }
                }
            }
            catch
            {
                // 忽略解析错误
            }
        }
        
        return (fullContent, chunks);
    }

    public async Task<List<ReportListDto>> GetHistoryAsync(int userId, int page, int limit)
    {
        var reportsResult = await _supabase.From<AnalysisReport>()
            .Where(x => x.UserId == userId)
            .Order(x => x.CreateTime, Supabase.Postgrest.Constants.Ordering.Descending)
            .Range((page - 1) * limit, page * limit - 1)
            .Get();

        var result = new List<ReportListDto>();

        foreach (var report in reportsResult.Models)
        {
            var imagesResult = await _supabase.From<ReportImage>()
                .Where(x => x.ReportId == report.Id)
                .Get();

            var thumbnailUrl = imagesResult.Models.FirstOrDefault()?.ThumbnailUrl 
                ?? imagesResult.Models.FirstOrDefault()?.Url;

            var riskLevelStr = report.RiskLevel switch
            {
                0 => "low",
                1 => "medium",
                2 => "high",
                _ => "low"
            };

            result.Add(new ReportListDto
            {
                Id = report.Id,
                Type = report.Type,
                CheckPart = report.CheckPart,
                RiskLevel = riskLevelStr,
                ThumbnailUrl = thumbnailUrl,
                CreateTime = report.CreateTime
            });
        }

        return result;
    }

    private class AnalysisProgress
    {
        public int ReportId { get; set; }
        public int Progress { get; set; }
        public string Status { get; set; } = "";
        public string? Error { get; set; }
    }
}
