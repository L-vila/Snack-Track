<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="Wishlist.aspx.cs" Inherits="SnacktrekApplication.Wishlist" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">
        <div class="row px-xl-5">

            <table class="table table-light table-borderless table-hover text-center mb-0" style="width: 100vw;">

                <thead class="thead-dark">
                    <tr>
                        <th>Products</th>
                        <th>Price</th>
                        <th>Add to cart</th>
                        <th>Remove</th>

                    </tr>
                </thead>

                <tbody class="align-middle" id="WishlistView" runat="server">
                  

                </tbody>

            </table>

        </div>
    </div>

    <div  id="EmptyView" runat="server">


    </div>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="CarouselContent" runat="server"></asp:Content>
