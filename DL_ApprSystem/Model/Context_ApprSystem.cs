using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class Context_ApprSystem : DbContext
    {
		public DbSet<UserDetails> Users { get; set; }
		public DbSet<RoleDetails> RoleDetails { get; set; }
		public DbSet<AssessmentDetails> Assessments { get; set; }
		public DbSet<CompetencyMasterDetails> Competencies { get; set; }
		public DbSet<CaseStudySolutionDetails> CaseStudySolutions { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if(!optionsBuilder.IsConfigured)
			{
				optionsBuilder.UseSqlServer("Server=MSI\\SQLEXPRESS;Database=ApprSystem;Integrated Security=true;TrustServerCertificate=True;");
			}
			base.OnConfiguring(optionsBuilder);
		}
	}
}
