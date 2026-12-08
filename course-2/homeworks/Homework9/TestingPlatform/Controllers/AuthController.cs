using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Services;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class AuthController(IAuthRepository authRepository, ITokenService token, IMapper mapper) : ControllerBase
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

            var accessToken = token.CreateAccessToken(user);
            //var token = await authRepository.AuthorizeUser(userLoginDto);

            return Ok(new { Token = accessToken }); 
        }
    }
}
