using DL_ApprSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Abstract
{
    public interface IAssessmentRepository
    {
		string InsertAssessmentDetails(AssessmentDetails aa);

		List<CompetencyMasterDetails> showCompetencyMasterDetails();

		List<AssessmentDetails> showAssessmentDetails();

		string InsertCsSDetails(CaseStudySolutionDetails c);

		string UpdateCsSDetails(CaseStudySolutionDetails d);

		List<CaseStudySolutionDetails> showUpdateCsSDetails();
	}
}
