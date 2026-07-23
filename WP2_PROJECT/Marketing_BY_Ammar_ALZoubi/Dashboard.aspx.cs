using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Username"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }
                LoadStatistics();
                LoadRecentActivities();
            }
        }

        private void LoadStatistics()
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    string queryTotalClients = @"
                        SELECT COUNT(*) 
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        WHERE r.type = 'Customer'";

                    using (SqlCommand cmd = new SqlCommand(queryTotalClients, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalClients.Text = result != null ? result.ToString() : "0";
                    }

                    string queryTotalMarketers = @"SELECT COUNT(*) FROM PERSONAL_INFORMATION p
                                                   INNER JOIN DEPARTMENT d ON p.department_id = d.department_id
                                                   WHERE d.department_name = 'Marketing'";
                    using (SqlCommand cmd = new SqlCommand(queryTotalMarketers, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalMarketers.Text = result != null ? result.ToString() : "0";
                    }

                    string queryNewCustomers = @"
                        SELECT COUNT(*) 
                        FROM (
                            SELECT TOP 10 personal_id
                            FROM PERSONAL_INFORMATION p
                            INNER JOIN ROLE r ON p.role_id = r.role_id
                            WHERE r.type = 'Customer'
                            ORDER BY p.personal_id DESC
                        ) AS RecentEmployees";

                    using (SqlCommand cmd = new SqlCommand(queryNewCustomers, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblNewCustomers.Text = result != null ? result.ToString() : "0";
                    }

                    // 4. الموظفين في إجازة
                    string queryVIP = @"SELECT COUNT(*) FROM PERSONAL_INFORMATION p
                                        INNER JOIN CUSTOMER_TYPE ct ON p.customer_type_id = ct.customer_type_id
                                        WHERE ct.type = 'VIP'";

                    using (SqlCommand cmd = new SqlCommand(queryVIP, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblVIP.Text = result != null ? result.ToString() : "0";
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                lblTotalClients.Text = "0";
                lblTotalMarketers.Text = "0";
                lblNewCustomers.Text = "0";
                lblVIP.Text = "0";
            }
        }

        private void LoadRecentActivities()
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    string query = @"
                        SELECT TOP 10 
                            p.personal_id,
                            p.firstName + ' ' + p.lastName AS EmployeeName,
                            ISNULL(cs.status, 'Active') AS Status
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        LEFT JOIN CUSTOMER_STATUS cs ON p.customer_status_id = cs.customer_status_id
                        WHERE r.type = 'Customer'
                        ORDER BY p.personal_id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            DataTable activityTable = new DataTable();
                            activityTable.Columns.Add("ActivityText");
                            activityTable.Columns.Add("ActivityTime");

                            foreach (DataRow row in dt.Rows)
                            {
                                DataRow newRow = activityTable.NewRow();

                                string employeeName = row["EmployeeName"].ToString();
                                string department = row["Department"].ToString();
                                string status = row["Status"].ToString();

                                newRow["ActivityText"] = string.Format(
                                    "Customer <strong>{0}</strong> registered in <strong>{1}</strong> department - Status: {2}",
                                    employeeName,
                                    department,
                                    status
                                );
                                newRow["ActivityTime"] = "Recently added";
                                activityTable.Rows.Add(newRow);
                            }

                            rptRecentActivity.DataSource = activityTable;
                            rptRecentActivity.DataBind();
                        }
                        else
                        {
                            ShowEmptyState();
                        }
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ShowEmptyState();
            }
        }

        private void ShowEmptyState()
        {
            DataTable emptyTable = new DataTable();
            emptyTable.Columns.Add("ActivityText");
            emptyTable.Columns.Add("ActivityTime");

            DataRow row = emptyTable.NewRow();
            row["ActivityText"] = "No customers registered yet. Start by adding your first customer!";
            row["ActivityTime"] = "Get started";
            emptyTable.Rows.Add(row);

            rptRecentActivity.DataSource = emptyTable;
            rptRecentActivity.DataBind();
        }
    }
}