namespace GoalBean.DAL.Models;

public class CafeTable
{
    public int CafeTableId { get; set; }

    public int TableNumber { get; set; }

    public int SeatCapacity { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<CafeOrder> Orders { get; set; }
        = new List<CafeOrder>();
}