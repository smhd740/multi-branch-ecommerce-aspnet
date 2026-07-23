using System;
using System.Web.UI;

namespace WP2_PROJECT.HR_BY_Omar_Oudeh
{
    public partial class HR : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserInfo();
                CheckHRAccess();
                SetNavigationPermissions();
            }
        }

        private void LoadUserInfo()
        {
            lblUserName.Text = Session["FullName"]?.ToString() ?? Session["Username"].ToString();
            lblUserRole.Text = Session["RoleName"]?.ToString() ?? "User";
        }

        private void CheckHRAccess()
        {
            if (!HasHRAccess())
            {
                Response.Redirect("~/Unauthorized.aspx");
            }
        }

        private void SetNavigationPermissions()
        {
            bool isManager = IsHRManager();
            lnkEmployeeStatus.Visible = isManager;
            navDeptManagement.Visible = isManager;
        }

        // ===== Permissions =====

        public static bool IsHRManager()
        {
            return GetRoleId() == 1 && GetDepartmentId() == 1;
        }

        public static bool IsHREmployee()
        {
            return GetRoleId() == 2 && GetDepartmentId() == 1;
        }

        public static bool HasHRAccess()
        {
            return IsHRManager() || IsHREmployee();
        }

        public static bool IsManager()
        {
            return GetRoleId() == 1;
        }

        private static int GetRoleId()
        {
            return System.Web.HttpContext.Current.Session["RoleId"] == null
                ? 0
                : Convert.ToInt32(System.Web.HttpContext.Current.Session["RoleId"]);
        }

        private static int GetDepartmentId()
        {
            return System.Web.HttpContext.Current.Session["DepartmentId"] == null
                ? 0
                : Convert.ToInt32(System.Web.HttpContext.Current.Session["DepartmentId"]);
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/login.aspx");
        }
    }
}
