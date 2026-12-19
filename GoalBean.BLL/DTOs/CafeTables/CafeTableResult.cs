namespace GoalBean.BLL.DTOs.CafeTables
{
    public enum CafeTableError
    {
        NotFound,
        InvalidDetails,
        DuplicateNumber,
        HasOpenOrder
    }

    public record CafeTableResult(
        CafeTableDto? Data = null,
        CafeTableError? Error = null);
}