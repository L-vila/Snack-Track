<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="transact.aspx.cs" Inherits="SnacktrekApplication.transact" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="NavigationContent" runat="server">

    <!-- Navbar Start -->
    <div class="container-fluid bg-dark mb-30">
        <div class="row px-xl-5">

            <div class="col-lg-9">
                <nav class="navbar navbar-expand-lg bg-dark navbar-dark py-3 py-lg-0 px-0">
                    <a href="#" class="text-decoration-none d-block d-lg-none">
                        <span class="h1 text-uppercase text-dark bg-light px-2">Snack</span>
                        <span class="h1 text-uppercase text-light bg-primary px-2 ml-n1">Trek</span>
                    </a>
                    <button type="button" class="navbar-toggler" data-toggle="collapse" data-target="#navbarCollapse">
                        <span class="navbar-toggler-icon"></span>
                    </button>
                    <div class="collapse navbar-collapse justify-content-between" id="navbarCollapse">
                        <div class="navbar-nav mr-auto py-0">
                            <a href="Home.aspx" class="nav-item nav-link active">Home</a>
                            <a href="contact.aspx" class="nav-item nav-link">Contact Us</a>
                        </div>

                        <br />

                    </div>
                </nav>
            </div>
        </div>

    </div>


    <!-- Navbar End -->


</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">


    <style>
        .payment-header {
            display: flex;
            justify-content: space-between; /* Space between header and logos */
            align-items: center; /* Center items vertically */
        }

        .payment-logos {
            display: flex;
        }

        .payment-logo {
            margin-left: 20px; /* Space between logos */
        }



        .paypal {
            width: 70px; /* Set a fixed width for the logos */
            height: 35px;
        }

        .visa {
            width: 50px; /* Set a fixed width for the logos */
            height: 15px;
        }

        .mastercard {
            width: 45px; /* Set a fixed width for the logos */
            height: 25px;
        }

        h2 {
            color: #001A33;
            text-align: center;
        }

        header {
            background: #333;
            color: #fff;
            padding: 10px 20px;
            text-align: center;
        }

        .product-item img {
            max-width: 100px;
            margin-right: 10px;
        }

        button {
            background: #36454F;
            color: white;
            padding: 10px 15px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

            button:hover {
                background: #36454F;
            }

        .total-cost {
            font-weight: bold;
        }

        label {
            display: block;
            margin-top: 10px;
        }

        input[type="text"], input[type="number"], input[type="email"], input[type="tel"] {
            width: 250px;
            padding: 10px;
            margin-top: 5px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .product-summary, .payment-info, .billing-info {
            margin-bottom: 20px;
        }

        body {
            font-family: Arial, sans-serif;
            background: #fff;
            padding: 20px 40px; /* Increased right padding */
            border-radius: 5px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
            margin: 0 auto; /* Center the main content */
            max-width: 800px; /* Optional: Set a maximum width */
        }
    </style>


    <div id="transaction-form">

        <h2>Order Checkout</h2>
        <h3><u>Delivery details</u></h3>
        <div id="AddressViews" runat="server">

          

        </div>
      
        <h4><b><u>Order Items</u></b></h4>
        <div class="product-list" id="ItemsView" runat="server">


        </div>

        <section class="product-summary">
            <h5><b><u>Order Summary</u></b></h5>


            <div class="total-cost" id="totalView" runat="server">
                
            </div>
            <hr>
        </section>

        <section class="payment-info">
            <div class="payment-header">
                <h3><u>Payment Information</u></h3>
                <div class="payment-logos">
                    <img src="payment logos/visa.png" alt="Visa" class="payment-logo visa">
                    <img src="payment logos/mastercard.jpeg" alt="MasterCard" class="payment-logo mastercard">
                    <img src="payment logos/paypal.jpeg" alt="PayPal" class="payment-logo paypal">
                </div>
            </div>

            <label for="card-name">Card Holder:</label>
            <input type="text" id="cardname" required runat="server">

            <label for="card-number">Card Number:</label>
            <input type="text" id="cardnumber" required runat="server">
            
            <label for="exp-date">Expiry Date:</label>
            <input type="text" id="expdate" placeholder="MM/YY" required runat="server">

            <label for="cvv">CVV:</label>
            <input type="text" id="cvv" required runat="server">

        </section>

    </div>

    <asp:Button ID="Button_Submit" runat="server" Text="Submit Order" onClick="btnSubmit_Click"/>

</asp:Content>


<asp:Content ID="Content6" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
