using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/reports")]
[AuthenticationFilter]
public class ReportsController(IReportService reportService) : DarkKitchenControllerBase
{
    private readonly IReportService _reportService = reportService;

    [HttpGet("top-products")]
    [AuthorizationFilter(Permission.GetReports)]
    public async Task<IActionResult> GetTopProducts([FromQuery] TopProductsReportRequest request)
    {
        var response = await _reportService.GetTopProducts(request);
        return Ok(response);
    }

    [HttpGet("sales")]
    [AuthorizationFilter(Permission.GetReports)]
    public async Task<IActionResult> GetSales([FromQuery] SalesReportRequest request)
    {
        var response = await _reportService.GetSales(request);
        return Ok(response);
    }
}
