using System.Globalization;
using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.DTOs.Report.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Reports;

public class ReportService(
    IRepository<Order> orderRepository,
    IRepository<Product> productRepository,
    IReportValidator validator) : IReportService
{
    private readonly IRepository<Order> _orderRepository = orderRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IReportValidator _validator = validator;

    public Task<List<TopProductReportItemResponse>> GetTopProducts(TopProductsReportRequest request)
    {
        _validator.ValidateForTopProducts(request);

        var dateFrom = DateOnly.ParseExact(request.DateFrom!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var dateTo = DateOnly.ParseExact(request.DateTo!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var orders = _orderRepository.GetAll(
            o => o.CreatedAt >= fromUtc && o.CreatedAt < toUtcExclusive,
            o => o.Items);

        var aggregated = orders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.ProductCode)
            .Select(g => new { Code = g.Key, TotalQuantity = g.Sum(i => i.Quantity) })
            .OrderByDescending(x => x.TotalQuantity)
            .ThenBy(x => x.Code)
            .Take(5)
            .ToList();

        var topCodes = aggregated.Select(x => x.Code).ToList();
        var products = _productRepository.GetAll(
            p => topCodes.Contains(p.Code),
            p => p.Images);

        var productByCode = products.ToDictionary(p => p.Code);

        var result = aggregated
            .Where(a => productByCode.ContainsKey(a.Code))
            .Select(a =>
            {
                var product = productByCode[a.Code];
                return new TopProductReportItemResponse
                {
                    Id = product.Id,
                    Code = product.Code,
                    Name = product.Name,
                    TotalQuantity = a.TotalQuantity,
                    ImageUrls = product.Images
                        .OrderBy(i => i.Index)
                        .Select(i => $"/api/v1/products/{product.Id}/images/{i.Index}")
                        .ToList(),
                };
            })
            .OrderByDescending(r => r.TotalQuantity)
            .ThenBy(r => r.Code)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<SalesReportResponse> GetSales(SalesReportRequest request)
    {
        throw new NotImplementedException();
    }
}
