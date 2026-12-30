<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="InvoiceDetails.aspx.cs" Inherits="SnacktrekApplication.InvoiceDetails" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

        <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 20px;
        }
        .container {
            max-width: 800px;
            margin: auto;
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
        }
        h2 {
            text-align: center;
            color: #333;
        }
        .invoice-details {
            margin: 20px 0;
        }
        .invoice-details table {
            width: 100%;
            border-collapse: collapse;
        }
        .invoice-details th, .invoice-details td {
            border: 1px solid #ccc;
            padding: 10px;
            text-align: left;
        }
        .invoice-details th {
            background-color: #f9f9f9;
            color: #333;
        }
        .total {
            font-weight: bold;
            font-size: 1.1em;
            text-align: right;
        }
        .back-button {
            display: inline-block;
            margin: 20px 0;
            padding: 10px 15px;
            background-color: #007bff;
            color: white;
            text-decoration: none;
            border-radius: 5px;
        }
        .back-button:hover {
            background-color: #0056b3;
        }
    </style>

        <div class="container">
        <h2>Invoice Details</h2>
        <div class="invoice-details">
            <table>
                
                <tbody id="invView" runat="server">

                    
                </tbody>
            </table>
        </div>
       
        <asp:Button ID="ButtonBack" class="back-button" runat="server" Text="Back to Invoice List" OnClick="Back_Click" />
        <asp:Button ID="ButtonPrint" class="back-button" runat="server" Text="Print Invoice" OnClick="Print_Click" />

    </div>

</asp:Content>
