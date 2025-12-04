using Hospital_Managment.Application.Interfaces;
using Hospital_Managment.Domain.Entities;
using Hospital_Managment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Managment.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _ctx;
        public UserRepository(AppDbContext _ctx) => this._ctx = _ctx;

        public async Task AddAsync(User user)
        {
            await _ctx.Users.AddAsync(user);
        }

        public  Task<User?> GetByEmailAsync(string email)
            => _ctx.Users
                   .Include(u => u.RefreshTokens)
                   .FirstOrDefaultAsync(u => u.Email == email);
        

        public Task<User?> GetByIdAsync(Guid id) =>        
            _ctx.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == id);
        

        public Task SaveChangesAsync()
            => _ctx.SaveChangesAsync();
    }
}
