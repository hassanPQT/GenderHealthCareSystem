using BussinessObject;
using Microsoft.EntityFrameworkCore;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            return await _context.Users
                .Where(u => u.Role == role && !u.IsDeleted)
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {

            return await _context.Users.FindAsync(id);
        }

        public async Task AddUserAsync(User user)
        { 
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }

		public async Task<User?> GetUserByEmail(string email)
		{
            return await _context.Users
				.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
		}

        public async Task<User?> FindAccountById(Guid userId)
		{
			return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
		}

		public async Task<User?> UpdateAccount(User user)
		{
			var userToUpdate = await _context.Users.FindAsync(user.UserId);
			if (userToUpdate == null)
			{
				Console.WriteLine("User not found.");
				return null;
			}

			userToUpdate.FullName = user.FullName;
			userToUpdate.Gender = user.Gender;
			userToUpdate.Email = user.Email;
			userToUpdate.PhoneNumber = user.PhoneNumber;
			userToUpdate.Address = user.Address;
			userToUpdate.Dob = user.Dob;
			userToUpdate.Image = user.Image;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error saving changes: {ex.Message}");
				return null;
			}

			return userToUpdate;
		}
	
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }
        public async Task<User?> GetUserByPhoneAsync(string phoneNumber)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber && !u.IsDeleted);
        }
    }
}
