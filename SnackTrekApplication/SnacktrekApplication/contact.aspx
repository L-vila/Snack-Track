<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="contact.aspx.cs" Inherits="SnacktrekApplication.contact" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .container {
            display: flex;
            justify-content: space-between; /* Space between sections */
            max-width: 1200px;
            margin: auto; /* Center the container */
            padding: 20px;
        }

        .contact-container {
            border: 2px solid #36454F;
            padding: 20px;
            border-radius: 8px;
            background-color: #f9f9f9;
            margin-right: 20px; /* Space between sections */
            flex: 1;
        }

        .inquiries-section {
            flex: 0 0 300px;
            background-color: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1); /* Optional shadow */
        }

        .contact-form {
            display: flex;
            flex-direction: column;
        }

        .form-group {
            margin-bottom: 15px;
        }

        label {
            margin-bottom: 5px;
        }

        input[type="text"], input[type="email"], textarea {
            width: 250px;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }

        input[type="submit"] {
            background-color: #36454F;
            color: white;
            border: none;
            padding: 10px;
            border-radius: 25px;
            cursor: pointer;
            width: 120px;
        }

            input[type="submit"]:hover {
                background-color: #0056b3;
            }
    </style>
    <div class="container">
        <div class="contact-container">
            <h2>Get in touch</h2>
            <p>If you have any inquiries or need assistance, please don't hesitate to reach out to us.</p>
            <div id="contactForm">
                <div class="contact-form">
                    <div class="form-group">
                        <label for="txtName">Name:</label>
                        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="txtEmail">Email:</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="form-group">

                        <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="4" placeholder="Enter your message" required="required"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="Button1" runat="server" Text="SUBMIT" />
                    </div>
                </div>
            </div>
        </div>

        <div class="inquiries-section">
            <h3>General Enquiries</h3>
            <p>Email: service@snacktrek.co.za</p>
            <p>Phone: 031 010 0006</p>
            <h4>Call Centre Operating Hours:</h4>
            <br />
            <p>
                Monday - Friday 8am - 5.30pm<br />
                Saturday 8am - 5pm<br />
                Sunday 9am - 1pm<br />
                Public Holidays 9am - 1pm<br />
                Christmas and New Year’s Day – Closed
            </p>
        </div>
    </div>

</asp:Content>

