using BussinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{

    public class UserRepositories : IRepositories.IUserRepositories
    {
        private readonly AppDbContext _context;
        public UserRepositories(AppDbContext context)
        {
            _context = context;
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

	}
}
