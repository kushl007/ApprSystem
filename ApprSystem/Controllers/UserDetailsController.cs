using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using DL_ApprSystem.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;


namespace ApprSystem.Controllers
{
    public class UserDetailsController : Controller
    {
        IUserManagementRepository a=new UserManagementRepository();
		IAssessmentRepository b=new AssessmentRepository();
		public IActionResult Index()
        {
            return View();
        }

		[Authorize(Roles = "HRM")]
		[HttpGet]
        public IActionResult Create()
        {
			var role = a.GetAllRoles();
			ViewBag.R = new SelectList(role, "RoleID", "RoleName");
			return View();
        }

		[Authorize(Roles ="HRM")]
		[HttpPost]
		public IActionResult Create(UserDetails u)
		{
            string msg=a.InsertUserDetails(u);
            if(msg == "Success")
            {
				//ViewBag.Message = "Registration Successful";
				return RedirectToAction("Index", "Home");
			}
            else
            {
                ViewBag.Message = "Registration is not Successful";
            }

			return View();
		}

		[AllowAnonymous]
		[HttpGet]
		public async Task<IActionResult> Login()
		{
			return View();
		}

		//[HttpPost]
		//public async Task<IActionResult> Login(string t1, string t2)
		//{
		//	string msg = a.Login(t1,t2);
		//	if (msg == "Login Successfully")
		//	{
		//		await SendConfirmationEmail("kusaldutta322@gmail.com");
		//		return RedirectToAction("Index","Home");
		//	}
		//	else
		//	{
		//		ViewBag.Message = "Data not Login, Wrong Password or Userid";
		//	}

		//	return View();
		//}

		[AllowAnonymous]
		[HttpPost]
		public async Task<IActionResult> Login(string t1, string t2)
		{
			var user = a.Login(t1, t2);

			if (user != null)
			{
				
				var claims = new List<Claim>
		{
			//new Claim(ClaimTypes.Name, user.Name),
			//new Claim(ClaimTypes.NameIdentifier, user.UserID),
			new Claim(ClaimTypes.Role, user.RoleDetails?.RoleName ?? "User")
		};

				var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
				var principal = new ClaimsPrincipal(identity);

				await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

				await SendConfirmationEmail("kusaldutta322@gmail.com");

				return RedirectToAction("Index", "Home");
			}

			ViewBag.Message = "Login failed. Incorrect UserID or Password.";
			return View();
		}


		[HttpGet]
		public IActionResult ResetPassword()
		{
			return View();
		}

		[HttpPost]
		public IActionResult ResetPassword(string t1, string oldPassword, string newPassword, string conPassword)
		{
			string msg = a.ResetPassword(t1, oldPassword, newPassword, conPassword);
			if (msg == "password change successfully")
			{
				ViewBag.Message = "password change successfully";
			}
			else
			{
				ViewBag.Message = "password does not change successfully";
			}

			return View();
		}

		[HttpGet]
		public IActionResult insertAssessmentDetails()
		{
			return View();
		}

		[HttpPost]
		public IActionResult insertAssessmentDetails(AssessmentDetails A)
		{
			string msg = b.InsertAssessmentDetails(A);
			if (msg == "Success")
			{
				//ViewBag.Message = "Registration Successful";
				return RedirectToAction("Index","Home");
			}
			else
			{
				ViewBag.Message = "Registration is not Successful";
			}

			return View();
		}

		[HttpGet]
		public IActionResult insertCaseStudySolutionDetails()
		{
			var showAs = b.showAssessmentDetails();
			ViewBag.A = new SelectList(showAs, "AssessmentID", "AssessmentName");
			var showCm=b.showCompetencyMasterDetails();
			ViewBag.C = new SelectList(showCm, "CID", "CDescription");
			return View();
		}

		[HttpPost]
		public IActionResult insertCaseStudySolutionDetails(CaseStudySolutionDetails c)
		{
			string msg = b.InsertCsSDetails(c);
			if (msg == "Success")
			{
				//ViewBag.Message = "Registration Successful";
				return RedirectToAction("Index", "Home");
			}
			else
			{
				ViewBag.Message = "Registration is not Successful";
			}

			return View();
		}

		[HttpGet]
		public IActionResult updateCaseStudySolutionDetails()
		{
			var showAs = b.showAssessmentDetails();
			ViewBag.Aa = new SelectList(showAs, "AssessmentID", "AssessmentName");
			var showCm = b.showCompetencyMasterDetails();
			ViewBag.Cc = new SelectList(showCm, "CID", "CDescription");
			var showCss=b.showUpdateCsSDetails();
			ViewBag.Css = new SelectList(showCss, "CSID","CSID");
			return View();
		}

		[HttpPost]
		public IActionResult updateCaseStudySolutionDetails(CaseStudySolutionDetails e)
		{
			string msg = b.UpdateCsSDetails(e);
			if (msg == "Success")
			{
				//ViewBag.Message = "Registration Successful";
				return RedirectToAction("Index", "Home");
			}
			else
			{
				ViewBag.Message = "Registration is not Successful";
			}

			return View();
		}

		private async Task SendConfirmationEmail(string toEmail)
		{
			var smtpClient = new System.Net.Mail.SmtpClient("smtp.gmail.com")
			{
				Port = 587,
				Credentials = new System.Net.NetworkCredential("kusaldutta322@gmail.com", "eeox teum ahow btpz"),
				EnableSsl = true,
			};

			var mailMessage = new System.Net.Mail.MailMessage
			{
				From = new System.Net.Mail.MailAddress("kusaldutta322@gmail.com"),
				Subject = "Login Successful",
				Body = "<h1>Hi, Kushal</h1><p>You have successfully logged into your account at " + DateTime.Now + ".</p>",
				IsBodyHtml = true,
			};
			mailMessage.To.Add(toEmail);

			await smtpClient.SendMailAsync(mailMessage);
		}

	}
}
