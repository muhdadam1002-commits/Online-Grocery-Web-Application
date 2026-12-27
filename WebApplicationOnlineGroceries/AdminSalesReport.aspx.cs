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
    public partial class AdminSalesReport : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["connShop"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null ||
                Session["role"] == null ||
                Session["role"].ToString() != "admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadSalesReport();
                LoadSalesSummary();
            }
        }

        void LoadSalesReport()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT s.SalesId, i.ItemTitle, s.Quantity,
                           i.ItemPrice,
                           (s.Quantity * i.ItemPrice) AS SubTotal,
                           s.SalesDate
                    FROM Sales s
                    JOIN Items i ON s.ItemId = i.ItemId
                    WHERE s.Confirmed = 1
                    ORDER BY s.SalesDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSales.DataSource = dt;
                gvSales.DataBind();
            }
        }

        void LoadSalesSummary()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT SUM(s.Quantity * i.ItemPrice)
                    FROM Sales s
                    JOIN Items i ON s.ItemId = i.ItemId
                    WHERE s.Confirmed = 1";

                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();

                object result = cmd.ExecuteScalar();
                decimal total = result == DBNull.Value ? 0 : Convert.ToDecimal(result);

                lblTotalSales.Text = total.ToString("0.00");
            }
        }
    }
}