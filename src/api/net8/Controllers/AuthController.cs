using Microsoft.AspNetCore.Mvc;
using MediScan.Api.DTOs;
using MediScan.Api.Services;
using MediScan.Api.Middleware;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("sendPhoneCode")]
    public async Task<ApiResponse> SendPhoneCode([FromBody] SendCodeRequest request)
    {
        await _authService.SendSmsCodeAsync(request.Phone, request.Type);
        return ApiResponse.Success("验证码已发送");
    }

    [HttpPost("phoneLogin")]
    public async Task<ApiResponse<LoginResponse>> PhoneLogin([FromBody] PhoneLoginRequest request)
    {
        var result = await _authService.PhoneLoginAsync(request);
        return ApiResponse<LoginResponse>.Success(result);
    }

    [HttpPost("sendEmailCode")]
    public async Task<ApiResponse> SendEmailCode([FromBody] SendEmailCodeRequest request)
    {
        await _authService.SendEmailCodeAsync(request.Email, request.Type);
        return ApiResponse.Success("验证码已发送");
    }

    [HttpPost("register/email")]
    public async Task<ApiResponse<RegisterResponse>> EmailRegister([FromBody] EmailRegisterRequest request)
    {
        var result = await _authService.EmailRegisterAsync(request);
        return ApiResponse<RegisterResponse>.Success(result);
    }

    [HttpPost("login/email")]
    public async Task<ApiResponse<LoginResponse>> EmailLogin([FromBody] EmailLoginRequest request)
    {
        var result = await _authService.EmailLoginAsync(request);
        return ApiResponse<LoginResponse>.Success(result);
    }

    [HttpPost("login/wechat")]
    public async Task<ApiResponse<LoginResponse>> WechatLogin([FromBody] WechatLoginRequest request)
    {
        var result = await _authService.WechatLoginAsync(request.Code);
        return ApiResponse<LoginResponse>.Success(result);
    }

    [HttpGet("userInfo")]
    public async Task<ApiResponse<UserInfoDto>> GetUserInfo()
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<UserInfoDto>.Error(401, "未登录");

        var user = await _authService.GetUserInfoAsync(userId.Value);
        if (user == null)
            return ApiResponse<UserInfoDto>.Error(404, "用户不存在");

        return ApiResponse<UserInfoDto>.Success(user);
    }

    [HttpGet("accountInfo")]
    public async Task<ApiResponse<AccountInfoDto>> GetAccountInfo()
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<AccountInfoDto>.Error(401, "未登录");

        var account = await _authService.GetAccountInfoAsync(userId.Value);
        if (account == null)
            return ApiResponse<AccountInfoDto>.Error(404, "用户不存在");

        return ApiResponse<AccountInfoDto>.Success(account);
    }

    [HttpPost("updateProfile")]
    public async Task<ApiResponse> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse.Error(401, "未登录");

        await _authService.UpdateProfileAsync(userId.Value, request);
        return ApiResponse.Success("更新成功");
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out var id))
            return id;
        return null;
    }
}
