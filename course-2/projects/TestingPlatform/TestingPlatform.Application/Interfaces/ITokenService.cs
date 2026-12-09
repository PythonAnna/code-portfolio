using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces
{
    public interface ITokenService
    {
        public string CreateAccessToken(UserDto user);
        public string CreateRefreshToken();
    }
}
