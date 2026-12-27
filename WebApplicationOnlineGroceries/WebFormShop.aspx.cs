using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationOnlineGroceries
{
    public partial class WebFormShop : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["connShop"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (Session["role"] != null && Session["role"].ToString() == "admin")
            {
                Response.Redirect("AdminSalesReport.aspx");
                return;
            }

            if (!IsPostBack)
            {
                
                if (Session["salesid"] == null)
                {
                    Session["salesid"] = Guid.NewGuid().ToString().Substring(0, 8);
                }

                LoadCart();
            }
        }

        protected void gvItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddItem")
            {
                
                GridViewRow row =
                    (GridViewRow)((Control)e.CommandSource).NamingContainer;

                
                TextBox txtQty =
                    (TextBox)row.FindControl("txtQty");

                int quantity = Convert.ToInt32(txtQty.Text);
                int itemId = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("spSalesAddItem", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);
                    cmd.Parameters.AddWithValue("@itemid", itemId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCart();
            }
        }

        void LoadCart()
        {
            
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesGetItems", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvCart.DataSource = dt;
                gvCart.DataBind();
            }
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("spSalesGetTotalAmount", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@salesid", Session["salesid"]);

                con.Open();
                object result = cmd.ExecuteScalar();

                decimal total = result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                lblTotal.Text = "Total Amount (RM): " + total.ToString("0.00");

            }
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            Response.Redirect("Receipt.aspx");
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