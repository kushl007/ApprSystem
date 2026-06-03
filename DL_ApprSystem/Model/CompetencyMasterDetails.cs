using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class CompetencyMasterDetails
    {
		[Key]
		public int CID { get; set; }

		[Required]
		public string CDescription { get; set; }

	}
}
