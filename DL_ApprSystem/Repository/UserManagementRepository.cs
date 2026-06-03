using ApprSystem_Utility;
using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Repository
{
    public class UserManagementRepository:IUserManagementRepository
    {
        Context_ApprSystem _context= new Context_ApprSystem();

		//public List<UserDetails> GetUserRoles()
		//{
		//	var data = from user in _context.Users
		//			   join role in _context.RoleDetails
		//			   on user.RoleID equals role.RoleID
		//			   select user;


		//	return data.ToList();
		//}

		//public RoleDetails InsertUserDetailsRoleID()
		//{
		//	string msg = string.Empty;
		//	RoleDetails repo = new RoleDetails();
		//	try
		//	{
		//		repo = (from e in _context.RoleDetails
		//				select e).ToList().FirstOrDefault();
		//		msg = "Success";
		//	}
		//	catch
		//	{
		//		msg = "Some Exception";
		//	}
		//	return repo;
		//}

		public List<RoleDetails> GetAllRoles()
		{
			string msg = string.Empty;
			List<RoleDetails> roles = new List<RoleDetails>();
			try
			{
				roles = _context.RoleDetails.ToList();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return roles;
		}


		public string InsertUserDetails(UserDetails u)
		{
			string msg = string.Empty;
			try
			{
				_context.Users.Add(u);
				_context.SaveChanges();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return msg;	
		}

		//public string Login(string I, string P)
		//{
		//	string msg = string.Empty;
		//	//UserDetails res = new UserDetails();
		//	try
		//	{
		//		var res = _context.Users.First(t => t.UserID == I && t.Password == P);
		//		msg = "Login Successfully";
		//	}
		//	catch(Exception ex)
		//	{
		//		msg = "Some Exception";
		//		ErrorLogUtility obj1 = ErrorLogUtility.GetInstance();
		//		obj1.LogErrorMessage(ex.Message+"\n"+ex.StackTrace);
		//	}
		//	return msg;
		//}

		public UserDetails Login(string I, string P)
		{
			try
			{
				// Include role details so you can use RoleName for Claims
				var user = _context.Users
					.Include(u => u.RoleDetails)
					.FirstOrDefault(u => u.UserID == I && u.Password == P);

				return user; // returns null if not found
			}
			catch (Exception ex)
			{
				ErrorLogUtility obj1 = ErrorLogUtility.GetInstance();
				obj1.LogErrorMessage(ex.Message+"\n"+ex.StackTrace);
				return null;
			}
		}


		public string ResetPassword(string I, string P ,string np, string rnp)
		{
			string msg = string.Empty;
			UserDetails res = new UserDetails();
			try
			{
				res = _context.Users.FirstOrDefault(t => t.UserID == I && t.Password == P);
				if (res != null)
				{
					if (np == rnp)
					{
						res.Password = rnp;
						_context.SaveChanges();
					}
				}
				msg = "password change successfully";
			}
			catch
			{
				msg = "Some Exception";
			}
			return msg;
		}


	}
}
