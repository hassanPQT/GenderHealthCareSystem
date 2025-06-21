using BussinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Repository.IRepositories;

namespace Repository.Repositories { 
public class UserRepositories : IUserRepositories
{
    private readonly AppDbContext _context;


    public UserRepositories(AppDbContext context)
    {
        _context = context;
    }

    public void AddUser(User user)
    {
        try
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public void DeleteUser(Guid userId)
    {
        try
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.IsDeleted = true;
                _context.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public List<User> GetAllUsers()
    {
        try
        {
            return _context.Users.Where(u => !u.IsDeleted && u.Role.Equals("USER")).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public User GetUserById(Guid userId)
    {
        try
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId && !u.IsDeleted && u.Role.Equals("USER"));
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
        try
        {
            var existingUser = _context.Users.Find(user.UserId);
            if (existingUser == null)
            {
                throw new Exception("User not found");
            }

            // Update only the properties you want to change
            _context.Entry(existingUser).CurrentValues.SetValues(user);

            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public bool GetUserByEmail(string email)
    {
        try
        {
            return _context.Users.Any(u => u.Email == email && !u.IsDeleted);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

}
}