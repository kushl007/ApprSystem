using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class CaseStudySolutionDetails
    {
		[Key]
		public int CSID { get; set; }

		[Required]
		public string CaseStudy { get; set; }

		[ForeignKey("AssessmentID")]
		public int AssessmentID { get; set; }
		public AssessmentDetails Assessment { get; set; }

		public string? Soln1 { get; set; }

		[ForeignKey("Competency1")]
		public int? Comp1 { get; set; }
		public CompetencyMasterDetails? Competency1 { get; set; }

		public string? Soln2 { get; set; }

		[ForeignKey("Competency2")]
		public int? Comp2 { get; set; }
		public CompetencyMasterDetails? Competency2 { get; set; }

		public string? Soln3 { get; set; }

		[ForeignKey("Competency3")]
		public int? Comp3 { get; set; }
		public CompetencyMasterDetails? Competency3 { get; set; }

		public string? Soln4 { get; set; }

		[ForeignKey("Competency4")]
		public int? Comp4 { get; set; }
		public CompetencyMasterDetails? Competency4 { get; set; }

		public string? CreatedBy { get; set; }

		public bool IsReviewed { get; set; }
	}
}
