<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SnacktrekApplication.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <meta content="width=device-width, initial-scale=1.0" name="viewport"/>
        <meta content="Free HTML Templates" name="keywords"/>
        <meta content="Free HTML Templates" name="description"/>

        <!-- Favicon -->
        <link href="img/favicon.ico" rel="icon"/>

        <!-- Google Web Fonts -->
        <link rel="preconnect" href="https://fonts.gstatic.com"/>
        <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" rel="stylesheet"/>

        <!-- Font Awesome -->
        <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.10.0/css/all.min.css" rel="stylesheet"/>

        <!-- Libraries Stylesheet -->
        <link href="lib/animate/animate.min.css" rel="stylesheet"/>
        <link href="lib/owlcarousel/assets/owl.carousel.min.css" rel="stylesheet"/>

        <!-- Customized Bootstrap Stylesheet -->
        <link href="css/style.css" rel="stylesheet"/>

         <style>
  
        body {
            font-family: Arial, sans-serif;
            background-color: #f9f9f9;
            color: #333;
            margin: 0;
            padding: 20px;
        }

        .container {
            background-color: white;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
            padding: 30px;
            max-width: 800px;
            margin: auto;
            display: flex;
            flex-wrap: wrap;
        }

        h2 {
            text-align: center;
            color: #36454F;
            width: 100%;
        }

        .form-column {
            flex: 1;
            min-width: 300px; 
            padding: 10px;
        }

        label {
            margin-top: 10px;
            display: block;
            color: #555;
        }

        input[type="text"],
        input[type="email"],
        input[type="password"],
        select {
            width: 100%;
            padding: 10px;
            margin-top: 5px;
            margin-bottom: 15px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
        }

        input[type="radio"] {
            margin-right: 5px;
        }

        


       .button {
            background-color: #36454F;
            color: white;
            border: none;
            padding: 10px 15px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 16px;
            border-radius: 4px;
            cursor: pointer;
            width: 100%;
        }
        .button:hover {
            background-color: yellow;
        }

        .link-container {
            text-align: center;
            margin-top: 20px;
        }

        .link-container a {
            color: navy;
            text-decoration: none;
        }

        .link-container a:hover {
            text-decoration: underline;
        }

        .error {
            color: red;
            text-align: center;
        }

        .required {
    color: red; 
    margin-left: 5px; 
}

        #PasswordValidity {
    color: red;
    width: 100%; 
    display: inline-block;
    min-height: 20px; 
}
  #PasswordConfirmation {
    color: red;
    width: 100%; 
    display: inline-block;
    min-height: 20px;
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
                                                <a id="WishLink" runat="server" href="Wishlist.aspx" class="dropdown-item">Wish List</a>
                                                <a id="AddProductLink" runat="server" href="AddProduct.aspx" class="dropdown-item">Add Product</a>
                                                <a id="TrackLink" runat="server" href="order.aspx" class="dropdown-item">Track Orders</a>
                                                <a id="InvoiceLink" runat="server" href="InvoiceList.aspx" class="dropdown-item">View Invoices</a>
                                                <a id="LoginLink" runat="server" href="Login.aspx" class="dropdown-item">Sign In</a>
                                                <a id="RegisterLink" runat="server" href="Register.aspx" class="dropdown-item">Sign Up</a>
                                                <a id="ContactLink" runat="server" href="contact.aspx" class="dropdown-item">Contact Us</a>
                                                <a id="AboutLink" runat="server" href="About.aspx" class="dropdown-item">About Us</a>
                                                <a id="LogoutLink" runat="server" href="Logout.aspx" class="dropdown-item">Log Out</a>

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
            <h2><i>Create an account</i></h2>

            <asp:Label ID="lblName" runat="server" Text="Name:" AssociatedControlID="txtName"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtName" runat="server" required="required" class="form-control"></asp:TextBox>

            <asp:Label ID="lblSurname" runat="server" Text="Surname:" AssociatedControlID="txtSurname" required="required"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtSurname" runat="server" required="required" class="form-control"></asp:TextBox>


            <asp:Label ID="lbldob" runat="server" Text="Date of birth:" AssociatedControlID="txtDOB"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtDOB" runat="server" required="required" placeholder="YYYY-MM-DD" ClientIDMode="Static" class="form-control"></asp:TextBox>

            <label id="ddlGender">Gender:</label>
            <span class="required">*</span>
            <asp:DropDownList ID="DropDownList1" runat="server" required="required">
                <asp:ListItem Text="Male" Value="gender1"></asp:ListItem>
                <asp:ListItem Text="Female" Value="gender2"></asp:ListItem>
                <asp:ListItem Text="Prefer not to say" Value="gender3"></asp:ListItem>
            </asp:DropDownList>


            <asp:Label ID="lblEmail" runat="server" Text="Email:" AssociatedControlID="txtEmail"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" required="required" class="form-control"></asp:TextBox>

            <label id="lblProvince">Select your province:</label>
            <span class="required">*</span>
            <asp:DropDownList ID="ddlProvince" runat="server" required="required">
                <asp:ListItem Text="Gauteng" Value="Province1"></asp:ListItem>
                <asp:ListItem Text="Limpopo" Value="Province2"></asp:ListItem>
                <asp:ListItem Text="Mpumalanga" Value="Province3"></asp:ListItem>
                <asp:ListItem Text="Western Cape" Value="Province4"></asp:ListItem>
                <asp:ListItem Text="Northern Cape" Value="Province5"></asp:ListItem>
                <asp:ListItem Text="Kwa-Zulu-Natal" Value="Province6"></asp:ListItem>
                <asp:ListItem Text="North West" Value="Province7"></asp:ListItem>
                <asp:ListItem Text="Mpumalanga" Value="Province8"></asp:ListItem>
                <asp:ListItem Text="Eastern Cape" Value="Province9"></asp:ListItem>

            </asp:DropDownList>


            <asp:Label ID="lblCity" runat="server" Text="City:" AssociatedControlID="txtCity" required="required"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtCity" runat="server" required="required" class="form-control"></asp:TextBox>

            <asp:Label ID="lblAddress1" runat="server" Text="Address Line 1:" AssociatedControlID="txtAddress1"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtAddress1" runat="server" required="required" class="form-control"></asp:TextBox>

            <asp:Label ID="lblAddress2" runat="server" Text="Address Line 2:" AssociatedControlID="txtAddress2"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtAddress2" runat="server" required="required" class="form-control"></asp:TextBox>


            <asp:Label ID="lblPostalcode" runat="server" Text="Postal Code:" AssociatedControlID="txtpostalcode"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtpostalcode" runat="server" required="required" class="form-control"></asp:TextBox>

            <asp:Label ID="lblRole" runat="server">Please select your role:</asp:Label>
            <span class="required">*</span>
            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" required="required">
                <asp:ListItem Text="Manager" Value="Manager"></asp:ListItem>
                <asp:ListItem Text="Customer" Value="Customer"></asp:ListItem>
            </asp:DropDownList>

            <asp:Label ID="lblPhoneNumber" runat="server" Text="Phone Number:" required="required"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtPhoneNumber" runat="server" required="required" class="form-control"></asp:TextBox>

            <asp:Label ID="lblPassword" runat="server" Text="Password:" AssociatedControlID="txtPassword"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" required="required" onkeyup="checkPasswordStrength()" class="form-control"></asp:TextBox>
            <div id="PasswordValidity"></div>

            <asp:Label ID="lblConfirmPass" runat="server" Text="Confirm password:"></asp:Label>
            <span class="required">*</span>
            <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" required="required" onkeyup="checkPasswords()" class="form-control"></asp:TextBox>
            <div id="PasswordConfirmation"></div>

            <asp:Label ID="lblTerms" runat="server">
                <input type="checkbox" id="acceptTerms" runat="server" required="required" />
                <label for="acceptTerms">I accept the terms and conditions</label>
            </asp:Label>

            <asp:Button ID="btnRegister" runat="server" OnClick="btnRegister_Click" CssClass="button" Text="Register"></asp:Button>

            <div class="link-container">
                <p><b>Already have an Account?</b></p>
                <a href="login.aspx">Sign In</a>
            </div>
        </div>
           


    <script type="text/javascript">
        function checkPasswordStrength() {
            var strengthText = "";
            var password = document.getElementById('<%= txtPassword.ClientID %>').value;

            var hasUppercase = /[A-Z]/.test(password);
            var hasDigit = /\d/.test(password);



            if (password.length < 8) {
                strengthText = "Password should be atleast 8 characters";

            }
            else if (!hasUppercase) {
                strengthText = "Password must contain at least one uppercase letter.";

            }
            else if (!hasDigit) {
                strengthText = "Password must contain at least one digit.";
            }



            document.getElementById("PasswordValidity").innerText = strengthText;
        }
    </script>

<script type="text/javascript">
    function checkPasswords() {
        var password = document.getElementById('<%= txtPassword.ClientID %>').value;
        var confirmPassword = document.getElementById('<%= txtConfirmPass.ClientID %>').value;

        if (password !== confirmPassword) {
            document.getElementById("PasswordConfirmation").innerText = "Passwords Do Not Match"
        }
        else {
            document.getElementById("PasswordConfirmation").innerText = ""

        }

    }
</script>


                <!-- Include jQuery and jQuery UI -->
<link href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" rel="stylesheet" />
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>


  <script type="text/javascript">
      $(document).ready(function () {
          // Initialize the jQuery UI Datepicker
          $("#txtDOB").datepicker({
              dateFormat: "yy-mm-dd",  // Format the date as YYYY-MM-DD
              changeMonth: true,       // Allow changing the month
              changeYear: true,        // Allow changing the year
              yearRange: "1900:+0",    // Year range from 1900 to the current year
              maxDate: 0               // Disable future dates
          });
      });
</script>
    </form>
</body>
</html>