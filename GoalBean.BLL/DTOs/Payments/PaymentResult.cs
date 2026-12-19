namespace GoalBean.BLL.DTOs.Payments
{
    public enum PaymentError
    {
        OrderNotFound,
        OrderClosed,
        EmptyOrder,
        InvalidMethod,
        InvalidCurrency,
        InvalidAmount,
        ReferenceRequired,
        WriteConflict,
        InvalidReference
    }

    public record PaymentResult(
        ReceiptDto? Receipt = null,
        PaymentError? Error = null);
}