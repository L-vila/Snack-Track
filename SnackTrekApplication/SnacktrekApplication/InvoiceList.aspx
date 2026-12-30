<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="InvoiceList.aspx.cs" Inherits="SnacktrekApplication.InvoiceList" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">

   <div>
    <h2>Invoice List</h2>
    <table border="1" cellpadding="10" cellspacing="0">
        <thead>
            <tr>
                <th>Invoice ID</th>
                <th>Invoice Date</th>
                <th>Total Amount</th>
                <th>Payment Method</th>
                <th>Action</th>
            </tr>
        </thead>
        <tbody id="InvoiceView" runat="server">
            
           

        </tbody>

    </table>
</div>


</asp:Content>
