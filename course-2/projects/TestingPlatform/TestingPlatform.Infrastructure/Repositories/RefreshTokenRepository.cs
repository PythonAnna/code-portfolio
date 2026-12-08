using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Exceptions;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class RefreshTokenRepository(AppDbContext _db) : IRefreshTokenRepository
    {
        public async Task RevokeRefreshTokenAsync(string tokenRaw)
        {
            var hash = HashRefreshToken(tokenRaw);
            var refreshToken = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == hash);

            if(refreshToken == null)
            {
                throw new EntityNotFoundException("Токен не найден");
            }
            refreshToken.ExpiresAt = DateTime.UtcNow;
            refreshToken.IsActive = false;

            await _db.SaveChangesAsync();
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt)
        {
            var token = new RefreshToken
            {
                UserId = userId,
                ExpiresAt = expiresAt,
                TokenHash = BCrypt.Net.BCrypt.HashPassword(tokenRaw)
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
