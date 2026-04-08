using Microsoft.AspNetCore.Mvc;
using MediScan.Api.DTOs;
using MediScan.Api.Services;
using MediScan.Api.Middleware;
using Supabase;
using System.Text.Json;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/analysis")]
public class AnalysisController : ControllerBase
{
    private readonly IAnalysisService _analysisService;
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;

    public AnalysisController(IAnalysisService analysisService, ISupabaseService supabaseService, IConfiguration config)
    {
        _analysisService = analysisService;
        _supabaseService = supabaseService;
        _config = config;
    }

    private Client _supabase => _supabaseService.Client;

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out var id))
            return id;
        return null;
    }

    [HttpPost("start")]
    public async Task<ApiResponse<AnalysisResultDto>> StartAnalysis([FromBody] StartAnalysisRequest request)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<AnalysisResultDto>.Error(401, "请先登录");

        if (request.ImageUrls == null || request.ImageUrls.Count == 0)
            return ApiResponse<AnalysisResultDto>.Error(400, "请上传影像图片");

        try
        {
            var result = await _analysisService.StartAnalysisAsync(userId.Value, request);
            return ApiResponse<AnalysisResultDto>.Success(result);
        }
        catch (Exception ex)
        {
            return ApiResponse<AnalysisResultDto>.Error(500, ex.Message);
        }
    }

    [HttpGet("progress/{analysisId}")]
    public async Task<ApiResponse<AnalysisProgressDto>> GetProgress(string analysisId)
    {
        var result = await _analysisService.GetProgressAsync(analysisId);
        return ApiResponse<AnalysisProgressDto>.Success(result);
    }

    [HttpGet("result/{reportId}")]
    public async Task<ApiResponse<AnalysisResultDto>> GetResult(int reportId)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<AnalysisResultDto>.Error(401, "请先登录");

        var result = await _analysisService.GetResultAsync(reportId);
        if (result == null)
            return ApiResponse<AnalysisResultDto>.Error(404, "报告不存在");

        return ApiResponse<AnalysisResultDto>.Success(result);
    }

    [HttpGet("history")]
    public async Task<ApiResponse<List<ReportListDto>>> GetHistory([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<List<ReportListDto>>.Error(401, "请先登录");

        var result = await _analysisService.GetHistoryAsync(userId.Value, page, limit);
        return ApiResponse<List<ReportListDto>>.Success(result);
    }

    [HttpPost("ocr")]
    public async Task<ApiResponse<OcrResultDto>> OcrRecognition([FromBody] OcrRequest request)
    {
        await Task.Delay(100);
        return ApiResponse<OcrResultDto>.Success(new OcrResultDto
        {
            Success = true,
            Text = "OCR识别功能开发中"
        });
    }

    [HttpPost("delete/{reportId}")]
    public async Task<ApiResponse> DeleteAnalysis(int reportId)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse.Error(401, "请先登录");

        var reportResult = await _supabase.From<MediScan.Api.Models.AnalysisReport>()
            .Where(x => x.Id == reportId && x.UserId == userId.Value)
            .Get();

        var report = reportResult.Models.FirstOrDefault();
        if (report == null)
            return ApiResponse.Error(404, "报告不存在");

        await _supabase.From<MediScan.Api.Models.AnalysisReport>().Delete(report);
        return ApiResponse.Success("删除成功");
    }
}

public class OcrRequest
{
    public int ImageId { get; set; }
}

public class OcrResultDto
{
    public bool Success { get; set; }
    public string? Text { get; set; }
}
