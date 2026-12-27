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
    public partial class Register : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["connShop"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"INSERT INTO UserAccounts
                               (UserName, PasswordHash, Role, Enabled)
                               VALUES (@username, @password, 'customer', 1)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                lblMessage.Text = "Registration successful. Please login.";
            }
        }
    }
}