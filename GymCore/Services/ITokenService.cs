using GymCore.Services.Dto;

namespace GymCore.Services
{
    public interface ITokenService
    {
        string GenerateToken(UserDto user);
        string RefreshToken();
    }
}
