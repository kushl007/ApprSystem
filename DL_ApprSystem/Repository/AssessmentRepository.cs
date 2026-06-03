using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Repository
{
    public class AssessmentRepository:IAssessmentRepository
	{
		Context_ApprSystem _context = new Context_ApprSystem();

		public string InsertAssessmentDetails(AssessmentDetails aa)
		{
			string msg = string.Empty;
			try
			{
				_context.Assessments.Add(aa);
				_context.SaveChanges();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return msg;
		}

		public List<CompetencyMasterDetails> showCompetencyMasterDetails()
		{
			string msg = string.Empty;
			List<CompetencyMasterDetails> roles = new List<CompetencyMasterDetails>();
			try
			{
				roles = _context.Competencies.ToList();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return roles;
		}

		public List<AssessmentDetails> showAssessmentDetails()
		{
			string msg = string.Empty;
			List<AssessmentDetails> roles = new List<AssessmentDetails>();
			try
			{
				roles = _context.Assessments.ToList();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return roles;
		}

		public string InsertCsSDetails(CaseStudySolutionDetails c)
		{
			string msg = string.Empty;
			try
			{
				_context.CaseStudySolutions.Add(c);
				_context.SaveChanges();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return msg;
		}

		public List<CaseStudySolutionDetails> showUpdateCsSDetails()
		{
			string msg = string.Empty;
			List<CaseStudySolutionDetails> roles = new List<CaseStudySolutionDetails>();
			try
			{
				roles = _context.CaseStudySolutions.ToList();
				msg = "Success";
			}
			catch
			{
				msg = "Some Exception";
			}
			return roles;
		}

		public string UpdateCsSDetails(CaseStudySolutionDetails d)
		{
			string msg = string.Empty;
			try
			{
				var res=(from a in _context.CaseStudySolutions
						where a.CSID == d.CSID
						select a).FirstOrDefault();
				if (res != null)
				{
					res.CaseStudy = d.CaseStudy;
					res.AssessmentID = d.AssessmentID;
					res.Soln1 = d.Soln1;
					res.Comp1 = d.Comp1;
					res.Soln2 = d.Soln2;
					res.Comp2 = d.Comp2;
					res.Soln3 = d.Soln3;
					res.Comp3 = d.Comp3;
					res.Soln4 = d.Soln4;
					res.Comp4 = d.Comp4;
					res.IsReviewed = d.IsReviewed;

					_context.CaseStudySolutions.Update(res);
					_context.SaveChanges();
					msg = "Success";
				}
				else
				{
					msg = "Case Study Not Found";
				}
			}
			catch
			{
				msg = "Some Exception";
			}
			return msg;
		}
	}
}
