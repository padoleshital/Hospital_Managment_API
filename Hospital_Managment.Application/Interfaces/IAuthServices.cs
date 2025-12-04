using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Managment.Application.Interfaces
{
    public interface IAuthServices
    {
        Task RegisterAsync(SignUpRequest dto);
        Task<AuthResponse> LoginAsync(LoginRequest dto);
        Task<AuthResponse> RefreshAsync(string refreshToken);
        Task RevokeRefreshTokenAsync(string refreshToken);
    }
}
