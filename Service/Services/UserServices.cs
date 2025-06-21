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
    public class UserServices : IUserServices
    {
        private readonly IUserRepositories _userRepositories;
        public UserServices(IUserRepositories userRepositories)
        {
            _userRepositories = userRepositories;
        }
        public void AddUser(User user)
        {
            _userRepositories.AddUser(user);
        }

        public void DeleteUser(Guid userId)
        {
            _userRepositories.DeleteUser(userId);
        }

        public List<User> GetAllUsers()
        {
            return _userRepositories.GetAllUsers();
        }

        public User GetUserById(Guid userId)
        {
            return _userRepositories.GetUserById(userId);
        }

        public void UpdateUser(User user)
        {
            _userRepositories.UpdateUser(user);
        }

        public bool GetUserByEmail(string email)
        {
            var emailExists = _userRepositories.GetUserByEmail(email);
            return emailExists;
        }
    }
}
