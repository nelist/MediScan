using Microsoft.AspNetCore.Mvc;
using MediScan.Api.DTOs;
using MediScan.Api.Services;
using MediScan.Api.Middleware;

namespace MediScan.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("balance")]
    public IActionResult GetBalance()
    {
        var userId = GetUserId();
        if (userId == null)
            return Ok(ApiResponse<object>.Error(401, "请先登录"));
        return Ok(ApiResponse<object>.Success(new { balance = 0, freeTimes = 5 }));
    }

    [HttpGet("packages")]
    public async Task<ApiResponse<List<PackageDto>>> GetPackages()
    {
        var packages = await _paymentService.GetPackagesAsync();
        return ApiResponse<List<PackageDto>>.Success(packages);
    }

    [HttpPost("create-order")]
    public async Task<ApiResponse<OrderDto>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<OrderDto>.Error(401, "请先登录");

        var order = await _paymentService.CreateOrderAsync(userId.Value, request.PackageId, request.PayMethod);
        return ApiResponse<OrderDto>.Success(order);
    }

    [HttpPost("wechat")]
    public async Task<ApiResponse<WechatPayDto>> WechatPay([FromBody] OrderRequest request)
    {
        var result = await _paymentService.WechatPayAsync(request.OrderNo);
        return ApiResponse<WechatPayDto>.Success(result);
    }

    [HttpPost("wechat/callback")]
    public async Task<IActionResult> WechatCallback([FromBody] string xmlData)
    {
        await _paymentService.HandleWechatCallbackAsync(xmlData);
        return Ok("<xml><return_code>SUCCESS</return_code></xml>");
    }

    [HttpPost("alipay/callback")]
    public async Task<IActionResult> AlipayCallback()
    {
        var data = Request.Form["data"].ToString();
        await _paymentService.HandleAlipayCallbackAsync(data);
        return Ok("success");
    }

    [HttpGet("history")]
    public async Task<ApiResponse<List<RechargeHistoryDto>>> GetHistory([FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var userId = GetUserId();
        if (userId == null)
            return ApiResponse<List<RechargeHistoryDto>>.Error(401, "请先登录");

        var history = await _paymentService.GetRechargeHistoryAsync(userId.Value, page, limit);
        return ApiResponse<List<RechargeHistoryDto>>.Success(history);
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out var id))
            return id;
        return null;
    }
}

public class OrderRequest
{
    public string OrderNo { get; set; } = "";
}
