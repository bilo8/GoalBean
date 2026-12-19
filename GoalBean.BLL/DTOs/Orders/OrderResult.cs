namespace GoalBean.BLL.DTOs.Orders
{
    public enum OrderError
    {
        NotFound,
        TableNotFound,
        TableInactive,
        TableOccupied,
        ProductNotFound,
        ProductUnavailable,
        ItemNotFound,
        InvalidQuantity,
        OrderClosed,
        SettingsMissing,
        InvalidTotal,
        WriteConflict
    }

    public record OrderResult(
        CafeOrderDto? Data = null,
        OrderError? Error = null);
}