<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="order.aspx.cs" Inherits="SnacktrekApplication.order" %>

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
        
.order-tracking-container {
   
    padding: 20px;             
    border-radius: 5px;       
    margin: 0 auto;             
    background-color: #f9f9f9; 
    height:500px;
    width:1000px;
}
header {
    background: #333;
    color: #fff;
    padding: 10px 20px;
    text-align: center;
}

h2 {
    color: #001A33;
	text-align: center;

}



.product-item {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
}


button {
    background: #001A33;
    color: white;
    padding: 10px 15px;
    border: none;
    border-radius: 5px;
    cursor: pointer;
}

button:hover {
    background: #218838;
}



body {
    font-family: Arial, sans-serif;
	background: #fff;
    padding: 0; 
    box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
    margin: 0;
    
}


h2 {
    color: #333;
    text-align: center;
}

.order-status {
    position: relative;
}


.animation-container {
    margin-right:40px; 
}

.trolley-animation {
    width: 50px; 
    height: auto; 
}

.status-step {
    display: flex;
    align-items: center;
    margin: 20px 0;
    padding: 10px;
    border-left: 5px solid transparent; /* Default state */
}

.completed {
    border-left-color: #007BFF; /* Highlight color for completed steps */
    background-color: #e7f3ff; /* Light background for completed steps */
}

    </style>
    <h2>Track Your Order</h2>
    <div class="order-tracking-container">
		<!-- Order Number Section -->
        <div class="order-number">
            <h3>Order : #18115253</h3> 
        </div>
        <section class="order-status">
		
            <div class="status-step completed">
			<div class="step-icon"></div>
                <div class="animation-container">
        <img src="animations/received.svg" alt="Trolley" class="trolley-animation" />
                    </div>
                <p><b>Order Received</b>
                Your order has been successfully placed!</p>
     
            </div>
              
            <div class="status-step completed">
			<div class="step-icon"></div>
                 <div class="animation-container">
        <img src="animations/cart.svg" alt="Trolley" class="trolley-animation" />
            </div>
                <p><b>Being Prepared</b>
                Your order is being prepared for delivery.</p>
                
            </div>
            <div class="status-step">
			<div class="step-icon"></div>
                <div class="animation-container">
        <img src="animations/bike.svg" alt="Trolley" class="trolley-animation" />
            </div>
                <p><b>Out for Delivery</b>
                Your order is on the way!</p>
                </div>
            <div class="status-step">
			<div class="step-icon"></div>
                  <div class="animation-container">
        <img src="animations/deliverd.svg" alt="Trolley" class="trolley-animation" />
            </div>
                <p><b>Delivered</b>
                Your order has been delivered!</p>
      </div>
			
        </section>
    </div>

</asp:Content>

