namespace GoalBean.DAL.Repositories.Orders
{
    public class OrderWriteConflictException : Exception
    {
        public OrderWriteConflictException(Exception inner)
            : base("The order changed concurrently.", inner)
        {
        }
    }
}