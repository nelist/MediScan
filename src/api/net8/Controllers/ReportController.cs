using Microsoft.AspNetCore.Mvc;
using MediScan.Api.DTOs;
using MediScan.Api.Services;
using MediScan.Api.Middleware;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/report")]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly IAnalysisService _analysisService;

    public ReportController(IReportService reportService, IAnalysisService analysisService)
    {
        _reportService = reportService;
        _analysisService = analysisService;
    }

    [HttpGet("list")]
    public async Task<ApiResponse<List<ReportListDto>>> GetList([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<List<ReportListDto>>.Error(401, "请先登录");

        var result = await _analysisService.GetHistoryAsync(userId.Value, page, limit);
        return ApiResponse<List<ReportListDto>>.Success(result);
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<ReportDetailDto>> GetDetail(int id)
    {
        var result = await _reportService.GetReportDetailAsync(id);
        if (result == null)
            return ApiResponse<ReportDetailDto>.Error(404, "报告不存在");
        return ApiResponse<ReportDetailDto>.Success(result);
    }

    [HttpPost("export/{id}")]
    public async Task<IActionResult> ExportPdf(int id)
    {
        var pdf = await _reportService.ExportPdfAsync(id);
        return File(pdf, "application/pdf", $"report_{id}.pdf");
    }

    [HttpPost("share/{id}")]
    public async Task<ApiResponse<object>> Share(int id)
    {
        var shareLink = await _reportService.GenerateShareLinkAsync(id);
        return ApiResponse<object>.Success(new { shareLink });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out var id))
            return id;
        return null;
    }
}
