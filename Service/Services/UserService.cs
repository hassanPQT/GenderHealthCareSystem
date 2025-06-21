using BussinessObject;
using Repository.IRepositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepositories)
        {
            _userRepository = userRepositories;
        }

        public Task<List<User>> GetStaffsAsync() => _userRepository.GetUsersByRoleAsync("STAFF");
        public Task<List<User>> GetConsultantsAsync() => _userRepository.GetUsersByRoleAsync("CONSULTANT");

        public Task<User?> GetByIdAsync(Guid id) => _userRepository.GetUserByIdAsync(id);

        public Task AddStaffAsync(User user)
        {
            user.Role = "STAFF";
            return _userRepository.AddUserAsync(user);
        }

        public Task AddConsultantAsync(User user)
        {
            user.Role = "CONSULTANT";
            return _userRepository.AddUserAsync(user);
        }

        public Task UpdateAsync(User user) => _userRepository.UpdateUserAsync(user);
        public Task DeleteAsync(Guid id) => _userRepository.DeleteUserAsync(id);

		public async Task<User?> GetUserByEmail(string email)
		{
			return await _userRepository.GetUserByEmail(email);
		}

		public async Task<User?> FindAccountById(Guid userId)
		{
			return await _userRepository.FindAccountById(userId);
		}

		public async Task<User?> UpdateAccount(User user)
		{
			return await _userRepository.UpdateAccount(user);
		}
	}
}
