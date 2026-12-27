using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationOnlineGroceries
{
    public partial class Login : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["connShop"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"SELECT Username, Role 
                               FROM UserAccounts
                               WHERE UserName = @username
                               AND PasswordHash = @password
                               AND Enabled = 1";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    
                    Session["username"] = dr["UserName"].ToString();
                    Session["role"] = dr["Role"].ToString();

                    
                    if (Session["role"].ToString() == "admin")
                        Response.Redirect("AdminSalesReport.aspx");
                    else
                        Response.Redirect("WebFormShop.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid username or password.";
                }
            }
        }
    }
}