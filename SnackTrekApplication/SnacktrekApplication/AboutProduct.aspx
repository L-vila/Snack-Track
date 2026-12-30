<%@ Page Title="" Language="C#" MasterPageFile="~/SnackTrek.Master" AutoEventWireup="true" CodeBehind="AboutProduct.aspx.cs" Inherits="SnacktrekApplication.AboutProduct" %>

<asp:Content ID="Content4" ContentPlaceHolderID="CarouselContent" runat="server">
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="server">


        <!-- Shop Detail Start -->
    <div class="container-fluid pb-5">
        <div class="row px-xl-5">
            <div class="col-lg-5 mb-30">
                <img class="w-100 h-100" alt="Image" id="productimg" runat="server">
            </div>

            <div class="col-lg-7 h-auto mb-30">
                <div class="h-100 bg-light p-30">
                    <h3 id="ProductName" runat="server"></h3>
                    <div class="d-flex mb-3" id="displayRetingStars">
                        <div class="text-primary mr-2" id="RatingStars" runat="server">
                           
                        </div>
                        <small class="pt-1" id="numreviews" runat="server"></small>
                    </div>
                    <h3 class="font-weight-semi-bold mb-4" id="productprice" runat="server"></h3>
                    <p class="mb-4" id="productdescription" runat="server"></p>

                    <div class="d-flex mb-3">
                        <strong class="text-dark mr-3">Ingredients:</strong>
                        <p class="mb-4" id="prodingredients" runat="server"></p>
                    </div>

                    <div class="d-flex align-items-center mb-4 pt-2" id="buttonsView" runat="server">

                        <div style="margin-right: 20px;">
                            <button class="btn btn-primary px-3">
                                <i class="fa fa-shopping-cart mr-1"></i>Add To
							Cart</button>
                        </div>

                        <button class="btn btn-primary px-3">
                            Add To Shopping List</button>

                    </div>
                    <div class="d-flex pt-2">
                        <strong class="text-dark mr-2">Share on:</strong>
                        <div class="d-inline-flex">
                            <a class="text-dark px-2" href="">
                                <i class="fab fa-facebook-f"></i>
                            </a>
                            <a class="text-dark px-2" href="">
                                <i class="fab fa-twitter"></i>
                            </a>
                            <a class="text-dark px-2" href="">
                                <i class="fab fa-linkedin-in"></i>
                            </a>
                            <a class="text-dark px-2" href="">
                                <i class="fab fa-pinterest"></i>
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row px-xl-5">
            <div class="col">
                <div class="bg-light p-30">
                    <div class="nav nav-tabs mb-4">
                        <a class="nav-item nav-link text-dark active" data-toggle="tab" href="#tab-pane-3">

                          Reviews(<%= Session["NumberOfReviews"] != null ? Session["NumberOfReviews"].ToString() : "0" %>)

                        </a> <%--Use Session Variables to keep track of number of reviews--%>
                    </div>
                    <div class="tab-content">

                        <div class="tab-pane fade show active" id="tab-pane-3">
                            <div class="row">
                                <div class="col-md-6" id="DisplayReviews" runat="server">
                                    
                                    



                                     
                                </div>
                                <div class="col-md-6">
                                    <h4 class="mb-4">Leave a review</h4>
                                    <small>Your email address will not be published. Required fields are marked *</small>

                                    
                                        <div class="form-group">
                                            <label for="message">Your Review *</label>
                                            <textarea id="txtmessage" cols="30" rows="5" class="form-control"  runat="server"></textarea>
                                        </div>
                                        <div class="form-group">
                                            <label for="name">Your Name *</label>
                                            <input type="text" class="form-control" id="txtname" runat="server"/>
                                        </div>
                                        <div class="form-group">
                                            <label for="email">Your Email *</label>
                                            <input type="email" class="form-control" id="txtemail"  runat="server"/>
                                        </div>

                                        <div class="form-group">
                                            <label for="Rating">Your Rating *</label>
                                            <asp:DropDownList ID="ddlRating" runat="server" class="form-control">
                                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                                
                                            </asp:DropDownList>

                                        </div>
                                        <div class="form-group mb-0">
                  
                                         
                                            <asp:LinkButton ID="btnReviews" runat="server" Text="Leave Your Review" class="btn btn-primary px-3" OnClick="btnReview_OnClick"></asp:LinkButton>
                                     
                                            </div>
                                        
                                        
                                    
                                </div>
                                
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Shop Detail End -->


    <!-- Products Start -->
    <div class="container-fluid py-5">
        <h2 class="section-title position-relative text-uppercase mx-xl-5 mb-4"><span class="bg-secondary pr-3">You May Also Like</span></h2>
        <div class="row px-xl-5">
            <div class="col">
                <div class="owl-carousel related-carousel" id="displaysimilarprods" runat="server">
                </div>
            </div>
        </div>
    </div>
    <!-- Products End -->

</asp:Content>

<asp:Content ID="Content6" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
