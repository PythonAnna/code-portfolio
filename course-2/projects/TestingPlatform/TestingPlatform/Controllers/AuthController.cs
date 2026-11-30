using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthRepository authRepository) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Authorize([FromBody] AuthRequest authRequest)
        {
            var userLoginDto = new UserLoginDto
            {
                Login = authRequest.Login,
                Password = authRequest.Password
            };

            var user = await authRepository.AuthorizeUser(userLoginDto);

            return Ok(new AuthResponse
            {
                Id = user.Id,
                Login = user.Login,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                Role = user.Role
            });
        }
    }
}
