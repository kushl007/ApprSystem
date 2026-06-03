using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace WebApplication1
{
	public partial class UpdateStudentData : System.Web.UI.Page
	{
		SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["constring"]);
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void btnShow_Click(object sender, EventArgs e)
        {
			//step-1
			//SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["constring"]);
			//step-2
			//SqlCommand cmd = new SqlCommand("Select*From Employee", con);
			SqlCommand cmd = new SqlCommand("DisplayDataOnRollNumber", con);
			cmd.CommandType = CommandType.StoredProcedure;
			//step-3
			int id=Convert.ToInt32(txtEmp_ID.Text);
			DataTable dt = new DataTable();
			cmd.Parameters.AddWithValue("emp_id", id);
			//step-4
			SqlDataAdapter da = new SqlDataAdapter(cmd);
			da.Fill(dt);

			
			txtName.Text = dt.Rows[0]["Emp_Name"].ToString();
			txtAge.Text = dt.Rows[0]["Emp_age"].ToString();
			txtPost.Text = dt.Rows[0]["Emp_post"].ToString();
		}

		protected void btnUpdate_Click(object sender, EventArgs e)
		{
			//step-2
			SqlCommand s = new SqlCommand("UpdateEmployeeData", con);
			s.CommandType = CommandType.StoredProcedure;
			//step-3
			int id;
			string Name;
			int Age;
			string Post;
			id=Convert.ToInt32(txtEmp_ID.Text);
			Name = txtName.Text;
			Age = Convert.ToInt32(txtAge.Text);
			Post = txtPost.Text;

			s.Parameters.AddWithValue("@emp_id", id);
			s.Parameters.AddWithValue("@name", Name);
			s.Parameters.AddWithValue("@age", Age);
			s.Parameters.AddWithValue("@post", Post);

			//step-4
			con.Open();
			int n = s.ExecuteNonQuery();
			if (n > 0)
			{
				lblMsg.Text = "Data Update Succesfully";
				Refrashdata();
			}
			else
			{
				lblMsg.Text = "Data is not Update Succesfully";
			}
			con.Close();
		}

		protected void btnDelete_Click(object sender, EventArgs e)
		{
			//step-2
			SqlCommand s = new SqlCommand("DeleteEmpData", con);
			s.CommandType = CommandType.StoredProcedure;
			//step-3
			int id;
			string Name;
			int Age;
			string Post;
			id = Convert.ToInt32(txtEmp_ID.Text);
			

			s.Parameters.AddWithValue("@emp_id", id);

			//step-4
			con.Open();
			int n = s.ExecuteNonQuery();
			if (n > 0)
			{
				lblMsg.Text = "Data Delete Succesfully";
				Refrashdata();
			}
			else
			{
				lblMsg.Text = "Data is not Delete Succesfully";
			}
			con.Close();
		}

		public void Refrashdata()
		{
			txtEmp_ID.Text = "";
			txtName.Text = "";
			txtAge.Text = "";
			txtPost.Text = "";
		}
	}
}