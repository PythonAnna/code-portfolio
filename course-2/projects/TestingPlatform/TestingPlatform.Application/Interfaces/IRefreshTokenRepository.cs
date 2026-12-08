using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingPlatform.Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt);
        Task RevokeRefreshTokenAsync(string tokenRaw);
    }
}
