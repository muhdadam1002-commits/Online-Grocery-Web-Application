using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationOnlineGroceries
{
    public partial class Receipt : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["connShop"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (Session["salesid"] == null)
            {
                Response.Redirect("WebFormShop.aspx");
            }

            if (!IsPostBack)
            {
                lblUser.Text = Session["username"].ToString();
                lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                LoadReceipt();
            }
        }

        void LoadReceipt()
        {
            // Load receipt items
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesGetItems", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvReceipt.DataSource = dt;
                gvReceipt.DataBind();
            }

            // Load total amount
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesGetTotalAmount", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                con.Open();
                object result = cmd.ExecuteScalar();
                decimal total = result == DBNull.Value ? 0 : Convert.ToDecimal(result);

                lblTotal.Text = total.ToString("0.00");
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesConfirm", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Clear sales session
            Session["salesid"] = null;

            Response.Redirect("WebFormShop.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesRemoveNotConfirmed", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            Session["salesid"] = null;
            Response.Redirect("WebFormShop.aspx");
        }
    }
}