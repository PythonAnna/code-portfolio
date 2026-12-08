using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class AuthRepository(AppDbContext _db, IMapper mapper) : IAuthRepository
    {
        public async Task<UserDto> AuthorizeUser(UserLoginDto userLoginDto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == userLoginDto.Login);
            
            if(user == null)
                throw new ArgumentException("Не верный логин или пароль");

            if(!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.PasswordHash))
                throw new ArgumentException("Не верный логин или пароль");

            //var token = tokenService.CreateAccessToken(mapper.Map<UserDto>(user));
            //return token;

            return mapper.Map<UserDto>(user);
        }
    }
}
