using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
	[Table("UserDetails")]
	public class UserDetails
    {
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required]
		public string UserID { get; set; }

		[Required]
		public string Password { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public string EmpID { get; set; }

		[Required]
		[EmailAddress]
		public string Email { get; set; }

		[Required]
		public int RoleID { get; set; }

		public string? CreatedBy { get; set; }

		public DateTime? CreatedDate { get; set; }

		public string? ModifiedBy { get; set; }

		public DateTime? ModifiedDate { get; set; }

		[Required]
		public bool IsActive { get; set; }

		public DateTime? PasswordChangeDate { get; set; }

		[ForeignKey("RoleID")]
		public virtual RoleDetails RoleDetails { get; set; }


	}
}
