<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Receipt.aspx.cs" Inherits="WebApplicationOnlineGroceries.Receipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Purchase Receipt</h3>

    <p>
        <b>User:</b>
        <asp:Label ID="lblUser" runat="server" />
        <br />
        <b>Date:</b>
        <asp:Label ID="lblDate" runat="server" />
    </p>

    <asp:GridView ID="gvReceipt" runat="server"
        AutoGenerateColumns="False">

        <Columns>
            <asp:BoundField DataField="ItemTitle" HeaderText="Item" />

            <asp:BoundField DataField="ItemPrice"
                HeaderText="Price (RM)"
                DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-HorizontalAlign="Center" />

            <asp:BoundField DataField="SubTotal"
                HeaderText="Sub Total (RM)"
                DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Center" />
        </Columns>
    </asp:GridView>

    <br />
    <b>Total (RM): </b>
    <asp:Label ID="lblTotal" runat="server" Font-Bold="true" />

    <br /><br />
    <asp:Button ID="btnConfirm" runat="server"
        Text="Confirm Purchase" OnClick="btnConfirm_Click" />

    <asp:Button ID="btnCancel" runat="server"
        Text="Cancel" OnClick="btnCancel_Click" />
</asp:Content>
