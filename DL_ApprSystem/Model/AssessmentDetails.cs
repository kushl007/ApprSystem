using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class AssessmentDetails
    {
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int AssessmentID { get; set; }

		[Required]
		public string AssessmentName { get; set; }

		[DataType(DataType.Date)]
		public DateTime AssmtDate { get; set; }

		public string? Description { get; set; }

		public bool IsActive { get; set; }

		
		public ICollection<CaseStudySolutionDetails>? CaseStudies { get; set; }
	}
}
