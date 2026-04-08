using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MediScan.Api.DTOs;

public class StartAnalysisRequest
{
    public List<string> ImageUrls { get; set; }
    
    public string Type { get; set; } = "CT";
    
    public string ModelTier { get; set; } = "basic";
    
    public string? CheckPart { get; set; }
    
    public string? Remarks { get; set; }
    
    [JsonConverter(typeof(DateTimeConverter))]
    public DateTime? CheckTime { get; set; }
}

public class DateTimeConverter : System.Text.Json.Serialization.JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;
        
        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();
            if (string.IsNullOrEmpty(value))
                return null;
            if (DateTime.TryParse(value, out var dt))
                return dt;
        }
        
        return null;
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(value.Value.ToString("o"));
        else
            writer.WriteNullValue();
    }
}

public class AnalysisProgressDto
{
    public string AnalysisId { get; set; }
    public int Progress { get; set; }
    public string Status { get; set; }
    public string? Error { get; set; }
}

public class AnalysisResultDto
{
    public string? AnalysisId { get; set; }
    public int Id { get; set; }
    public string Type { get; set; }
    public string? CheckPart { get; set; }
    public DateTime? CheckTime { get; set; }
    public string RiskLevel { get; set; }
    public string? Findings { get; set; }
    public string? Diagnosis { get; set; }
    public string? HomeCare { get; set; }
    public string? RecheckAdvice { get; set; }
    public string? HospitalGuide { get; set; }
    public List<LesionDto>? Lesions { get; set; }
    public List<TermDto>? Terms { get; set; }
    public List<AnnotationDto>? Annotations { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreateTime { get; set; }
}

public class LesionDto
{
    public string Name { get; set; }
    public int Count { get; set; } = 1;
    public string? Location { get; set; }
    public string? Size { get; set; }
    public string? Morphology { get; set; }
}

public class TermDto
{
    public string Name { get; set; }
    public string Explanation { get; set; }
}

public class AnnotationDto
{
    public double X { get; set; }
    public double Y { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}

public class ReportListDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string? CheckPart { get; set; }
    public string RiskLevel { get; set; }
    public string? ThumbnailUrl { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ReportDetailDto : AnalysisResultDto
{
    public string? Remarks { get; set; }
    public List<ReportImageDto> Images { get; set; }
}

public class ReportImageDto
{
    public int Id { get; set; }
    public string Url { get; set; }
    public string? ThumbnailUrl { get; set; }
}

public class AnalysisParseResult
{
    public int RiskLevel { get; set; }
    public string Findings { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string HomeCare { get; set; } = "";
    public string RecheckAdvice { get; set; } = "";
    public string HospitalGuide { get; set; } = "";
    public List<TermItem> Terms { get; set; } = new();
}

public class TermItem
{
    public string Name { get; set; } = "";
    public string Explanation { get; set; } = "";
}
