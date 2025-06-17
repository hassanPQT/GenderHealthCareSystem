using BussinessObject;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class UserService : IServices.IUserService
    {
        private readonly IUserRepositories _userRepository;
        public UserService(IUserRepositories userRepositories)
        {
            _userRepository = userRepositories;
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
