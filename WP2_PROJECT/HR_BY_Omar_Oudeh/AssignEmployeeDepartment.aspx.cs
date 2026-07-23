using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.HR_BY_Omar_Oudeh
{
    public partial class AssignEmployeeDepartment : Page
    {
        string cs = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadDepartments();
                LoadRoles();
                LoadGrid();
            }
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT personal_id, firstName + ' ' + lastName AS FullName 
            FROM PERSONAL_INFORMATION p 
            INNER JOIN ROLE r ON p.ROLE_ID = r.ROLE_ID
            WHERE r.type ='Employee' OR r.type = 'Admin'"
                    , con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlEmployee.DataSource = dt;
                ddlEmployee.DataTextField = "FullName";
                ddlEmployee.DataValueField = "personal_id";
                ddlEmployee.DataBind();
            }
        }

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT department_id, department_name FROM DEPARTMENT",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDepartment.DataSource = dt;
                ddlDepartment.DataTextField = "department_name";
                ddlDepartment.DataValueField = "department_id";
                ddlDepartment.DataBind();
            }
        }

        private void LoadRoles()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT role_id, type FROM ROLE WHERE type <> 'Customer'",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlRole.DataSource = dt;
                ddlRole.DataTextField = "type";
                ddlRole.DataValueField = "role_id";
                ddlRole.DataBind();
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = @"
                    UPDATE PERSONAL_INFORMATION
                    SET department_id=@dept, role_id=@role
                    WHERE personal_id=@pid";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@dept", ddlDepartment.SelectedValue);
                cmd.Parameters.AddWithValue("@role", ddlRole.SelectedValue);
                cmd.Parameters.AddWithValue("@pid", ddlEmployee.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "Employee assigned successfully ✅";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadGrid();
        }

        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                p.firstName + ' ' + p.lastName AS EmployeeName,
                d.department_name,
                r.type AS role_type
            FROM PERSONAL_INFORMATION p
            INNER JOIN DEPARTMENT d ON p.department_id=d.department_id
            INNER JOIN ROLE r ON p.role_id=r.role_id",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }
    }
}