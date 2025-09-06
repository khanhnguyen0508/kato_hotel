using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Model.Dto;
using hotelWeb.Repo.Generic;
using Microsoft.EntityFrameworkCore;

namespace hotelWeb.Repo
{
    public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
    {
        public async Task<User?> GetProfileAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<User?> Login(string username, string password)
        {
            var user = await _dbSet.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == username);

            if (user == null)
            {
                return null;
            }

            bool validPassword = BCrypt.Net.BCrypt.Verify(password, user.Password);
            if (!validPassword) return null;


            return user;
        }

        public async Task<User?> Resigter(RegisterDto registerDto)
        {
            var existing = await _dbSet.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
            if (existing != null)
            {
                return null;
            }

            var newUser = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                Birthday = DateOnly.MaxValue,
                RoleId = 2,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now
            };

            await _dbSet.AddAsync(newUser);
            await _context.SaveChangesAsync();

            return newUser;
        }
    }
}
