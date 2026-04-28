using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.DTOs.Report.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IReportService
{
    Task<List<TopProductReportItemResponse>> GetTopProducts(TopProductsReportRequest request);
    Task<SalesReportResponse> GetSales(SalesReportRequest request);
}
