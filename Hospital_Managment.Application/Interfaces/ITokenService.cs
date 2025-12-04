using Hospital_Managment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Managment.Application.Interfaces
{
    public interface ITokenService
    {
        Task<(string accessToken, DateTime expiresAt)> CreateAccessTokenAsync(User user);
        Task<(string refreshTokenPlain, string refreshTokenHash, DateTime expiresAt)> CreateRefreshTokenAsync(User user);
        string HashToken(string token);
    }
}
