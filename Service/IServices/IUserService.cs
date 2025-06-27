using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BussinessObject;

namespace Service.IServices
{
    public interface IUserService
    {
        Task<List<User>> GetStaffsAsync();
        Task<List<User>> GetConsultantsAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task AddStaffAsync(User user);
        Task AddConsultantAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
		Task<User?> GetUserByEmail(string email);
		Task<List<User>> GetUsersByRoleAsync(string role);

	}
}
