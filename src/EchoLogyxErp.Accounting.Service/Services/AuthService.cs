using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Service.Security;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IAuthService
    {
        AuthResult TryLogin(string userName, string password);
    }

    public class AuthResult
    {
        public bool Success { get; set; }

        public string ErrorMessage { get; set; }

        public PortalUser User { get; set; }
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public AuthResult TryLogin(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
            {
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "User name and password are required."
                };
            }

            var user = _userRepository.GetUserByUserName(userName.Trim());
            if (user == null || !user.IsActive)
            {
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Invalid user name or password."
                };
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Invalid user name or password."
                };
            }

            if (user.CompanyId <= 0)
            {
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Your account is not assigned to a company. Contact an administrator."
                };
            }

            _userRepository.UpdateLastLogin(user.UserId);

            return new AuthResult
            {
                Success = true,
                User = new PortalUser
                {
                    UserId = user.UserId,
                    CompanyId = user.CompanyId,
                    CompanyName = user.CompanyName ?? string.Empty,
                    UserName = user.UserName,
                    DisplayName = user.DisplayName,
                    RoleCode = user.RoleCode,
                    RoleName = user.RoleName
                }
            };
        }
    }
}