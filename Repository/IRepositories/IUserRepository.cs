using BussinessObject;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<User?> GetUserByIdAsync(Guid id);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(Guid id);

        Task<User?> GetUserByEmail(string email);
		Task<User?> FindAccountById(Guid userId);
		Task<User?> UpdateAccount(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByPhoneAsync(string phoneNumber);
    }
}
