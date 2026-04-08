using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Supabase;
using MediScan.Api.DTOs;
using MediScan.Api.Models;

namespace MediScan.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> PhoneLoginAsync(PhoneLoginRequest request);
    Task<RegisterResponse> EmailRegisterAsync(EmailRegisterRequest request);
    Task<LoginResponse> EmailLoginAsync(EmailLoginRequest request);
    Task<LoginResponse> WechatLoginAsync(string code);
    Task<UserInfoDto?> GetUserInfoAsync(int userId);
    Task<AccountInfoDto?> GetAccountInfoAsync(int userId);
    Task UpdateProfileAsync(int userId, UpdateProfileRequest request);
    Task SendSmsCodeAsync(string phone, string type);
    Task SendEmailCodeAsync(string email, string type);
}

public class AuthService : IAuthService
{
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;
    private readonly ISmsService _smsService;

    public AuthService(ISupabaseService supabaseService, IConfiguration config, ISmsService smsService)
    {
        _supabaseService = supabaseService;
        _config = config;
        _smsService = smsService;
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<LoginResponse> PhoneLoginAsync(PhoneLoginRequest request)
    {
        var codeValid = await _smsService.ValidateCodeAsync(request.Phone, request.Code, "login");
        if (!codeValid)
            throw new Exception("验证码错误或已过期");

        var result = await _supabase.From<User>()
            .Where(x => x.Phone == request.Phone)
            .Get();

        User? response = result.Models.FirstOrDefault();

        if (response == null)
        {
            var freeCount = await GetFreeCountAsync();
            var random = new Random();
            response = new User
            {
                Phone = request.Phone,
                Nickname = $"用户{random.Next(1000, 9999)}",
                FreeTimes = freeCount,
                LastFreeTimeReset = DateTime.Now,
                CreateTime = DateTime.Now
            };
            await _supabase.From<User>().Insert(response);
        }

        response.LastLoginTime = DateTime.Now;
        response.Token = GenerateToken(response);
        response.TokenExpireTime = DateTime.Now.AddDays(7);
        await _supabase.From<User>().Update(response);

        return new LoginResponse
        {
            Token = response.Token,
            User = MapToUserInfo(response)
        };
    }

    public async Task<RegisterResponse> EmailRegisterAsync(EmailRegisterRequest request)
    {
        try
        {
            await _supabase.Auth.SignUp(request.Email, request.Password);

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                Nickname = $"用户{new Random().Next(1000, 9999)}",
                FreeTimes = await GetFreeCountAsync(),
                LastFreeTimeReset = DateTime.Now,
                CreateTime = DateTime.Now
            };
            await _supabase.From<User>().Insert(user);

            return new RegisterResponse
            {
                Message = "注册成功，请前往邮箱验证后登录"
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"注册失败: {ex.Message}");
        }
    }

    public async Task<LoginResponse> EmailLoginAsync(EmailLoginRequest request)
    {
        try
        {
            var session = await _supabase.Auth.SignIn(request.Email, request.Password);

            if (session == null)
                throw new Exception("邮箱或密码错误");

            var result = await _supabase.From<User>()
                .Where(x => x.Email == request.Email)
                .Get();

            var user = result.Models.FirstOrDefault();

            if (user == null)
            {
                var freeCount = await GetFreeCountAsync();
                var random = new Random();
                user = new User
                {
                    Email = request.Email,
                    Nickname = $"用户{random.Next(1000, 9999)}",
                    FreeTimes = freeCount,
                    LastFreeTimeReset = DateTime.Now,
                    CreateTime = DateTime.Now
                };
                await _supabase.From<User>().Insert(user);
            }

            user.LastLoginTime = DateTime.Now;
            user.Token = GenerateToken(user);
            user.TokenExpireTime = DateTime.Now.AddDays(7);
            await _supabase.From<User>().Update(user);

            return new LoginResponse
            {
                Token = user.Token,
                User = MapToUserInfo(user)
            };
        }
        catch (Exception ex)
        {
            var msg = ex.Message;
            if (msg.Contains("rate limit"))
                throw new Exception("登录请求过于频繁，请稍后再试");
            if (msg.Contains("Invalid login credentials"))
                throw new Exception("邮箱或密码错误");
            throw new Exception($"登录失败: {msg}");
        }
    }

    public async Task<LoginResponse> WechatLoginAsync(string code)
    {
        var openId = await GetWechatOpenIdAsync(code);
        if (string.IsNullOrEmpty(openId))
            throw new Exception("微信登录失败");

        var result = await _supabase.From<User>()
            .Where(x => x.WechatOpenId == openId)
            .Get();

        var user = result.Models.FirstOrDefault();

        if (user == null)
        {
            var freeCount = await GetFreeCountAsync();
            var random = new Random();
            user = new User
            {
                WechatOpenId = openId,
                Nickname = $"用户{random.Next(1000, 9999)}",
                FreeTimes = freeCount,
                LastFreeTimeReset = DateTime.Now,
                CreateTime = DateTime.Now
            };
            await _supabase.From<User>().Insert(user);
        }

        user.LastLoginTime = DateTime.Now;
        user.Token = GenerateToken(user);
        user.TokenExpireTime = DateTime.Now.AddDays(7);
        await _supabase.From<User>().Update(user);

        return new LoginResponse
        {
            Token = user.Token,
            User = MapToUserInfo(user)
        };
    }

    public async Task<UserInfoDto?> GetUserInfoAsync(int userId)
    {
        var result = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();
        var user = result.Models.FirstOrDefault();
        return user == null ? null : MapToUserInfo(user);
    }

    public async Task<AccountInfoDto?> GetAccountInfoAsync(int userId)
    {
        var result = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();
        var user = result.Models.FirstOrDefault();
        
        if (user == null) return null;

        if (user.LastFreeTimeReset == null || (DateTime.Now - user.LastFreeTimeReset.Value).TotalDays >= 30)
        {
            var freeCount = await GetFreeCountAsync();
            user.FreeTimes = freeCount;
            user.LastFreeTimeReset = DateTime.Now;
            await _supabase.From<User>().Update(user);
        }

        return new AccountInfoDto
        {
            Balance = user.Balance,
            FreeTimes = user.FreeTimes
        };
    }

    public async Task SendSmsCodeAsync(string phone, string type)
    {
        var code = GenerateCode();
        await _smsService.SendCodeAsync(phone, code, type);
    }

    public async Task SendEmailCodeAsync(string email, string type)
    {
        try
        {
            var options = new Supabase.Gotrue.SignInOptions { RedirectTo = "" };
            await _supabase.Auth.SendMagicLink(email, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SendEmailCode Error: {ex.Message}");
            throw;
        }
    }

    private async Task<int> GetFreeCountAsync()
    {
        var result = await _supabase.From<FreeQuotaConfig>().Get();
        var config = result.Models.FirstOrDefault();
        return config?.NewUserFreeCount ?? 5;
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Nickname ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private Task<string?> GetWechatOpenIdAsync(string code)
    {
        return Task.FromResult<string?>(code);
    }

    private string GenerateCode()
    {
        return new Random().Next(100000, 999999).ToString();
    }

    private UserInfoDto MapToUserInfo(User user)
    {
        return new UserInfoDto
        {
            Id = user.Id,
            Nickname = user.Nickname,
            Phone = user.Phone,
            Email = user.Email,
            Avatar = user.Avatar,
            Gender = user.Gender,
            Birthday = user.Birthday,
            Balance = user.Balance,
            FreeTimes = user.FreeTimes,
            CreateTime = user.CreateTime
        };
    }

    public async Task UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
  
        var result = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();

        var user = result.Models.FirstOrDefault();
        if (user == null)
            throw new Exception("用户不存在");

        if (!string.IsNullOrEmpty(request.Nickname))
            user.Nickname = request.Nickname;
        
        if (!string.IsNullOrEmpty(request.Phone))
            user.Phone = request.Phone;
        
        if (request.Gender.HasValue)
            user.Gender = request.Gender.Value;
        
        if (!string.IsNullOrEmpty(request.Birthday))
            user.Birthday = DateTime.Parse(request.Birthday);
        
        if (!string.IsNullOrEmpty(request.Avatar))
            user.Avatar = request.Avatar;

        await _supabase.From<User>().Update(user);
    }
}
