<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="fpassword.aspx.cs" Inherits="SnacktrekApplication.fpassword" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TopBarContent" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">





    <style>
        .LOG {
            display: flex;
            justify-content: center;
            align-items: center;
            margin-left: -45%;
            margin-top: 10%;
        }

        .LOG-GROUP2 {
            margin-left: -1.5%;
        }


        .box {
            background-color: white;
            border: 1px solid #ccc;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            width: 600px;
            text-align: center;
            position: relative;
            left: 45%;
            height: 380px;
        }


        .LOG-GROUP {
            margin: 10px 0;
        }

        .forgot-pass {
            font-size: 15px;
            margin: 10px 0;
            color: blue;
        }

        .or-group {
            align-content: center;
        }

        .button {
            background-color: #36454F;
            color: white;
            border-radius: 25px;
        }

            .button:hover {
                background-color: #36454F;
            }

        input {
            width: 300px;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        p {
            font-size: 13px;
        }
    </style>

    <div class="container">
        <div class="LOG">

            <div>
                <hr class="styled-hr" />
                <div class="box">

                    <h2 class="login-heading" style="margin-left: 2%"><b>Forgot Password?</b></h2>

                    <p class="cont-bg">
                        <i>Reset your password by submitting your Email Address linked to your Snack-Trek account.<br />
                            we will send an email with a link to reset your password  </i>
                    </p>


                    <div class="LOG-GROUP">
                        <input type="text" placeholder="Email address" />

                    </div>


                    <div class="btn-group">

                        <asp:Button ID="Submit" runat="server" Text="Submit" CssClass="button" OnClick="btn_submit" PostBackUrl="~/pmessage.aspx" />
                    </div>

                </div>
            </div>


        </div>
    </div>


</asp:Content>

