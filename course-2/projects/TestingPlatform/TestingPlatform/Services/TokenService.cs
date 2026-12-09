using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TestingPlatform.API.Settings;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Services
{
    public class TokenService: ITokenService
    {
        private readonly JwtOptions _jwtOptions;
        private readonly byte[] _key;
        public TokenService(IOptions<JwtOptions> options)
        {
            _jwtOptions = options.Value;
            _key = Encoding.UTF8.GetBytes(_jwtOptions.Key);
        }
        public string CreateAccessToken(UserDto user)
        {
            var claims = new List<Claim> 
            { 
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, user.Login)
            };

            var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes);

            var credentials = new SigningCredentials(
                    new SymmetricSecurityKey(_key), 
                    SecurityAlgorithms.HmacSha256
                );

            var token = new JwtSecurityToken(
                    issuer: _jwtOptions.Issuer,
                    audience: _jwtOptions.Audience,
                    claims: claims,
                    expires: expires,
                    signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string CreateRefreshToken()
        {
            var random = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(random);
            return Convert.ToBase64String(random);
        }
    }
}
