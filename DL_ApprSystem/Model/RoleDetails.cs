using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class RoleDetails
    {
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int RoleID { get; set; } 

		[Required]
		public string RoleName { get; set; } 

		public string? Description { get; set; } 

		public DateTime? CreatedDate { get; set; } 


	}
}
