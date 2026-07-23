using System;
using System.Web.UI;

namespace WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // عرض معلومات المستخدم إذا كان مسجل دخول
                if (Session["Username"] != null)
                {
                    lblUserName.Text = Session["Username"].ToString();
                }

                if (Session["RoleName"] != null)
                {
                    lblUserRole.Text = Session["RoleName"].ToString();
                }
            }
        }

        // ✅ إضافة Event Handler لزر Logout
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // مسح جميع بيانات Session
            Session.Clear();
            Session.Abandon();

            // إعادة توجيه لصفحة Login
            Response.Redirect("~/login.aspx");
        }
    }
}