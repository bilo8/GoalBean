using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.CafeTables
{
    public class CafeTableUpsertDto
    {
        [Range(1, int.MaxValue)]
        public int TableNumber { get; set; }

        [Range(1, int.MaxValue)]
        public int SeatCapacity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}