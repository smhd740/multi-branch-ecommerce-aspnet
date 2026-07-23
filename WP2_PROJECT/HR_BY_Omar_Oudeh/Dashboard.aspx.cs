using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WP2_PROJECT.HR_BY_Omar_Oudeh
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetQuickActionsPermissions();
                LoadStatistics();
                LoadRecentActivities();
            }
        }

        private void SetQuickActionsPermissions()
        {
            bool isManager = HR.IsHRManager();

            actionDepartments.Visible = isManager;
            actionEmployeeStatus.Visible = isManager;
            actionRoleManagement.Visible = isManager;
            actionAssignEmployeeDepartment.Visible = isManager;
        }

        private void LoadStatistics()
        {
            string cs = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                lblTotalEmployees.Text = ExecuteScalar(con,
                    "SELECT COUNT(*) FROM PERSONAL_INFORMATION p INNER JOIN ROLE r ON p.role_id=r.role_id WHERE r.type='Employee'");

                lblTotalDepartments.Text = ExecuteScalar(con,
                    "SELECT COUNT(*) FROM DEPARTMENT");

                lblNewEmployees.Text = ExecuteScalar(con,
                    "SELECT COUNT(*) FROM (SELECT TOP 10 personal_id FROM PERSONAL_INFORMATION ORDER BY personal_id DESC)t");

                lblOnLeave.Text = ExecuteScalar(con,
                    @"SELECT COUNT(*) FROM PERSONAL_INFORMATION p
                      LEFT JOIN EMPLOYEE_STATUS es ON p.employee_status_id=es.employee_status_id
                      WHERE es.status LIKE '%Leave%'");
            }
        }

        private string ExecuteScalar(SqlConnection con, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object val = cmd.ExecuteScalar();
                return val == null ? "0" : val.ToString();
            }
        }

        private void LoadRecentActivities()
        {
            string cs = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = @"
                    SELECT TOP 10
                        p.firstName + ' ' + p.lastName AS EmployeeName,
                        ISNULL(d.department_name,'No Department') AS Department
                    FROM PERSONAL_INFORMATION p
                    LEFT JOIN DEPARTMENT d ON p.department_id=d.department_id
                    ORDER BY p.personal_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptRecentActivity.DataSource = dt;
                rptRecentActivity.DataBind();
            }
        }
    }
}
