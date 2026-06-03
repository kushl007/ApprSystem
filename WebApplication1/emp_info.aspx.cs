using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
	public partial class emp_info : System.Web.UI.Page
	{
		//Step-1
		SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["constring"]);
		protected void Page_Load(object sender, EventArgs e)
		{
			if(IsPostBack==false)
			{
              ShowEmp_Info();
			}
			//ShowEmp_Info();
		}

		public void ShowEmp_Info()
		{
			//step-1
			//SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["constring"]);
			//step-2
			//SqlCommand cmd = new SqlCommand("Select*From Employee", con);
			SqlCommand cmd = new SqlCommand("DisplayEmpData", con);
			cmd.CommandType = CommandType.StoredProcedure;
			//step-3
			DataTable dt = new DataTable();
			//step-4
			SqlDataAdapter da = new SqlDataAdapter(cmd);
			da.Fill(dt);

			grid1.DataSource = dt;
			grid1.DataBind();
		}

		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			//step-2
			SqlCommand s = new SqlCommand("InsertEmpdata",con);
			s.CommandType = CommandType.StoredProcedure;
			//step-3
			string Name;
			int Age;
			string Post;
			Name=txtName.Text;
			Age=Convert.ToInt32(txtAge.Text);
			Post=txtPost.Text;

			s.Parameters.AddWithValue("@N", Name);
			s.Parameters.AddWithValue("@A", Age);
			s.Parameters.AddWithValue("@P", Post);

			//step-4
			con.Open();
			int n=s.ExecuteNonQuery();
			if (n > 0)
			{
				lblMsg.Text = "Data is saved";
				ShowEmp_Info();
			}
			else
			{
				lblMsg.Text = "Data is not saved";
			}
			con.Close();
		}
	}
}