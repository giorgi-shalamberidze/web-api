using WorkProject.Data;
using WorkProject.Interfaces;
using WorkProject.Models;
using Microsoft.EntityFrameworkCore;

namespace WorkProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username.ToLower() == username.ToLower() &&
                u.Password == password);

            return user;
        }
    }
}  
