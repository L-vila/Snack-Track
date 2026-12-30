<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="DeleteProduct.aspx.cs" Inherits="SnacktrekApplication.DeleteProduct" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">
     <div class="container">
            <h2>Delete Product</h2>
            <asp:Panel ID="pnlAddProduct" runat="server">
                <div class="form-group">
                    <asp:Label ID="lblName" runat="server" Text="Product Name:"></asp:Label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" required = "required"></asp:TextBox>
                </div>
                

                <asp:Button ID="BtnDeleteProduct" runat="server" Text="Delete Product" OnClick="BtnDeleteProduct_Click" CssClass="btn btn-primary" />

              
            </asp:Panel>
        </div>
</asp:Content>

