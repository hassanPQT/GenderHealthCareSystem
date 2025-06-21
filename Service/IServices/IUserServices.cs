using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IUserServices
    {
        List<User> GetAllUsers();
        User GetUserById(Guid userId);
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(Guid userId);
        bool GetUserByEmail(string email);
    }
}
