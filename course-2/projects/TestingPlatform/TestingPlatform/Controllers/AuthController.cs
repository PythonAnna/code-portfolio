using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TestingPlatform.API.Requests;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Services;
using TestingPlatform.API.Settings;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class AuthController(
        IAuthRepository authRepository, 
        ITokenService tokenService, 
        IRefreshTokenRepository refreshTokenRepository,
        IOptions<JwtOptions> options) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Authorize([FromBody] AuthRequest auth)
        {
            var userLoginDto = new UserLoginDto
            {
                Login = auth.Login,
                Password = auth.Password
            };
            var user = await authRepository.AuthorizeUser(userLoginDto);
            
            await GenerateAndSetRefreshTokenAsync(user.Id);
            
            var accessToken = tokenService.CreateAccessToken(user);

            return Ok(new { Token = accessToken }); 
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            {
                return Unauthorized("Нет refresh токена");
            }
            var refreshTokenDto = await refreshTokenRepository.RevokeRefreshTokenAsync(refreshToken);

            if(refreshTokenDto.Expires < DateTime.UtcNow)
            {
                return Unauthorized("Токен истек");
            }

            var user = refreshTokenDto.User;
            await GenerateAndSetRefreshTokenAsync(user.Id);
            var accessToken = tokenService.CreateAccessToken(user);

            return Ok(new { Token = accessToken });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            {
                return Ok();
            }

            await refreshTokenRepository.RevokeRefreshTokenAsync(refreshToken);
            Response.Cookies.Delete("refreshToken");
            return Ok();
        }
        private async Task GenerateAndSetRefreshTokenAsync(int userId)
        {
            var token = tokenService.CreateRefreshToken();
            var expires = DateTime.UtcNow.AddDays(options.Value.RefreshTokenDays);
            
            await refreshTokenRepository.SaveRefreshTokenAsync(userId, token, expires);
            
            Response.Cookies.Append("refreshToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            });
        }
    }
}
