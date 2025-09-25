using studentPortal.DTOs;

namespace studentPortal.Services
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserInfoDto?> GetUserProfileAsync(string userId);
    }
}
