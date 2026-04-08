using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediScan.Api.Services;
using MediScan.Api.DTOs;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    
    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginDto dto)
    {
        try
        {
            var (token, admin) = await _adminService.LoginAsync(dto.Username, dto.Password);
            return Ok(ApiResponse<AdminLoginResponseDto>.Success(new AdminLoginResponseDto
            {
                Token = token,
                Admin = new AdminInfoDto
                {
                    Id = admin.Id,
                    Username = admin.Username,
                    CreateTime = admin.CreateTime
                }
            }, "登录成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("info")]
    public async Task<IActionResult> GetAdminInfo()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var adminId))
        {
            return Ok(ApiResponse.Error(401, "未授权"));
        }
        
        var admin = await _adminService.GetAdminInfoAsync(adminId);
        if (admin == null)
        {
            return Ok(ApiResponse.Error(404, "管理员不存在"));
        }
        
        return Ok(ApiResponse<AdminInfoDto>.Success(admin));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("dashboard/stats")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var stats = await _adminService.GetDashboardStatsAsync();
        return Ok(ApiResponse<DashboardStatsDto>.Success(stats));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<IActionResult> GetUserList([FromQuery] UserListQueryDto query)
    {
        var result = await _adminService.GetUserListAsync(query);
        return Ok(ApiResponse<PagedResultDto<UserListItemDto>>.Success(result));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId}")]
    public async Task<IActionResult> GetUserDetail(int userId)
    {
        var user = await _adminService.GetUserDetailAsync(userId);
        if (user == null)
        {
            return Ok(ApiResponse.Error(404, "用户不存在"));
        }
        
        return Ok(ApiResponse<UserDetailDto>.Success(user));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("users/{userId}/ban")]
    public async Task<IActionResult> ToggleUserBan(int userId, [FromBody] ToggleBanDto dto)
    {
        try
        {
            await _adminService.ToggleUserBanAsync(userId, dto.Banned);
            return Ok(ApiResponse.Success(dto.Banned ? "已封禁" : "已解封"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("reports")]
    public async Task<IActionResult> GetReportList([FromQuery] ReportListQueryDto query)
    {
        var result = await _adminService.GetReportListAsync(query);
        return Ok(ApiResponse<PagedResultDto<ReportListItemDto>>.Success(result));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("reports/{reportId}/delete")]
    public async Task<IActionResult> DeleteReport(int reportId)
    {
        try
        {
            var success = await _adminService.DeleteReportAsync(reportId);
            if (!success)
            {
                return Ok(ApiResponse.Error(404, "报告不存在"));
            }
            
            return Ok(ApiResponse.Success("删除成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("packages")]
    public async Task<IActionResult> GetPackageList()
    {
        var packages = await _adminService.GetPackageListAsync();
        return Ok(ApiResponse<List<PackageConfigDto>>.Success(packages));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("packages")]
    public async Task<IActionResult> CreatePackage([FromBody] CreatePackageDto dto)
    {
        try
        {
            var package = await _adminService.CreatePackageAsync(dto);
            return Ok(ApiResponse.Success(new { Id = package.Id }, "创建成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("packages/{id}")]
    public async Task<IActionResult> UpdatePackage(int id, [FromBody] UpdatePackageDto dto)
    {
        try
        {
            await _adminService.UpdatePackageAsync(id, dto);
            return Ok(ApiResponse.Success("更新成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("packages/{id}/delete")]
    public async Task<IActionResult> DeletePackage(int id)
    {
        try
        {
            await _adminService.DeletePackageAsync(id);
            return Ok(ApiResponse.Success("删除成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("config")]
    public async Task<IActionResult> GetConfig()
    {
        var config = await _adminService.GetConfigAsync();
        return Ok(ApiResponse<FreeQuotaConfigDto>.Success(config));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("config/free-quota")]
    public async Task<IActionResult> UpdateFreeQuotaConfig([FromBody] UpdateFreeQuotaConfigDto dto)
    {
        try
        {
            await _adminService.UpdateFreeQuotaConfigAsync(dto);
            return Ok(ApiResponse.Success("保存成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse.Error(400, ex.Message));
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("recharges")]
    public async Task<IActionResult> GetRechargeList([FromQuery] RechargeListQueryDto query)
    {
        var result = await _adminService.GetRechargeListAsync(query);
        return Ok(ApiResponse<PagedResultDto<RechargeListItemDto>>.Success(result));
    }
}

public class ToggleBanDto
{
    public bool Banned { get; set; }
}
