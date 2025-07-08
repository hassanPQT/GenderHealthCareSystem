using System.Collections.Generic;
using BussinessObject;

namespace PRN222_Final.Models.ViewModels
{
	public class AdminViewModel
	{
		public List<User> StaffList { get; set; }
		public List<User> ConsultantList { get; set; }
		public List<User> UserList { get; set; }
    }
}
