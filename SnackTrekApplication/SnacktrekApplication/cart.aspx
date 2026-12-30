<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="cart.aspx.cs" Inherits="SnacktrekApplication.cart" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <meta content="width=device-width, initial-scale=1.0" name="viewport">
    <meta content="Free HTML Templates" name="keywords">
    <meta content="Free HTML Templates" name="description">

    <!-- Favicon -->
    <link href="img/favicon.ico" rel="icon">

    <!-- Google Web Fonts -->
    <link rel="preconnect" href="https://fonts.gstatic.com">
    <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" rel="stylesheet">

    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.10.0/css/all.min.css" rel="stylesheet">

    <!-- Libraries Stylesheet -->
    <link href="lib/animate/animate.min.css" rel="stylesheet">
    <link href="lib/owlcarousel/assets/owl.carousel.min.css" rel="stylesheet">

    <!-- Customized Bootstrap Stylesheet -->
    <link href="css/style.css" rel="stylesheet">
    ...
<script type="text/javascript">
    function updateQuantity(productId, changeAmount) {
        // Construct the URL with query parameters
        var url = `cart.aspx?change=${changeAmount}&productID=${productId}`;
        // Redirect to the URL to trigger server-side update
        window.location.href = url;
    }
</script>



</asp:Content>


<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Breadcrumb Start -->
    <div class="container-fluid">
        <div class="row px-xl-5">
            <div class="col-12">
                <nav class="breadcrumb bg-light mb-30">
                    <a class="breadcrumb-item text-dark" href="Home.aspx">Shop</a>
                    <span class="breadcrumb-item active">Shopping Cart</span>
                </nav>
            </div>
        </div>
    </div>
    <!-- Breadcrumb End -->

      <div  id="EmptyView" runat="server">


    </div>

    <!-- Cart Start -->
    <div class="container-fluid">
        <div class="row px-xl-5">
            <div class="col-lg-8 table-responsive mb-5">
                <table class="table table-light table-borderless table-hover text-center mb-0">
                    <thead class="thead-dark">
                        <tr>
                            <th>Products</th>
                            <th>Price</th>
                            <th>Quantity</th>
                            <th>Total</th>
                            <th>Remove</th>
                        </tr>
                    </thead>
                    <tbody class="align-middle" id="CartView" runat="server">
                    </tbody>
                </table>
            </div>



            <div class="col-lg-4">
                <h5 class="section-title position-relative text-uppercase mb-3"><span class="bg-secondary pr-3">Cart Summary</span></h5>
                <div class="bg-light p-30 mb-5" id="Summary" runat="server">
                </div>

                <div class="pt-2">

                    <asp:Button class="btn btn-block btn-primary font-weight-bold my-3 py-3" ID="CheckOutButton" runat="server" Text="Proceed To Checkout" OnClick="CheckOutButton_Click" />

                </div>
            </div>

             

        </div>



    </div>
    <!-- Cart End -->


</asp:Content>
