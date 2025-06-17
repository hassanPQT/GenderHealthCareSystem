using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface IUserRepositories
    {
        Task<User?> FindAccountById(Guid userId);
        Task<User?> UpdateAccount(User user);
	}
}
