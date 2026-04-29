using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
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
    IRepository<User> userRepository,
    IReportValidator validator) : IReportService
{
    private readonly IRepository<Order> _orderRepository = orderRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IRepository<User> _userRepository = userRepository;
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
        _validator.ValidateForSales(request);

        var predicate = BuildSalesOrderPredicate(request);

        var orders = predicate is null
            ? _orderRepository.GetAll()
            : _orderRepository.GetAll(predicate);

        var byPeriodThenClient = orders
            .GroupBy(o => new { Year = o.CreatedAt.Year, Month = o.CreatedAt.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(period =>
            {
                var clientTotals = period
                    .GroupBy(o => o.ClientId)
                    .Select(cg =>
                    (
                        ClientId: cg.Key,
                        TotalAmount: cg.Sum(o => o.Total)
                    ))
                    .ToList();

                var clientIds = clientTotals.Select(ct => ct.ClientId).Distinct().ToList();

                var users = _userRepository.GetAll(u => clientIds.Contains(u.Id));
                var namesByClientId = users.ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}");

                var clients = clientTotals
                    .Select(ct =>
                    {
                        namesByClientId.TryGetValue(ct.ClientId, out var clientName);
                        return new SalesReportClientResponse
                        {
                            ClientId = ct.ClientId,
                            ClientName = clientName ?? string.Empty,
                            TotalAmount = ct.TotalAmount,
                        };
                    })
                    .OrderByDescending(c => c.TotalAmount)
                    .ThenByDescending(c => c.ClientName, StringComparer.Ordinal)
                    .ToList();

                var periodTotal = clients.Sum(c => c.TotalAmount);

                return new SalesReportPeriodResponse
                {
                    Year = period.Key.Year,
                    Month = period.Key.Month,
                    Clients = clients,
                    PeriodTotal = periodTotal,
                };
            })
            .ToList();

        var grandTotal = byPeriodThenClient.Sum(p => p.PeriodTotal);

        return Task.FromResult(new SalesReportResponse
        {
            Periods = byPeriodThenClient,
            GrandTotal = grandTotal,
        });
    }

    private static Expression<Func<Order, bool>>? BuildSalesOrderPredicate(SalesReportRequest request)
    {
        var fromEmpty = string.IsNullOrWhiteSpace(request.DateFrom);
        var toEmpty = string.IsNullOrWhiteSpace(request.DateTo);
        if(fromEmpty && toEmpty)
        {
            return null;
        }

        var dateFrom = DateOnly.ParseExact(request.DateFrom!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var dateTo = DateOnly.ParseExact(request.DateTo!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        return o => o.CreatedAt >= fromUtc && o.CreatedAt < toUtcExclusive;
    }
}
