using BussinessObject;
using Repository;
using Repository.IRepositories;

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
            user.IsDeleted = false;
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
                _context.Users.Remove(user);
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
            return _context.Users.ToList();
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
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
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
            var existingUser = GetUserById(user.UserId);
            if (existingUser == null)
            {
                throw new Exception("User not found");
            }

            _context.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
