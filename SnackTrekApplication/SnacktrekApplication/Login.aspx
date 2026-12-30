<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SnacktrekApplication.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <meta content="width=device-width, initial-scale=1.0" name="viewport" />
    <meta content="Free HTML Templates" name="keywords" />
    <meta content="Free HTML Templates" name="description" />

    <!-- Favicon -->
    <link href="img/favicon.ico" rel="icon" />

    <!-- Google Web Fonts -->
    <link rel="preconnect" href="https://fonts.gstatic.com" />
    <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" rel="stylesheet" />

    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.10.0/css/all.min.css" rel="stylesheet" />

    <!-- Libraries Stylesheet -->
    <link href="lib/animate/animate.min.css" rel="stylesheet" />
    <link href="lib/owlcarousel/assets/owl.carousel.min.css" rel="stylesheet" />

    <!-- Customized Bootstrap Stylesheet -->
    <link href="css/style.css" rel="stylesheet" />

    <style>
        .LOG {
            display: flex;
            justify-content: center;
            align-items: center;
            margin: auto;
            text-align: center;
            margin-left: -35%;
            margin-top: 10%;
        }

        .LOG-GROUP2 {
            margin-left: -1.5%;
        }


        .box {
            background-color: white;
            border: 1px solid #ccc;
            border-radius: 4px;
            padding: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            width: 500px;
            text-align: center;
            position: relative;
            left: 45%;
        }


        .form-input {
            width: 100%; /* Makes the text box take full width of its container */
            max-width: 300px; /* Adjust max-width as needed */
            padding: 10px; /* Optional: add some padding */
            border-radius: 4px; /* Optional: rounded corners */
            border: 1px solid #ccc; /* Border style */
        }

        .LOG-GROUP {
            margin: 10px 0;
        }

        .forgot-pass {
            font-size: 15px;
            margin: 10px 0;
            font-style: italic;
        }

        .or-group {
            align-content: center;
        }

        .button {
            background: #36454F;
            color: white;
            padding: 10px 15px;
            border: none;
            border-radius: 25px;
            width: 200px;
            cursor: pointer;
        }

            .button:hover {
                background-color: #36454F;
            }

        a {
            color: #234569;
        }

        .sub {
            font-size: 15px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">


        <!-- Navbar Start -->
        <div class="container-fluid bg-dark mb-30">
            <div class="row px-xl-5">
                <div class="col-lg-3 d-none d-lg-block">
                    <a class="btn d-flex align-items-center justify-content-between bg-primary w-100" data-toggle="collapse" href="#navbar-vertical" style="height: 65px; padding: 0 30px;">
                        <h6 class="text-dark m-0"><i class="fa fa-bars mr-2"></i>Categories</h6>
                        <i class="fa fa-angle-down text-dark"></i>
                    </a>
                    <nav class="collapse position-absolute navbar navbar-vertical navbar-light align-items-start p-0 bg-light" id="navbar-vertical" style="width: calc(100% - 30px); z-index: 999;">
                        <div class="navbar-nav w-100">
                            <div class="nav-item dropdown dropright">
                                <a href="#" class="nav-link dropdown-toggle" data-toggle="dropdown">Special Diet <i class="fa fa-angle-right float-right mt-1"></i></a>
                                <div class="dropdown-menu position-absolute rounded-0 border-0 m-0">
                                    <a href="" class="dropdown-item">Gluten-Free</a>
                                    <a href="" class="dropdown-item">Vegan</a>

                                </div>
                            </div>

                            <a href="" class="nav-item nav-link">Beverages</a>
                            <a href="" class="nav-item nav-link">Candy</a>
                            <a href="" class="nav-item nav-link">Chocolate</a>
                            <a href="" class="nav-item nav-link">Nuts & Seeds</a>
                            <a href="" class="nav-item nav-link">Chips</a>
                            <a href="" class="nav-item nav-link">Cereals and Noodles</a>

                        </div>
                    </nav>
                </div>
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

                                <div class="nav-item dropdown">
                                    <a href="#" class="nav-link dropdown-toggle" data-toggle="dropdown">Pages <i class="fa fa-angle-down mt-1"></i></a>
                                    <div class="dropdown-menu bg-primary rounded-0 border-0 m-0">

                                        <a id="CartLink" runat="server" href="cart.aspx" class="dropdown-item">Shopping Cart</a>
                                        <a id="AddProductLink" runat="server" href="AddProduct.aspx" class="dropdown-item">Add Product</a>
                                        <a id="UpdateProductLink" runat="server" href="UpdateProduct.aspx" class="dropdown-item">Update Product</a>
                                        <a id="CheckoutLink" runat="server" href="Order.aspx" class="dropdown-item">Checkout</a>
                                        <a id="TrackLink" runat="server" href="OrderTracking.aspx" class="dropdown-item">Track Orders</a>

                                    </div>
                                </div>
                                <a href="contact.aspx" class="nav-item nav-link">Contact Us</a>
                            </div>
                            <div class="navbar-nav ml-auto py-0 d-none d-lg-block">
                                <a href="Wishlist.aspx" class="btn px-0">
                                    <i class="fas fa-heart text-primary"></i>
                                    <span class="badge text-secondary border border-secondary rounded-circle" style="padding-bottom: 2px;">

                                        <%= Session["NumberOfWishes"] != null ? Session["NumberOfWishes"].ToString() : "0" %>

                                    </span>
                                </a>
                                <a href="cart.aspx" class="btn px-0 ml-3">
                                    <i class="fas fa-shopping-cart text-primary"></i>

                                    <span class="badge text-secondary border border-secondary rounded-circle" style="padding-bottom: 2px;">

                                        <%= Session["NumberOfItems"] != null ? Session["NumberOfItems"].ToString() : "0" %>

                                    </span>
                                </a>

                            </div>

                            <br />

                            <div class="col-lg-4 col-6 text-left">
                               
                                    <div class="input-group">
                                        <input type="text" class="form-control" placeholder="Search for products">
                                        <div class="input-group-append">
                                            <span class="input-group-text bg-transparent text-primary">
                                                <i class="fa fa-search"></i>
                                            </span>
                                        </div>
                                    </div>
                               
                            </div>

                        </div>
                    </nav>
                </div>
            </div>

        </div>

        <!-- Navbar End -->

        <div class="container">
            <div class="LOG">

                <div>

                    <hr class="styled-hr" />
                    <div class="box">

                        <h2 class="login-heading" style="margin-left: 2%"><b>Login</b></h2>
                        <p class="sub">Enter your email address and password to log in to your account.</p>


                        <div class="LOG-GROUP">
                            <asp:TextBox ID="EmailTextBox" runat="server" required="required" PlaceHolder="Email" class="form-input" />

                        </div>

                        <div class="LOG-GROUP">

                            <asp:TextBox ID="PasswordText" runat="server" required="required" TextMode="Password" placeholder="password" class="form-input" />

                            <div class="forgot-pass">

                                   <a href="fpassword.aspx"  text-decoration: none;" > <b>Forgot password?</b></a>
                            </div>
                        </div>



                        <div class="btn-group">



                            <asp:LinkButton ID="btnlogin" runat="server" OnClick="btnlogin_Click" CssClass="button">LOGIN</asp:LinkButton>

                        </div>

                        <div class="or-group">
                            <hr />
                            <span>Don't have an account? </span><a class="forgot-pass" href="Register.aspx"><b>Register here</b></a>
                            <hr />

                        </div>

                    </div>

                </div>


            </div>
        </div>
    </form>
</body>
</html>
