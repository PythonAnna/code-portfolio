using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Services;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class AuthController(IAuthRepository authRepository, ITokenService tokenService, IMapper mapper) : ControllerBase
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

            var accessToken = tokenService.CreateAccessToken(user);
            await GenerateAndSetRefreshTokenAsync(user.Id);

            return Ok(new { Token = accessToken }); 
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (Request.Cookies.TryGetValue("refreshToken", out var token))
            {
                return Unauthorized();
            }
        }
        private async Task GenerateAndSetRefreshTokenAsync(int userId)
        {
            var token = tokenService.CreateRefreshToken();
            var expires = DateTime.UtcNow.AddDays(opts.Value.RefreshTokenDays);
            await RefreshTokenRepository.SaveRefreshTokenAsync(userId, token, expires);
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
