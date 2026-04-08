using System.Collections.Concurrent;

namespace MediScan.Api.Services;

public interface ISmsService
{
    Task SendCodeAsync(string phone, string code, string type);
    Task SendEmailCodeAsync(string email, string code, string type);
    Task<bool> ValidateCodeAsync(string target, string code, string type);
}

public class SmsService : ISmsService
{
    private static readonly ConcurrentDictionary<string, CodeInfo> _codes = new();

    public async Task SendCodeAsync(string phone, string code, string type)
    {
        _codes[$"{phone}:{type}"] = new CodeInfo
        {
            Code = code,
            ExpireTime = DateTime.Now.AddMinutes(5)
        };
        
        Console.WriteLine($"[SMS] Send code {code} to {phone}, type: {type}");
    }

    public async Task SendEmailCodeAsync(string email, string code, string type)
    {
        _codes[$"{email}:{type}"] = new CodeInfo
        {
            Code = code,
            ExpireTime = DateTime.Now.AddMinutes(5)
        };
        
        Console.WriteLine($"[Email] Send code {code} to {email}, type: {type}");
    }

    public Task<bool> ValidateCodeAsync(string target, string code, string type)
    {
        var key = $"{target}:{type}";
        if (_codes.TryGetValue(key, out var info))
        {
            if (info.Code == code && info.ExpireTime > DateTime.Now)
            {
                _codes.TryRemove(key, out _);
                return Task.FromResult(true);
            }
        }
        return Task.FromResult(false);
    }

    private class CodeInfo
    {
        public string Code { get; set; }
        public DateTime ExpireTime { get; set; }
    }
}
