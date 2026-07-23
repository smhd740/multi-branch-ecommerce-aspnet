using System;
using System.Web;
using System.Web.UI;
using WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class ProductsHome : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Username"] == null)
            {

                Response.Redirect(ResolveUrl("~/login.aspx"));
                return;
            }

            if (!IsPostBack)
            {

                DisplayUserInfo();
                ControlMenuByRole();
            }
        }


        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            try
            {

                string username = Session["Username"]?.ToString() ?? "Unknown";


                Session.Clear();
                Session.Abandon();


                ClearCookies();


                System.Web.Security.FormsAuthentication.SignOut();


                System.Diagnostics.Debug.WriteLine($"User '{username}' has logged out at {DateTime.Now}");


                Response.Redirect("login.aspx?message=loggedout");
            }
            catch (Exception ex)
            {

                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
                Response.Redirect("~/login.aspx");
            }
        }


        private void ClearCookies()
        {
            try
            {
                if (Request.Cookies != null && Response.Cookies != null)
                {
                    string[] cookiesToClear = {
                        "ASP.NET_SessionId",
                        ".ASPXAUTH",
                        "AuthToken"
                    };

                    foreach (string cookieName in cookiesToClear)
                    {
                        if (Request.Cookies[cookieName] != null)
                        {
                            HttpCookie cookie = new HttpCookie(cookieName)
                            {
                                Expires = DateTime.Now.AddDays(-1),
                                Value = null
                            };
                            Response.Cookies.Add(cookie);
                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void DisplayUserInfo()
        {
            try
            {

                if (Session["FullName"] != null)
                {
                    lblUserName.Text = Session["FullName"].ToString();
                }
                else if (Session["Username"] != null)
                {
                    lblUserName.Text = Session["Username"].ToString();
                }


                if (Session["RoleName"] != null)
                {
                    lblUserRole.Text = Session["RoleName"].ToString();
                }
            }
            catch
            {

                lblUserName.Text = "User";
                lblUserRole.Text = "Guest";
            }
        }

        private void ControlMenuByRole()
        {
            try
            {
                string roleName = Session["RoleName"]?.ToString() ?? "";


                if (roleName.Contains("Admin"))
                {
                    liProductManagement.Visible = true;
                    liWarehouseManagement.Visible = true;
                    liStoreManagement.Visible = true;
                    lnkAddProduct.Visible = true;
                    lnkSearchProducts.Visible = true;
                    lnkViewProducts.Visible = true;
                    return;
                }
                if (roleName.Contains("Store Manager"))
                {
                    liProductManagement.Visible = true;
                    liStoreManagement.Visible = true;
                    liWarehouseManagement.Visible = false;
                    lnkAddProduct.Visible = true;
                    lnkSearchProducts.Visible = true;
                    lnkViewProducts.Visible = true;
                    return;
                }


                if (roleName.Contains("Store Employee"))
                {
                    liProductManagement.Visible = true;
                    liStoreManagement.Visible = false;
                    liWarehouseManagement.Visible = false;
                    lnkAddProduct.Visible = false;
                    lnkSearchProducts.Visible = true;
                    lnkViewProducts.Visible = true;
                    return;
                }


                if (roleName.Contains("Warehouse"))
                {
                    liProductManagement.Visible = true;
                    liWarehouseManagement.Visible = true;
                    liStoreManagement.Visible = false;
                    lnkAddProduct.Visible = false;
                    lnkSearchProducts.Visible = true;
                    lnkViewProducts.Visible = true;
                    return;
                }


                liProductManagement.Visible = true;
                liWarehouseManagement.Visible = false;
                liStoreManagement.Visible = false;
                lnkAddProduct.Visible = false;
                lnkSearchProducts.Visible = true;
                lnkViewProducts.Visible = true;
            }
            catch
            {

                liProductManagement.Visible = true;
                liWarehouseManagement.Visible = false;
                liStoreManagement.Visible = false;
                lnkAddProduct.Visible = false;
                lnkSearchProducts.Visible = true;
                lnkViewProducts.Visible = true;
            }
        }
    }
}