using Supabase;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace MediScan.Api.Models;

[Table("Users")]
public class User : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Nickname")]
    public string Nickname { get; set; } = "";

    [Column("Phone")]
    public string? Phone { get; set; }

    [Column("Email")]
    public string? Email { get; set; }

    [Column("Avatar")]
    public string? Avatar { get; set; }

    [Column("PasswordHash")]
    public string PasswordHash { get; set; } = "";

    [Column("WechatOpenId")]
    public string? WechatOpenId { get; set; }

    [Column("Balance")]
    public int Balance { get; set; } = 0;

    [Column("FreeTimes")]
    public int FreeTimes { get; set; } = 5;

    [Column("LastFreeTimeReset")]
    public DateTime? LastFreeTimeReset { get; set; }

    [Column("Status")]
    public int Status { get; set; } = 0;

    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [Column("LastLoginTime")]
    public DateTime? LastLoginTime { get; set; }

    [Column("Token")]
    public string? Token { get; set; }

    [Column("TokenExpireTime")]
    public DateTime? TokenExpireTime { get; set; }

    [Column("Gender")]
    public int Gender { get; set; } = 0;

    [Column("Birthday")]
    public DateTime? Birthday { get; set; }
}

[Table("MedicalRecords")]
public class MedicalRecord : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

    [Column("Gender")]
    public int Gender { get; set; } = 0;

    [Column("Age")]
    public int? Age { get; set; }

    [Column("PastHistory")]
    public string? PastHistory { get; set; }

    [Column("AllergyHistory")]
    public string? AllergyHistory { get; set; }

    [Column("UpdateTime")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}

[Table("AnalysisReports")]
public class AnalysisReport : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("Type")]
    public string Type { get; set; } = "CT";

    [Column("CheckPart")]
    public string? CheckPart { get; set; }

    [Column("CheckTime")]
    public DateTime? CheckTime { get; set; }

    [Column("Remarks")]
    public string? Remarks { get; set; }

    [Column("RiskLevel")]
    public int RiskLevel { get; set; } = 0;

    [Column("Findings")]
    public string? Findings { get; set; }

    [Column("Diagnosis")]
    public string? Diagnosis { get; set; }

    [Column("HomeCare")]
    public string? HomeCare { get; set; }

    [Column("RecheckAdvice")]
    public string? RecheckAdvice { get; set; }

    [Column("HospitalGuide")]
    public string? HospitalGuide { get; set; }

    [Column("Lesions")]
    public string? Lesions { get; set; }

    [Column("Terms")]
    public string? Terms { get; set; }

    [Column("Annotations")]
    public string? Annotations { get; set; }

    [Column("Status")]
    public int Status { get; set; } = 1;

    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}

[Table("ReportImages")]
public class ReportImage : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("ReportId")]
    public int ReportId { get; set; }

    [Column("Url")]
    public string Url { get; set; } = "";

    [Column("ThumbnailUrl")]
    public string? ThumbnailUrl { get; set; }

    [Column("FileName")]
    public string? FileName { get; set; }

    [Column("FileSize")]
    public long FileSize { get; set; }

    [Column("FileType")]
    public string? FileType { get; set; }

    [Column("UploadTime")]
    public DateTime UploadTime { get; set; } = DateTime.Now;
}

[Table("RechargeRecords")]
public class RechargeRecord : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("PackageId")]
    public int PackageId { get; set; }

    [Column("PackageName")]
    public string PackageName { get; set; } = "";

    [Column("Count")]
    public int Count { get; set; }

    [Column("Price")]
    public decimal Price { get; set; }

    [Column("PayMethod")]
    public int? PayMethod { get; set; }

    [Column("OrderNo")]
    public string? OrderNo { get; set; }

    [Column("TransactionId")]
    public string? TransactionId { get; set; }

    [Column("Status")]
    public int Status { get; set; } = 0;

    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [Column("PayTime")]
    public DateTime? PayTime { get; set; }

    [Column("ExpireTime")]
    public DateTime? ExpireTime { get; set; }
}

[Table("Packages")]
public class Package : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Name")]
    public string Name { get; set; } = "";

    [Column("Count")]
    public int Count { get; set; }

    [Column("Price")]
    public decimal Price { get; set; }

    [Column("OriginalPrice")]
    public decimal? OriginalPrice { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Sort")]
    public int Sort { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}

[Table("FreeQuotaConfigs")]
public class FreeQuotaConfig : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("TouristFreeCount")]
    public int TouristFreeCount { get; set; } = 3;

    [Column("NewUserFreeCount")]
    public int NewUserFreeCount { get; set; } = 5;

    [Column("UpdateTime")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}

[Table("Departments")]
public class Department : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Name")]
    public string Name { get; set; } = "";

    [Column("NameEn")]
    public string? NameEn { get; set; }

    [Column("Icon")]
    public string? Icon { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Sort")]
    public int Sort { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
}

[Table("Hospitals")]
public class Hospital : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Name")]
    public string Name { get; set; } = "";

    [Column("NameEn")]
    public string? NameEn { get; set; }

    [Column("Image")]
    public string? Image { get; set; }

    [Column("Level")]
    public string? Level { get; set; }

    [Column("Specialty")]
    public string? Specialty { get; set; }

    [Column("Address")]
    public string? Address { get; set; }

    [Column("Latitude")]
    public double? Latitude { get; set; }

    [Column("Longitude")]
    public double? Longitude { get; set; }

    [Column("Phone")]
    public string? Phone { get; set; }

    [Column("Tags")]
    public string? Tags { get; set; }

    [Column("Specialties")]
    public string? Specialties { get; set; }

    [Column("Departments")]
    public string? Departments { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Sort")]
    public int Sort { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    [Column("CreateTime")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}

[Table("SystemConfigs")]
public class SystemConfig : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Key")]
    public string Key { get; set; } = "";

    [Column("Value")]
    public string? Value { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("UpdateTime")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}

[Table("Protocols")]
public class Protocol : BaseModel
{
    [PrimaryKey("Id", false)]
    public int Id { get; set; }

    [Column("Type")]
    public string Type { get; set; } = "";

    [Column("Content")]
    public string Content { get; set; } = "";

    [Column("Locale")]
    public string Locale { get; set; } = "zh-CN";

    [Column("UpdateTime")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}
