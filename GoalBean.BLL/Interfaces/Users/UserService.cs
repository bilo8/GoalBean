using GoalBean.BLL.DTOs.Users;
using GoalBean.BLL.Interfaces.Users;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Users;

namespace GoalBean.BLL.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<CreateWaiterResult> CreateWaiterAsync(
            CreateWaiterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return new CreateWaiterResult(
                    null, new[] { "All fields are required." });
            }

            var email = dto.Username.Trim();

            var user = new AppUser
            {
                FullName = dto.FullName.Trim(),
                UserName = dto.Username.Trim(),
                IsActive = true
            };

            var (createdUser, result) =
                await _userRepository.CreateWaiterAsync(
                    user, dto.Password);

            if (!result.Succeeded || createdUser == null)
            {
                var errors = result.Errors.ToArray();

                bool conflict = errors.Any(e =>
                    e.Code == "DuplicateEmail" ||
                    e.Code == "DuplicateUserName");

                return new CreateWaiterResult(
                    null,
                    errors.Select(e => e.Description).ToArray(),
                    conflict);
            }

            var waiter = new WaiterDto
            {
                Id = createdUser.Id,
                FullName = createdUser.FullName,
                Username = createdUser.UserName ?? string.Empty
            };

            return new CreateWaiterResult(
                waiter, Array.Empty<string>());
        }
    }
}