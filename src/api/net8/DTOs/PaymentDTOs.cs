namespace MediScan.Api.DTOs;

public class PackageDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
}

public class CreateOrderRequest
{
    public int PackageId { get; set; }
    public string PayMethod { get; set; } = "wechat";
}

public class OrderDto
{
    public string OrderId { get; set; }
    public string OrderNo { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; }
}

public class WechatPayDto
{
    public string AppId { get; set; }
    public string TimeStamp { get; set; }
    public string NonceStr { get; set; }
    public string Package { get; set; }
    public string SignType { get; set; } = "MD5";
    public string PaySign { get; set; }
}

public class RechargeHistoryDto
{
    public int Id { get; set; }
    public string PackageName { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? PayTime { get; set; }
}

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public string Icon { get; set; }
    public string? Description { get; set; }
}

public class HospitalDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public string? Image { get; set; }
    public string Level { get; set; }
    public string? Specialty { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Phone { get; set; }
    public List<string> Tags { get; set; }
    public List<string> Specialties { get; set; }
    public List<DepartmentSimpleDto> Departments { get; set; }
    public string? Description { get; set; }
}

public class DepartmentSimpleDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}
