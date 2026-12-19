namespace GoalBean.BLL.DTOs.Authentication
{
    public class AuthUserDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public IList<string> Roles { get; set; } = new List<string>();
    }
}