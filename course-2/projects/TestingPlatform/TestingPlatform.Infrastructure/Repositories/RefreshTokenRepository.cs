using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Exceptions;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class RefreshTokenRepository(AppDbContext _db, IMapper mapper) : IRefreshTokenRepository
    {
        public async Task<RefreshTokenDto> RevokeRefreshTokenAsync(string tokenRaw)
        {
            var hash = HashRefreshToken(tokenRaw);
            var refreshToken = await _db.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.TokenHash == hash);

            if(refreshToken == null)
            {
                throw new EntityNotFoundException("Токен не найден");
            }
            //refreshToken.ExpiresAt = DateTime.UtcNow;
            //refreshToken.IsActive = false;
            refreshToken.RevokedAt = DateTime.UtcNow;
            _db.RefreshTokens.Update(refreshToken);
            await _db.SaveChangesAsync();

            return new RefreshTokenDto()
            {
                User = mapper.Map<UserDto>(refreshToken.User),
                Expires = refreshToken.ExpiresAt
            };
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt)
        {
            var hash = HashRefreshToken(tokenRaw);
            var token = new RefreshToken
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt,
                TokenHash = hash
            };

            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }
        private static string HashRefreshToken(string tokenRaw)
        {
            using var sha = SHA256.Create(); //для чего этот юзинг?
            var bytes = Encoding.UTF8.GetBytes(tokenRaw);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
