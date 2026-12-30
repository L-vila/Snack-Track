<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SnacktrekApplication.About" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

        <style>

        body {
    font-family: Arial, sans-serif; /* Base font */
    line-height: 1.6; /* Improve readability */
    color: #333; /* Text color */
    background-color: #f8f9fa; /* Light background */
    margin: 0; /* Remove default margin */
    padding: 0; /* Remove default padding */
}

/* Container Styles */
.container {
    max-width: 1200px; /* Maximum width */
    margin: auto; /* Center the container */
    padding: 20px; /* Padding around the content */
}

/* Header Styles */
h1 {
    font-size: 2.5rem; /* Main title size */
    text-align: center; /* Center align */
    margin-bottom: 20px; /* Space below the title */
}

/* Section Styles */
section {
    margin-bottom: 40px; /* Space between sections */
    padding: 20px; /* Padding for sections */
    background-color: #ffffff; /* White background for sections */
    border-radius: 8px; /* Rounded corners */
    box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1); /* Subtle shadow */
}



.col-md-4 {
    flex: 1; /* Flexible sizing */
    margin: 10px; /* Space between columns */
    max-width: calc(33.333% - 20px); /* Responsive width */
}

img {
    width: 100%; /* Responsive image */
    border-radius: 8px; /* Rounded corners for images */
}

/* List Styles */
ul {
    list-style-type: none; /* Remove bullet points */
    padding: 0; /* Remove padding */
}

li {
    margin: 10px 0; /* Space between list items */
}

/* Link Styles */
a {
    color: #007bff; /* Link color */
    text-decoration: none; /* Remove underline */
}

a:hover {
    text-decoration: underline; /* Underline on hover */
}

/* Media Queries */
@media (max-width: 768px) {
    .col-md-4 {
        max-width: 100%; /* Full width on small screens */
    }
}
    </style>
    <div class="container pt-5">
        <h1 class="about-us-heading">About Us</h1>
        
        <section class="my-4">
            <h2>Our Story</h2>
            <p> At SnackTrek, we are passionate about bringing the best imported snacks from around the world right to your doorstep. Founded in 2022,
                we saw a gap in the market for quality international treats and decided to fill it. 
                Our mission is to make it easy for everyone to enjoy delightful snacks without leaving home.</p>
        </section>

        <section class="my-4">
            <h2>Our Values</h2>
            <ul>
                <li><b>Quality:</b>We carefully select our snacks to ensure the highest quality.</li>
                <li><b>Customer Satisfaction:</b> Your happiness is our priority.</li>
                <li><b>Innovation</b>: We are always looking for better solutions.</li>
            </ul>
        </section>

        

        <section class="my-4">
            <h2>What We Offer</h2>
            <p>We provide a curated selection of imported snacks, ranging from sweet to savory. 
                Whether you're looking for unique candies, crunchy chips, or exotic flavors, we have something for everyone.
                Plus, our reliable delivery service ensures you can enjoy your favorite snacks from the comfort of your home.</p>
        </section>

        <section class="my-4">
            <h2>Get in Touch</h2>
            <p>If you have any questions, feel free to <a href="contact.aspx">contact us</a>.</p>
        </section>
    </div>

</asp:Content>
