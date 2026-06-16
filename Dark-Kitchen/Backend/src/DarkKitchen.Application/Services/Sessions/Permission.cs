namespace DarkKitchen.Application.Services.Sessions;

public static class Permission
{
    public const string CreateUser = "CreateUser";
    public const string GetUsers = "GetUsers";
    public const string EditUser = "EditUser";
    public const string DeleteUser = "DeleteUser";
    public const string GetClientOrders = "GetClientOrders";

    public const string CreateProduct = "CreateProduct";
    public const string EditProduct = "EditProduct";
    public const string GetProducts = "GetProducts";
    public const string GetProductImage = "GetProductImage";

    public const string CreatePromotion = "CreatePromotion";
    public const string EditPromotion = "EditPromotion";
    public const string GetPromotions = "GetPromotions";
    public const string AssociateProductToPromotion = "AssociateProductToPromotion";
    public const string DisassociateProductFromPromotion = "DisassociateProductFromPromotion";

    public const string Logout = "Logout";

    public const string CreateOrder = "CreateOrder";
    public const string UpdateOrderState = "UpdateOrderState";
    public const string GetOrders = "GetOrders";

    public const string GetReports = "GetReports";

    public const string GetDeliveryTypes = "GetDeliveryTypes";
    public const string CreateDeliveryType = "CreateDeliveryType";
    public const string EditDeliveryType = "EditDeliveryType";

    public const string GetImporters = "GetImporters";
    public const string ImportProducts = "ImportProducts";

    public const string GetAuditLogs = "GetAuditLogs";
}
