using System.ComponentModel.DataAnnotations;

namespace MediScan.Api.DTOs;

public class SendCodeRequest
{
    [Required]
    public string Phone { get; set; }
    
    public string Type { get; set; } = "login";
}

public class PhoneLoginRequest
{
    [Required]
    public string Phone { get; set; }
    
    [Required]
    public string Code { get; set; }
}

public class SendEmailCodeRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    public string Type { get; set; } = "register";
}

public class EmailRegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}

public class EmailLoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    public string Password { get; set; }
}

public class WechatLoginRequest
{
    public string Code { get; set; }
}

public class LoginResponse
{
    public string Token { get; set; }
    public UserInfoDto User { get; set; }
}

public class RegisterResponse
{
    public string Message { get; set; }
}

public class UserInfoDto
{
    public int Id { get; set; }
    public string Nickname { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Avatar { get; set; }
    public int Gender { get; set; }
    public DateTime? Birthday { get; set; }
    public int Balance { get; set; }
    public int FreeTimes { get; set; }
    public DateTime CreateTime { get; set; }
}

public class AccountInfoDto
{
    public int Balance { get; set; }
    public int FreeTimes { get; set; }
}

public class UpdateProfileRequest
{
    public string? Nickname { get; set; }
    public string? Phone { get; set; }
    public int? Gender { get; set; }
    public string? Birthday { get; set; }
    public string? Avatar { get; set; }
}
