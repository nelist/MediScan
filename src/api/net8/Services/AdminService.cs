using MediScan.Api.Models;
using MediScan.Api.DTOs;
using Supabase;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using Supabase.Postgrest;
using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace MediScan.Api.Services;

public interface IAdminService
{
    Task<(string token, AdminInfoDto admin)> LoginAsync(string username, string password);
    Task<AdminInfoDto?> GetAdminInfoAsync(int adminId);
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<PagedResultDto<UserListItemDto>> GetUserListAsync(UserListQueryDto query);
    Task<UserDetailDto?> GetUserDetailAsync(int userId);
    Task ToggleUserBanAsync(int userId, bool banned);
    Task<PagedResultDto<ReportListItemDto>> GetReportListAsync(ReportListQueryDto query);
    Task<bool> DeleteReportAsync(int reportId);
    Task<List<PackageConfigDto>> GetPackageListAsync();
    Task<Package> CreatePackageAsync(CreatePackageDto dto);
    Task UpdatePackageAsync(int id, UpdatePackageDto dto);
    Task DeletePackageAsync(int id);
    Task<FreeQuotaConfigDto> GetConfigAsync();
    Task UpdateFreeQuotaConfigAsync(UpdateFreeQuotaConfigDto dto);
    Task<PagedResultDto<RechargeListItemDto>> GetRechargeListAsync(RechargeListQueryDto query);
}

public class AdminService : IAdminService
{
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;
    
    public AdminService(ISupabaseService supabaseService, IConfiguration config)
    {
        _supabaseService = supabaseService;
        _config = config;
    }
    
    private Supabase.Client _supabase => _supabaseService.Client;
    
    public async Task<(string token, AdminInfoDto admin)> LoginAsync(string username, string password)
    {
        var response = await _supabase.From<AdminUser>()
            .Where(x => x.Username == username)
            .Get();
        
        var admin = response.Models.FirstOrDefault();
        
        if (admin == null)
        {
            throw new Exception("管理员账号不存在");
        }
        
        var passwordHash = HashPassword(password);
        if (admin.PasswordHash != passwordHash)
        {
            throw new Exception("密码错误");
        }
        
        var token = GenerateToken(admin.Id, admin.Username);
        
        return (token, new AdminInfoDto
        {
            Id = admin.Id,
            Username = admin.Username,
            CreateTime = admin.CreateTime
        });
    }
    
    public async Task<AdminInfoDto?> GetAdminInfoAsync(int adminId)
    {
        var response = await _supabase.From<AdminUser>()
            .Where(x => x.Id == adminId)
            .Get();
        
        var admin = response.Models.FirstOrDefault();
        if (admin == null) return null;
        
        return new AdminInfoDto
        {
            Id = admin.Id,
            Username = admin.Username,
            CreateTime = admin.CreateTime
        };
    }
    
    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var today = DateTime.Today;
        var weekAgo = today.AddDays(-7);
        
        var usersResponse = await _supabase.From<User>().Get();
        var todayUsersResponse = await _supabase.From<User>()
            .Where(x => x.CreateTime >= today)
            .Get();
        var reportsResponse = await _supabase.From<AnalysisReport>().Get();
        
        var weekReportsResponse = await _supabase.From<AnalysisReport>()
            .Where(x => x.CreateTime >= weekAgo)
            .Get();
        
        var rechargesResponse = await _supabase.From<RechargeRecord>()
            .Where(x => x.Status == 1 && x.PayTime >= today)
            .Get();
        
        var weekStats = new List<DayStatsDto>();
        for (int i = 6; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            var dateStr = date.ToString("MM-dd");
            var dayReports = weekReportsResponse.Models
                .Count(r => r.CreateTime.Date == date);
            
            weekStats.Add(new DayStatsDto
            {
                Date = dateStr,
                Reports = dayReports
            });
        }
        
        decimal todayRevenue = rechargesResponse.Models.Sum(r => r.Price);
        
        return new DashboardStatsDto
        {
            TotalUsers = usersResponse.Models.Count,
            TodayUsers = todayUsersResponse.Models.Count,
            TotalReports = reportsResponse.Models.Count,
            TodayRevenue = todayRevenue,
            WeekStats = weekStats
        };
    }
    
    public async Task<PagedResultDto<UserListItemDto>> GetUserListAsync(UserListQueryDto query)
    {
        var response = await _supabase.From<User>().Get();
        
        var allUsers = response.Models.AsEnumerable();
        
        if (!string.IsNullOrEmpty(query.Keyword))
        {
            var keyword = query.Keyword.ToLower();
            allUsers = allUsers.Where(u => 
                u.Id.ToString().Contains(keyword) ||
                (u.Phone?.Contains(keyword) ?? false) ||
                (u.Email?.ToLower().Contains(keyword) ?? false));
        }
        
        if (query.Status.HasValue)
        {
            allUsers = allUsers.Where(u => u.Status == query.Status.Value);
        }
        
        var total = allUsers.Count();
        var orderedUsers = allUsers.OrderByDescending(u => u.CreateTime);
        
        var pageSize = query.Limit > 0 ? query.Limit : 10;
        var page = query.Page > 0 ? query.Page : 1;
        var pagedUsers = orderedUsers.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        var items = pagedUsers.Select(u => new UserListItemDto
        {
            Id = u.Id,
            Nickname = u.Nickname,
            Phone = u.Phone,
            Email = u.Email,
            Avatar = u.Avatar,
            Balance = u.Balance,
            FreeTimes = u.FreeTimes,
            Status = u.Status,
            CreateTime = u.CreateTime,
            LastLoginTime = u.LastLoginTime
        }).ToList();
        
        return new PagedResultDto<UserListItemDto>
        {
            List = items,
            Total = total,
            Page = page,
            Limit = pageSize
        };
    }
    
    public async Task<UserDetailDto?> GetUserDetailAsync(int userId)
    {
        var response = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();
        
        var user = response.Models.FirstOrDefault();
        if (user == null) return null;
        
        return new UserDetailDto
        {
            Id = user.Id,
            Nickname = user.Nickname,
            Phone = user.Phone,
            Email = user.Email,
            Avatar = user.Avatar,
            Balance = user.Balance,
            FreeTimes = user.FreeTimes,
            Gender = user.Gender,
            Birthday = user.Birthday,
            Status = user.Status,
            CreateTime = user.CreateTime,
            LastLoginTime = user.LastLoginTime
        };
    }
    
    public async Task ToggleUserBanAsync(int userId, bool banned)
    {
        var response = await _supabase.From<User>()
            .Where(x => x.Id == userId)
            .Get();
        
        var user = response.Models.FirstOrDefault();
        if (user == null) throw new Exception("用户不存在");
        
        user.Status = banned ? 1 : 0;
        await _supabase.From<User>().Update(user);
    }
    
    public async Task<PagedResultDto<ReportListItemDto>> GetReportListAsync(ReportListQueryDto query)
    {
        var response = await _supabase.From<AnalysisReport>().Get();
        
        var allReports = response.Models.AsEnumerable();
        
        if (!string.IsNullOrEmpty(query.Keyword))
        {
            var keyword = query.Keyword.ToLower();
            allReports = allReports.Where(r => 
                r.Id.ToString().Contains(keyword) ||
                r.UserId.ToString().Contains(keyword));
        }
        
        if (!string.IsNullOrEmpty(query.Type))
        {
            allReports = allReports.Where(r => r.Type == query.Type);
        }
        
        var total = allReports.Count();
        var orderedReports = allReports.OrderByDescending(r => r.CreateTime);
        
        var pageSize = query.Limit > 0 ? query.Limit : 10;
        var page = query.Page > 0 ? query.Page : 1;
        var pagedReports = orderedReports.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        var items = pagedReports.Select(r => new ReportListItemDto
        {
            Id = r.Id,
            UserId = r.UserId,
            Type = r.Type,
            CheckPart = r.CheckPart,
            RiskLevel = r.RiskLevel,
            Diagnosis = r.Diagnosis,
            Findings = r.Findings,
            CreateTime = r.CreateTime,
            Status = r.Status
        }).ToList();
        
        return new PagedResultDto<ReportListItemDto>
        {
            List = items,
            Total = total,
            Page = page,
            Limit = pageSize
        };
    }
    
    public async Task<bool> DeleteReportAsync(int reportId)
    {
        var reportResponse = await _supabase.From<AnalysisReport>()
            .Where(x => x.Id == reportId)
            .Get();
        
        var report = reportResponse.Models.FirstOrDefault();
        if (report == null) return false;
        
        await _supabase.From<AnalysisReport>().Delete(report);
        return true;
    }
    
    public async Task<List<PackageConfigDto>> GetPackageListAsync()
    {
        var response = await _supabase.From<Package>()
            .Order(x => x.Sort, Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();
        
        return response.Models.Select(p => new PackageConfigDto
        {
            Id = p.Id,
            Name = p.Name,
            Count = p.Count,
            Price = p.Price,
            OriginalPrice = p.OriginalPrice,
            Description = p.Description,
            Sort = p.Sort,
            IsActive = p.IsActive,
            CreateTime = p.CreateTime
        }).ToList();
    }
    
    public async Task<Package> CreatePackageAsync(CreatePackageDto dto)
    {
        var package = new Package
        {
            Name = dto.Name,
            Count = dto.Count,
            Price = dto.Price,
            OriginalPrice = dto.OriginalPrice,
            Description = dto.Description,
            Sort = dto.Sort,
            IsActive = true,
            CreateTime = DateTime.Now
        };
        
        var response = await _supabase.From<Package>().Insert(package);
        return response.Models.First();
    }
    
    public async Task UpdatePackageAsync(int id, UpdatePackageDto dto)
    {
        var response = await _supabase.From<Package>()
            .Where(x => x.Id == id)
            .Get();
        
        var package = response.Models.FirstOrDefault();
        if (package == null) throw new Exception("套餐不存在");
        
        if (dto.Name != null) package.Name = dto.Name;
        if (dto.Count.HasValue) package.Count = dto.Count.Value;
        if (dto.Price.HasValue) package.Price = dto.Price.Value;
        if (dto.OriginalPrice.HasValue) package.OriginalPrice = dto.OriginalPrice;
        if (dto.Description != null) package.Description = dto.Description;
        if (dto.Sort.HasValue) package.Sort = dto.Sort.Value;
        if (dto.IsActive.HasValue) package.IsActive = dto.IsActive.Value;
        
        await _supabase.From<Package>().Update(package);
    }
    
    public async Task DeletePackageAsync(int id)
    {
        var response = await _supabase.From<Package>()
            .Where(x => x.Id == id)
            .Get();
        
        var package = response.Models.FirstOrDefault();
        if (package == null) throw new Exception("套餐不存在");
        
        await _supabase.From<Package>().Delete(package);
    }
    
    public async Task<FreeQuotaConfigDto> GetConfigAsync()
    {
        var response = await _supabase.From<FreeQuotaConfig>().Get();
        
        var config = response.Models.FirstOrDefault();
        
        if (config == null)
        {
            config = new FreeQuotaConfig
            {
                TouristFreeCount = 3,
                NewUserFreeCount = 5,
                UpdateTime = DateTime.Now
            };
            await _supabase.From<FreeQuotaConfig>().Insert(config);
        }
        
        return new FreeQuotaConfigDto
        {
            TouristFreeCount = config.TouristFreeCount,
            NewUserFreeCount = config.NewUserFreeCount
        };
    }
    
    public async Task UpdateFreeQuotaConfigAsync(UpdateFreeQuotaConfigDto dto)
    {
        var response = await _supabase.From<FreeQuotaConfig>().Get();
        
        var config = response.Models.FirstOrDefault();
        
        if (config == null)
        {
            config = new FreeQuotaConfig
            {
                TouristFreeCount = dto.TouristFreeCount,
                NewUserFreeCount = dto.NewUserFreeCount,
                UpdateTime = DateTime.Now
            };
            await _supabase.From<FreeQuotaConfig>().Insert(config);
        }
        else
        {
            config.TouristFreeCount = dto.TouristFreeCount;
            config.NewUserFreeCount = dto.NewUserFreeCount;
            config.UpdateTime = DateTime.Now;
            await _supabase.From<FreeQuotaConfig>().Update(config);
        }
    }
    
    public async Task<PagedResultDto<RechargeListItemDto>> GetRechargeListAsync(RechargeListQueryDto query)
    {
        var response = await _supabase.From<RechargeRecord>().Get();
        
        var allRecords = response.Models.AsEnumerable();
        
        if (!string.IsNullOrEmpty(query.Keyword))
        {
            var keyword = query.Keyword.ToLower();
            allRecords = allRecords.Where(r => 
                r.UserId.ToString().Contains(keyword) ||
                (r.OrderNo?.Contains(keyword) ?? false));
        }
        
        var total = allRecords.Count();
        var orderedRecords = allRecords.OrderByDescending(r => r.CreateTime);
        
        var pageSize = query.Limit > 0 ? query.Limit : 10;
        var page = query.Page > 0 ? query.Page : 1;
        var pagedRecords = orderedRecords.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        var items = pagedRecords.Select(r => new RechargeListItemDto
        {
            Id = r.Id,
            UserId = r.UserId,
            PackageName = r.PackageName,
            Count = r.Count,
            Price = r.Price,
            Status = r.Status,
            OrderNo = r.OrderNo,
            CreateTime = r.CreateTime,
            PayTime = r.PayTime
        }).ToList();
        
        return new PagedResultDto<RechargeListItemDto>
        {
            List = items,
            Total = total,
            Page = page,
            Limit = pageSize
        };
    }
    
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "MediScanAdminSalt"));
        return Convert.ToBase64String(bytes);
    }
    
    private string GenerateToken(int adminId, string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"] ?? "MediScanSecretKey2024!@#$%"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, adminId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin")
        };
        
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "MediScan",
            audience: _config["Jwt:Audience"] ?? "MediScan",
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

[Table("AdminUsers")]
public class AdminUser : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }
    
    [Column("Username")]
    public string Username { get; set; } = "";
    
    [Column("PasswordHash")]
    public string PasswordHash { get; set; } = "";
    
    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
