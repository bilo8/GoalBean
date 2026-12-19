namespace GoalBean.BLL.DTOs.CafeTables
{
    public class CafeTableDto
    {
        public int CafeTableId { get; set; }
        public int TableNumber { get; set; }
        public int SeatCapacity { get; set; }
        public bool IsActive { get; set; }
    }
}