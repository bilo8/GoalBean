namespace GoalBean.BLL.DTOs.Categories
{
    public enum CategoryError
    {
        NotFound,
        DuplicateName,
        HasProducts,
        InvalidName
    }

    public record CategoryResult(
        CategoryDto? Data = null,
        CategoryError? Error = null);
}