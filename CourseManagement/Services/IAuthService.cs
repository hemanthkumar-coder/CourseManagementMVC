using CourseManagement.DTOs;

namespace CourseManagement.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<LoginObj> LoginAsync(LoginDto dto);
    }
}
