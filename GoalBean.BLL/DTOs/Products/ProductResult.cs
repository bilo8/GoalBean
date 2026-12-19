namespace GoalBean.BLL.DTOs.Products
{
    public enum ProductError
    {
        NotFound,
        CategoryNotFound,
        DuplicateName,
        InvalidName,
        InvalidPrice
    }

    public record ProductResult(
        ProductDto? Data = null,
        ProductError? Error = null);
}