<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="pmessage.aspx.cs" Inherits="SnacktrekApplication.pmessage" %>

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
           margin-left:-45%;
           margin-top: 10%;     
        }
        .LOG-GROUP2 {

            margin-left:-1.5%;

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
}


        .LOG-GROUP {

            margin: 10px 0; 

        }

        .forgot-pass {  

            font-size: 15px;
            margin: 10px 0;
            color:blue;


        }
        .or-group {

           align-content:center;



        }
        .button{
             background-color: #36454F;
            color: white;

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

    </style>

    <div class="container">
        <div class="LOG">

            <div>

                <hr class="styled-hr" />
                <div class="box">

                    <p class="cont-bg"><i>Email to reset your password has been sent ,please check your mail for the link and proceed forward   </i></p>

                    <p>if you didn't receive the  email press here to</p>
                    <a class="forgot-pass" href="pmessage.aspx"><b>Resend </b></a>

                </div>

            </div>

        </div>
    </div>

</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
