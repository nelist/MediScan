using MediScan.Api.DTOs;
using MediScan.Api.Services;
using Microsoft.AspNetCore.Mvc;
using MediScan.Api.Middleware;
using Supabase;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/config")]
public class ConfigController : ControllerBase
{
    private readonly IConfigService _configService;

    public ConfigController(IConfigService configService)
    {
        _configService = configService;
    }

    [HttpGet("free-quota")]
    public async Task<ApiResponse<object>> GetFreeQuota()
    {
        var config = await _configService.GetFreeQuotaAsync();
        return ApiResponse<object>.Success(new
        {
            touristFreeCount = config?.TouristFreeCount ?? 3,
            newUserFreeCount = config?.NewUserFreeCount ?? 5
        });
    }

    [HttpGet("packages")]
    public IActionResult GetPackages()
    {
        var packages = new PackageDto[]
        {
            new PackageDto{ Id = 1, Name = "体验套餐", Count = 1, Price = 9.9m },
            new PackageDto{ Id = 2, Name = "月度套餐", Count = 5, Price = 39.9m, OriginalPrice = 49.5m },
            new PackageDto{ Id = 3, Name = "季度套餐", Count = 15, Price = 99, OriginalPrice = 148.5m },
            new PackageDto{ Id = 4, Name = "年度套餐", Count = 50, Price = 299, OriginalPrice = 499 }
        };
        return Ok(ApiResponse<PackageDto[]>.Success(packages));
    }

    [HttpGet("system")]
    public async Task<ApiResponse<object>> GetSystemConfig([FromQuery] string key)
    {
        var value = await _configService.GetSystemConfigAsync(key);
        return ApiResponse<object>.Success(new { key, value });
    }
}

[ApiController]
[Route("api/medical")]
public class MedicalController : ControllerBase
{
    private readonly IMedicalService _medicalService;

    public MedicalController(IMedicalService medicalService)
    {
        _medicalService = medicalService;
    }

    [HttpGet("departments")]
    public async Task<ApiResponse<List<DepartmentDto>>> GetDepartments([FromQuery] string locale = "zh-CN")
    {
        var departments = await _medicalService.GetDepartmentsAsync(locale);
        return ApiResponse<List<DepartmentDto>>.Success(departments);
    }

    [HttpGet("hospitals")]
    public async Task<ApiResponse<List<HospitalDto>>> GetHospitals([FromQuery] int limit = 10)
    {
        var hospitals = await _medicalService.GetHospitalsAsync(limit);
        return ApiResponse<List<HospitalDto>>.Success(hospitals);
    }

    [HttpGet("hospital/{id}")]
    public async Task<ApiResponse<HospitalDto>> GetHospitalDetail(int id)
    {
        var hospital = await _medicalService.GetHospitalDetailAsync(id);
        if (hospital == null)
            return ApiResponse<HospitalDto>.Error(404, "医院不存在");
        return ApiResponse<HospitalDto>.Success(hospital);
    }
}

[ApiController]
[Route("api/upload")]
public class UploadController : ControllerBase
{
    private readonly IUploadService _uploadService;
    private readonly ISupabaseService _supabaseService;
    private readonly IConfiguration _config;

    public UploadController(IUploadService uploadService, ISupabaseService supabaseService, IConfiguration config)
    {
        _uploadService = uploadService;
        _supabaseService = supabaseService;
        _config = config;
    }

    private Client _supabase => _supabaseService.Client;

    [HttpPost("image")]
    public async Task<ApiResponse<UploadResultDto>> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return ApiResponse<UploadResultDto>.Error(400, "请选择要上传的文件");

        var maxSize = 10 * 1024 * 1024;
        if (file.Length > maxSize)
            return ApiResponse<UploadResultDto>.Error(400, "文件大小不能超过10MB");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType.ToLower()))
            return ApiResponse<UploadResultDto>.Error(400, "只支持 JPG、PNG 格式图片");

        try
        {
            var bucketName = _config["Supabase:BucketName"] ?? "medical-images";
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            
            var buckets = await _supabase.Storage.ListBuckets();
            var bucket = buckets.FirstOrDefault(b => b.Name == bucketName);
            if (bucket == null)
            {
                await _supabase.Storage.CreateBucket(bucketName, new Supabase.Storage.BucketUpsertOptions { Public = true });
            }
            
            var filePath = $"public/{DateTime.Now:yyyyMMdd}/{fileName}";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            
            using (var fs = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            
            await _supabase.Storage.From(bucketName).Upload(tempPath, filePath);
            System.IO.File.Delete(tempPath);

            var publicUrl = _supabase.Storage.From(bucketName).GetPublicUrl(filePath);

            return ApiResponse<UploadResultDto>.Success(new UploadResultDto
            {
                Url = publicUrl,
                FileName = fileName,
                FileSize = file.Length
            });
        }
        catch (Exception ex)
        {
            throw new Exception($"上传失败: {ex.Message}");
        }
    }

    [HttpPost("images")]
    public async Task<ApiResponse<List<UploadResultDto>>> UploadImages(List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return ApiResponse<List<UploadResultDto>>.Error(400, "请选择要上传的文件");

        var results = new List<UploadResultDto>();
        foreach (var file in files)
        {
            var result = await UploadImage(file);
            if (result.Code == 200 && result.Data != null)
            {
                results.Add(result.Data);
            }
        }

        return ApiResponse<List<UploadResultDto>>.Success(results);
    }

    [HttpDelete("image")]
    public async Task<ApiResponse<object>> DeleteImage([FromQuery] string url)
    {
        var result = await _uploadService.DeleteImageAsync(url);
        return ApiResponse<object>.Success(new { success = result });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out var id))
            return id;
        return null;
    }
}

public class UploadResultDto
{
    public string Url { get; set; } = "";
    public string FileName { get; set; } = "";
    public long FileSize { get; set; }
}
