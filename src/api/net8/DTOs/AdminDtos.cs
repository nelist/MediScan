namespace MediScan.Api.DTOs;

public class ApiResponse
{
    public int Code { get; set; } = 200;
    public string Message { get; set; } = "操作成功";
    public object? Data { get; set; }

    public static ApiResponse Success(string message = "操作成功")
    {
        return new ApiResponse { Code = 200, Message = message };
    }

    public static ApiResponse Success(object data, string message = "操作成功")
    {
        return new ApiResponse { Code = 200, Message = message, Data = data };
    }

    public static ApiResponse Error(int code, string message)
    {
        return new ApiResponse { Code = code, Message = message };
    }
}

public class ApiResponse<T>
{
    public int Code { get; set; } = 200;
    public string Message { get; set; } = "操作成功";
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string message = "操作成功")
    {
        return new ApiResponse<T> { Code = 200, Message = message, Data = data };
    }

    public static ApiResponse<T> Error(int code, string message)
    {
        return new ApiResponse<T> { Code = code, Message = message };
    }
}

public class PagedResultDto<T>
{
    public List<T> List { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int Limit { get; set; }
}

public class AdminLoginDto
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AdminLoginResponseDto
{
    public string Token { get; set; } = "";
    public AdminInfoDto Admin { get; set; } = new();
}

public class AdminInfoDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public DateTime CreateTime { get; set; }
}

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TodayUsers { get; set; }
    public int TotalReports { get; set; }
    public decimal TodayRevenue { get; set; }
    public List<DayStatsDto> WeekStats { get; set; } = new();
}

public class DayStatsDto
{
    public string Date { get; set; } = "";
    public int Reports { get; set; }
}

public class UserListQueryDto
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 10;
    public string? Keyword { get; set; }
    public int? Status { get; set; }
}

public class UserListItemDto
{
    public int Id { get; set; }
    public string? Nickname { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Avatar { get; set; }
    public int Balance { get; set; }
    public int FreeTimes { get; set; }
    public int Status { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? LastLoginTime { get; set; }
}

public class UserDetailDto
{
    public int Id { get; set; }
    public string? Nickname { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Avatar { get; set; }
    public int Balance { get; set; }
    public int FreeTimes { get; set; }
    public int Gender { get; set; }
    public DateTime? Birthday { get; set; }
    public int Status { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? LastLoginTime { get; set; }
}

public class ReportListQueryDto
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 10;
    public string? Keyword { get; set; }
    public string? Type { get; set; }
}

public class ReportListItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = "";
    public string? CheckPart { get; set; }
    public int RiskLevel { get; set; }
    public string? Diagnosis { get; set; }
    public string? Findings { get; set; }
    public DateTime CreateTime { get; set; }
    public int Status { get; set; }
}

public class PackageConfigDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Count { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
    public int Sort { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class CreatePackageDto
{
    public string Name { get; set; } = "";
    public int Count { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
    public int Sort { get; set; }
}

public class UpdatePackageDto
{
    public string? Name { get; set; }
    public int? Count { get; set; }
    public decimal? Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
    public int? Sort { get; set; }
    public bool? IsActive { get; set; }
}

public class FreeQuotaConfigDto
{
    public int TouristFreeCount { get; set; }
    public int NewUserFreeCount { get; set; }
}

public class UpdateFreeQuotaConfigDto
{
    public int TouristFreeCount { get; set; }
    public int NewUserFreeCount { get; set; }
}

public class RechargeListQueryDto
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 10;
    public string? Keyword { get; set; }
}

public class RechargeListItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string PackageName { get; set; } = "";
    public int Count { get; set; }
    public decimal Price { get; set; }
    public int Status { get; set; }
    public string? OrderNo { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? PayTime { get; set; }
}
