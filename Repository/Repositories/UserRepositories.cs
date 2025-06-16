using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class UserRepositories : IRepositories.IUserRepositories
    {
        public void AddUser(User user)
        {
            using var context = new AppDbContext();
            try
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteUser(Guid userId)
        {
            using var context = new AppDbContext();
            try
            {
                var user = GetUserById(userId);
                if (user == null)
                {
                    context.Users.Remove(user);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<User> GetAllUsers()
        {
            using var context = new AppDbContext();
            try
            {
                return context.Users.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public User GetUserById(Guid userId)
        {
            using var context = new AppDbContext();
            try
            {
                var user = context.Users.FirstOrDefault(u => u.UserId == userId);
                if (user == null)
                {
                    throw new Exception("User not found");
                }
                return user;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateUser(User user)
        {
            using var context = new AppDbContext();
            try
            {
                var updatedUser = GetUserById(user.UserId);
                if (updatedUser == null)
                {
                    throw new Exception("User not found");
                }
                context.Entry<User>(updatedUser).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
