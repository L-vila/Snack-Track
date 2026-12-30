<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="SnacktrekApplication.AddProduct" %>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">
    
          <div class="container">
            <h2>Add New Product</h2>
            <asp:Panel ID="pnlAddProduct" runat="server">
                <div class="form-group">
                    <asp:Label ID="lblName" runat="server" Text="Product Name:"></asp:Label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" required = "required"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label>
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" CssClass="form-control" required = "required"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblIngredients" runat="server" Text="Ingredients:"></asp:Label>
                    <asp:TextBox ID="txtIngredients" runat="server" TextMode="MultiLine" CssClass="form-control" required = "required"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblPrice" runat="server" Text="Price:"></asp:Label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" required = "required"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblStockQuantity" runat="server" Text="Stock Quantity:"></asp:Label>
                    <asp:TextBox ID="txtStockQuantity" runat="server" CssClass="form-control" required = "required"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblImageUrl" runat="server" Text="Image URL:"></asp:Label>
                    <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" required = "required"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblCategory" runat="server" Text="Category:"></asp:Label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                     <asp:ListItem Text="Beverages" Value="1"></asp:ListItem>
						 <asp:ListItem Text="Candy" Value="2"></asp:ListItem>
						 <asp:ListItem Text="Chocolate" Value="3"></asp:ListItem>
						 <asp:ListItem Text="Chips" Value="4"></asp:ListItem>
						 <asp:ListItem Text="Nuts and Seeds" Value="5"></asp:ListItem>
						 <asp:ListItem Text="Cereals" Value="6"></asp:ListItem>
						 <asp:ListItem Text="Gluten-Free" Value="7"></asp:ListItem>
						 <asp:ListItem Text="Vegan" Value="8"></asp:ListItem>
				  </asp:DropDownList>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblStatus" runat="server" Text="Status:"></asp:Label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                     <asp:ListItem Text="Recent" Value="1"></asp:ListItem>
						 <asp:ListItem Text="Sale" Value="2"></asp:ListItem>
						 <asp:ListItem Text="Featured" Value="3"></asp:ListItem>
				  </asp:DropDownList>
                </div>
                <asp:Button ID="BtnAddProduct" runat="server" Text="Add Product" OnClick="BtnAddProduct_Click" CssClass="btn btn-primary" />

              
            </asp:Panel>
        </div>
</asp:Content>