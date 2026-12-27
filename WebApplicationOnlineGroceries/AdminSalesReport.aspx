<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminSalesReport.aspx.cs" Inherits="WebApplicationOnlineGroceries.AdminSalesReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h3>Admin Sales Report</h3>

    <asp:GridView ID="gvSales" runat="server"
        AutoGenerateColumns="False"
        BorderWidth="1">

        <Columns>
            <asp:BoundField DataField="SalesId" HeaderText="Sales ID" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="ItemTitle" HeaderText="Item" />

            <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="ItemPrice"
                HeaderText="Price (RM)"
                DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="SubTotal"
                HeaderText="Sub Total (RM)"
                DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="SalesDate"
                HeaderText="Date"
                DataFormatString="{0:dd/MM/yyyy}" ItemStyle-HorizontalAlign="Center" />
        </Columns>

    </asp:GridView>

    <br />
    <b>Total Sales Amount (RM): </b>
    <asp:Label ID="lblTotalSales" runat="server" Text="" Font-Bold="true" />

</asp:Content>
