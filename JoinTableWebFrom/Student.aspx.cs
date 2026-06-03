using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JoinTableWebFrom
{
	public partial class Student : System.Web.UI.Page
	{
		SqlConnection con=new SqlConnection(ConfigurationManager.AppSettings["connection"]);
		protected void Page_Load(object sender, EventArgs e)
		{
			if (IsPostBack == false)
			{
				//DisplayStudent();
				DisplaySplitStudentCourse();
			}
		}
		//protected void DisplayStudent()
		//{
		//	//step-2
		//	SqlCommand cmd = new SqlCommand("DisplayJoinTable", con);
		//	cmd.CommandType = CommandType.StoredProcedure;
		//	//step-3
		//	DataTable dt=new DataTable();
		//	//step-4
		//	SqlDataAdapter adapter = new SqlDataAdapter(cmd);
		//	adapter.Fill(dt);

		//	student_de.DataSource = dt;
		//	student_de.DataBind();
		//}

		protected void DisplaySplitStudentCourse()
		{
			//step-2
			SqlCommand cmd = new SqlCommand("DisplaySplitTable", con);
			cmd.CommandType = CommandType.StoredProcedure;
			//step-3
			DataSet dt = new DataSet();
			//step-4
			SqlDataAdapter adapter = new SqlDataAdapter(cmd);
			adapter.Fill(dt);

			student_de.DataSource = dt.Tables[0];
			student_de.DataBind();

			course_de.DataSource= dt.Tables[1];
			course_de.DataBind();
		}
	}

}
