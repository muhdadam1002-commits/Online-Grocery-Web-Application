<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebFormShop.aspx.cs" Inherits="WebApplicationOnlineGroceries.WebFormShop" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Online Groceries Shop</h3>

    <asp:Label ID="Label1" runat="server" Text="Select Category: "></asp:Label>
    <asp:DropDownList ID="ddlCategory" runat="server"
        AutoPostBack="True"
        DataSourceID="SqlDataSourceCategories"
        DataTextField="CatTitle"
        DataValueField="CatId"></asp:DropDownList>
    <br /><br />

    <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" OnRowCommand="gvItems_RowCommand" DataSourceID="SqlDataSourceItems" DataKeyNames="ItemId">
    
        <Columns>
        <asp:BoundField DataField="ItemTitle" HeaderText="Item" />

        <asp:BoundField DataField="ItemPrice"
            HeaderText="Price (RM)"
            DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Center" />

        <asp:TemplateField HeaderText="Quantity" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:TextBox ID="txtQty"
                    runat="server"
                    Text="1"
                    Width="50"
                    TextMode="Number"
                    style="text-align:center;" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Image" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Image runat="server"
                    ImageUrl='<%# ResolveUrl("~/Images/") + Eval("ItemImage") %>'
                    Width="80px"
                    Height="80px" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:Button runat="server"
                    Text="Add"
                    CssClass="btn-add"
                    CommandName="AddItem"
                    CommandArgument='<%# Eval("ItemId") %>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    </asp:GridView>

    <asp:SqlDataSource ID="SqlDataSourceItems" runat="server" ConnectionString="<%$ ConnectionStrings:connShop %>" SelectCommand="SELECT ItemId, ItemTitle, ItemPrice, ItemImage FROM Items WHERE CatId = @CatId ">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlCategory" Name="CatId" PropertyName="SelectedValue" />
        </SelectParameters>
    </asp:SqlDataSource>
    
    <asp:SqlDataSource ID="SqlDataSourceCategories" runat="server" ConnectionString="<%$ ConnectionStrings:connShop %>" ProviderName="<%$ ConnectionStrings:connShop.ProviderName %>" SelectCommand="SELECT * FROM [Categories]"></asp:SqlDataSource>

<hr />

    <h4>Shopping Cart</h4>

    <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="False">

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
    <asp:Label ID="lblTotal" runat="server" Text="" Font-Bold="true"></asp:Label>

    <br /><br />
    <asp:Button ID="btnConfirm" runat="server" Text="Confirm Sales" OnClick="btnConfirm_Click" />

    <asp:Button ID="btnCancel" runat="server" Text="Cancel Sales" OnClick="btnCancel_Click" />

</asp:Content>
