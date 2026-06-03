using DL_ApprSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Abstract
{
    public interface IUserManagementRepository
    {
		List<RoleDetails> GetAllRoles();
		string InsertUserDetails(UserDetails u);

		UserDetails Login(string I, string P);

		//string Login(string I, string P);

		string ResetPassword(string I, string P, string np, string rnp);

	}
}
