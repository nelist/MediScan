using Supabase;
using MediScan.Api.Models;
using MediScan.Api.DTOs;

namespace MediScan.Api.Services;

public interface IUploadService
{
    Task<string> UploadImageAsync(int userId, Stream file, string fileName, string contentType);
    Task<bool> DeleteImageAsync(string imageUrl);
}

public class UploadService : IUploadService
{
    private readonly IConfiguration _config;
    private readonly string _uploadPath;

    public UploadService(IConfiguration config)
    {
        _config = config;
        _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        
        if (!Directory.Exists(_uploadPath))
            Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> UploadImageAsync(int userId, Stream file, string fileName, string contentType)
    {
        var extension = Path.GetExtension(fileName);
        var newFileName = $"{userId}_{DateTime.Now.Ticks}{extension}";
        var filePath = Path.Combine(_uploadPath, newFileName);
        
        using var fs = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(fs);

        var url = $"/uploads/{newFileName}";
        return url;
    }

    public Task<bool> DeleteImageAsync(string imageUrl)
    {
        var fileName = imageUrl.Replace("/uploads/", "");
        var filePath = Path.Combine(_uploadPath, fileName);
        
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return Task.FromResult(true);
        }
        
        return Task.FromResult(false);
    }
}

public interface IPaymentService
{
    Task<List<PackageDto>> GetPackagesAsync();
    Task<OrderDto> CreateOrderAsync(int userId, int packageId, string payMethod);
    Task<WechatPayDto> WechatPayAsync(string orderNo);
    Task HandleWechatCallbackAsync(string xmlData);
    Task HandleAlipayCallbackAsync(string data);
    Task<List<RechargeHistoryDto>> GetRechargeHistoryAsync(int userId, int page, int limit);
}

public class PaymentService : IPaymentService
{
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;

    public PaymentService(ISupabaseService supabaseService, IConfiguration config)
    {
        _supabaseService = supabaseService;
        _config = config;
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<List<PackageDto>> GetPackagesAsync()
    {
        var packages = await _supabase.From<Package>()
            .Where(x => x.IsActive == true)
            .Order(x => x.Sort, Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();

        return packages.Models.Select(p => new PackageDto
        {
            Id = p.Id,
            Name = p.Name,
            Count = p.Count,
            Price = p.Price,
            OriginalPrice = p.OriginalPrice,
            Description = p.Description
        }).ToList();
    }

    public async Task<OrderDto> CreateOrderAsync(int userId, int packageId, string payMethod)
    {
        var pkgResult = await _supabase.From<Package>()
            .Where(x => x.Id == packageId)
            .Get();
        var pkg = pkgResult.Models.FirstOrDefault();
        
        if (pkg == null)
            throw new Exception("套餐不存在");

        var orderNo = $"MS{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        
        var record = new RechargeRecord
        {
            UserId = userId,
            PackageId = packageId,
            PackageName = pkg.Name,
            Count = pkg.Count,
            Price = pkg.Price,
            OrderNo = orderNo,
            Status = 0,
            CreateTime = DateTime.Now,
            ExpireTime = DateTime.Now.AddHours(2)
        };

        await _supabase.From<RechargeRecord>().Insert(record);

        return new OrderDto
        {
            OrderId = record.Id.ToString(),
            OrderNo = orderNo,
            Amount = pkg.Price,
            Status = "unpaid"
        };
    }

    public Task<WechatPayDto> WechatPayAsync(string orderNo)
    {
        return Task.FromResult(new WechatPayDto
        {
            AppId = _config["WechatPay:AppId"] ?? "",
            TimeStamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString(),
            NonceStr = Guid.NewGuid().ToString("N"),
            Package = "prepay_id=xxx",
            PaySign = "xxx"
        });
    }

    public async Task HandleWechatCallbackAsync(string xmlData)
    {
        var recordResult = await _supabase.From<RechargeRecord>()
            .Where(x => x.OrderNo == "xxx")
            .Get();
        var record = recordResult.Models.FirstOrDefault();
        
        if (record != null)
        {
            record.Status = 1;
            record.PayTime = DateTime.Now;
            await _supabase.From<RechargeRecord>().Update(record);

            var userResult = await _supabase.From<User>()
                .Where(x => x.Id == record.UserId)
                .Get();
            var user = userResult.Models.FirstOrDefault();
            
            if (user != null)
            {
                user.Balance += record.Count;
                await _supabase.From<User>().Update(user);
            }
        }
    }

    public async Task HandleAlipayCallbackAsync(string data)
    {
        var recordResult = await _supabase.From<RechargeRecord>()
            .Where(x => x.Status == 0)
            .Get();
        var record = recordResult.Models.FirstOrDefault();
        
        if (record != null)
        {
            record.Status = 1;
            record.PayTime = DateTime.Now;
            await _supabase.From<RechargeRecord>().Update(record);

            var userResult = await _supabase.From<User>()
                .Where(x => x.Id == record.UserId)
                .Get();
            var user = userResult.Models.FirstOrDefault();
            
            if (user != null)
            {
                user.Balance += record.Count;
                await _supabase.From<User>().Update(user);
            }
        }
    }

    public async Task<List<RechargeHistoryDto>> GetRechargeHistoryAsync(int userId, int page, int limit)
    {
        var records = await _supabase.From<RechargeRecord>()
            .Where(x => x.UserId == userId)
            .Order(x => x.CreateTime, Supabase.Postgrest.Constants.Ordering.Descending)
            .Range((page - 1) * limit, page * limit - 1)
            .Get();

        return records.Models.Select(r => new RechargeHistoryDto
        {
            Id = r.Id,
            PackageName = r.PackageName,
            Count = r.Count,
            Price = r.Price,
            Status = r.Status.ToString().ToLower(),
            CreateTime = r.CreateTime,
            PayTime = r.PayTime
        }).ToList();
    }
}

public interface IMedicalService
{
    Task<List<DepartmentDto>> GetDepartmentsAsync(string locale);
    Task<List<HospitalDto>> GetHospitalsAsync(int limit);
    Task<HospitalDto?> GetHospitalDetailAsync(int id);
}

public class MedicalService : IMedicalService
{
    private readonly ISupabaseService _supabaseService;

    public MedicalService(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<List<DepartmentDto>> GetDepartmentsAsync(string locale)
    {
        var departments = await _supabase.From<Department>()
            .Where(x => x.IsActive == true)
            .Order(x => x.Sort, Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();

        return departments.Models.Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = locale == "en-US" && !string.IsNullOrEmpty(d.NameEn) ? d.NameEn! : d.Name,
            NameEn = d.NameEn,
            Icon = d.Icon ?? "",
            Description = d.Description
        }).ToList();
    }

    public async Task<List<HospitalDto>> GetHospitalsAsync(int limit)
    {
        var hospitals = await _supabase.From<Hospital>()
            .Where(x => x.IsActive == true)
            .Order(x => x.Sort, Supabase.Postgrest.Constants.Ordering.Ascending)
            .Limit(limit)
            .Get();

        return hospitals.Models.Select(h => new HospitalDto
        {
            Id = h.Id,
            Name = h.Name,
            NameEn = h.NameEn,
            Image = h.Image,
            Level = h.Level ?? "",
            Specialty = h.Specialty,
            Address = h.Address,
            Latitude = h.Latitude,
            Longitude = h.Longitude,
            Phone = h.Phone,
            Tags = string.IsNullOrEmpty(h.Tags) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(h.Tags) ?? new List<string>(),
            Specialties = string.IsNullOrEmpty(h.Specialties) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(h.Specialties) ?? new List<string>(),
            Departments = new List<DepartmentSimpleDto>()
        }).ToList();
    }

    public async Task<HospitalDto?> GetHospitalDetailAsync(int id)
    {
        var hospitalResult = await _supabase.From<Hospital>()
            .Where(x => x.Id == id)
            .Get();
        var h = hospitalResult.Models.FirstOrDefault();
        
        if (h == null) return null;

        var departments = string.IsNullOrEmpty(h.Departments)
            ? new List<DepartmentSimpleDto>()
            : System.Text.Json.JsonSerializer.Deserialize<List<DepartmentSimpleDto>>(h.Departments) ?? new List<DepartmentSimpleDto>();

        return new HospitalDto
        {
            Id = h.Id,
            Name = h.Name,
            NameEn = h.NameEn,
            Image = h.Image,
            Level = h.Level ?? "",
            Specialty = h.Specialty,
            Address = h.Address,
            Latitude = h.Latitude,
            Longitude = h.Longitude,
            Phone = h.Phone,
            Tags = string.IsNullOrEmpty(h.Tags) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(h.Tags) ?? new List<string>(),
            Specialties = string.IsNullOrEmpty(h.Specialties) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(h.Specialties) ?? new List<string>(),
            Departments = departments,
            Description = h.Description
        };
    }
}

public interface IConfigService
{
    Task<FreeQuotaConfig?> GetFreeQuotaAsync();
    Task<string?> GetProtocolAsync(string type, string locale);
    Task<string?> GetSystemConfigAsync(string key);
}

public class ConfigService : IConfigService
{
    private readonly ISupabaseService _supabaseService;

    public ConfigService(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<FreeQuotaConfig?> GetFreeQuotaAsync()
    {
        var result = await _supabase.From<FreeQuotaConfig>().Get();
        return result.Models.FirstOrDefault();
    }

    public async Task<string?> GetProtocolAsync(string type, string locale)
    {
        var result = await _supabase.From<Protocol>()
            .Where(x => x.Type == type && x.Locale == locale)
            .Get();
        var protocol = result.Models.FirstOrDefault();
        return protocol?.Content;
    }

    public async Task<string?> GetSystemConfigAsync(string key)
    {
        var result = await _supabase.From<SystemConfig>()
            .Where(x => x.Key == key)
            .Get();
        var config = result.Models.FirstOrDefault();
        return config?.Value;
    }
}

public interface IReportService
{
    Task<ReportDetailDto?> GetReportDetailAsync(int reportId);
    Task<byte[]> ExportPdfAsync(int reportId);
    Task<string> GenerateShareLinkAsync(int reportId);
}

public class ReportService : IReportService
{
    private readonly ISupabaseService _supabaseService;
    private readonly IAnalysisService _analysisService;

    public ReportService(ISupabaseService supabaseService, IAnalysisService analysisService)
    {
        _supabaseService = supabaseService;
        _analysisService = analysisService;
    }

    private Client _supabase => _supabaseService.Client;

    public async Task<ReportDetailDto?> GetReportDetailAsync(int reportId)
    {
        var result = await _analysisService.GetResultAsync(reportId);
        if (result == null) return null;

        var reportResult = await _supabase.From<AnalysisReport>()
            .Where(x => x.Id == reportId)
            .Get();
        var report = reportResult.Models.FirstOrDefault();

        var imagesResult = await _supabase.From<ReportImage>()
            .Where(x => x.ReportId == reportId)
            .Get();

        return new ReportDetailDto
        {
            Id = result.Id,
            Type = result.Type,
            CheckPart = result.CheckPart,
            CheckTime = result.CheckTime,
            RiskLevel = result.RiskLevel,
            Findings = result.Findings,
            Diagnosis = result.Diagnosis,
            HomeCare = result.HomeCare,
            RecheckAdvice = result.RecheckAdvice,
            HospitalGuide = result.HospitalGuide,
            Lesions = result.Lesions,
            Terms = result.Terms,
            Annotations = result.Annotations,
            ImageUrl = result.ImageUrl,
            CreateTime = result.CreateTime,
            Remarks = report?.Remarks,
            Images = imagesResult.Models.Select(i => new ReportImageDto
            {
                Id = i.Id,
                Url = i.Url,
                ThumbnailUrl = i.ThumbnailUrl
            }).ToList()
        };
    }

    public Task<byte[]> ExportPdfAsync(int reportId)
    {
        return Task.FromResult(Array.Empty<byte>());
    }

    public Task<string> GenerateShareLinkAsync(int reportId)
    {
        var shareId = Guid.NewGuid().ToString("N");
        return Task.FromResult($"/pages/report/shared?id={shareId}");
    }
}
