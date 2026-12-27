using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationOnlineGroceries
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] != null)
            {
                
                lnkLogin.Visible = false;
                lnkRegister.Visible = false;
                lnkLogout.Visible = true;

                lblWelcome.Visible = true;
                lblWelcome.Text = "Welcome, " + Session["username"].ToString();

                
                if (Session["role"] != null && Session["role"].ToString() == "admin")
                {
                    lnkShop.Visible = false; 
                }
                else
                {
                    lnkShop.Visible = true;  
                }
            }
            else
            {
                
                lnkLogin.Visible = true;
                lnkRegister.Visible = true;
                lnkLogout.Visible = false;
                lblWelcome.Visible = false;

                lnkShop.Visible = true; 
            }
        }
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}