using DarkKitchen.Application.DTOs.Report.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IReportValidator
{
    void ValidateForTopProducts(TopProductsReportRequest request);
    void ValidateForSales(SalesReportRequest request);
}
