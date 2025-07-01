using BussinessObject;
using Repository.IRepositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        // Sửa đúng tên constructor + inject đúng interface IUserRepository
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public Task<List<User>> GetStaffsAsync() => _repo.GetUsersByRoleAsync("STAFF");
        public Task<List<User>> GetConsultantsAsync() => _repo.GetUsersByRoleAsync("CONSULTANT");
        public Task<List<User>> GetUsersAsync() => _repo.GetUsersByRoleAsync("USER");

        public Task<User?> GetByIdAsync(Guid id) => _repo.GetUserByIdAsync(id);

        public Task AddStaffAsync(User user)
        {
            user.Role = "STAFF";
            return _repo.AddUserAsync(user);
        }

        public Task AddConsultantAsync(User user)
        {
            user.Role = "CONSULTANT";
            return _repo.AddUserAsync(user);
        }

        public Task AddUserAsync(User user)
        {
            user.Role = "USER";
            return _repo.AddUserAsync(user);
        }

        public Task UpdateAsync(User user) => _repo.UpdateUserAsync(user);
        public Task DeleteAsync(Guid id) => _repo.DeleteUserAsync(id);
        public Task<User?> GetUserByEmailAsync(string email) => _repo.GetUserByEmailAsync(email);
        public Task<User?> GetUserByAsync(Guid id) => _repo.GetUserByIdAsync(id);
        public Task<User?> GetUserByPhoneAsync(string phoneNumber) => _repo.GetUserByPhoneAsync(phoneNumber);
    }
}
