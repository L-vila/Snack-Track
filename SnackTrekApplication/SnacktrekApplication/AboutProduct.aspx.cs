using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class AboutProduct : System.Web.UI.Page
    {
        Snack_trekClient sc = new Snack_trekClient();
        private bool reviewexists = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    int id = Convert.ToInt32(Request.QueryString["ID"].ToString());
                    GetProduct product = sc.GetProduct(id);


                    if (product != null)
                    {
                        String CartLink = $"cart.aspx?productID={product.id}";
                        String ListLink = $"Wishlist.aspx?productID={product.id}";
                        String btn1name = "Add To Cart";
                        String btn2name = "Add To Shopping List";
                        String showcart = "<i class='fa fa-shopping-cart mr-1'></i>";

                        if (Session["UserID"] != null)
                        {
                            if (Session["UserType"].ToString().Equals("Manager"))
                            {
                                CartLink = $"EditProduct.aspx?productID={product.id}";
                                ListLink = $"DeleteProduct.aspx?productID={product.id}";
                                btn1name = "Edit Product";
                                btn2name = "Delete Product";
                                showcart = " ";


                            }
                        }
                        else
                        {
                            CartLink = "Login.aspx";
                            ListLink = "Login.aspx";
                        }








                        Session["NumberOfReviews"] = product.NumberOfReviews;
                        ProductName.InnerText = product.name;
                        productimg.Src = product.url;
                        numreviews.InnerText = $"({product.NumberOfReviews})";
                        productdescription.InnerText = product.description;
                        productprice.InnerText = "R" + Math.Round(product.price, 2);
                        prodingredients.InnerText = product.ingredients;
                        buttonsView.InnerHtml = $@"<div style='margin-right: 20px;'>
                                          <a href='{CartLink}' class='btn btn-primary px-3'>
                                          {showcart} 
                                            {btn1name} </a>
                                           </div>
                                          <a href='{ListLink}' class='btn btn-primary px-3'>
                                            {btn2name}</a>";


                        if (product.NumberOfReviews == 0)
                        {
                            String Display = "";

                            Display += "<small class='fas fa-star'></small>";
                            Display += "<small class='fas fa-star'></small>";
                            Display += "<small class='fas fa-star'></small>";
                            Display += "<small class='far fa-star'></small>";
                            Display += "<small class='far fa-star'></small>";

                            RatingStars.InnerHtml = Display;


                        }
                        else
                        {
                            dynamic prodreviews = sc.GetReviews(id);
                            List<GetReview> reviews = new List<GetReview>(prodreviews);

                            ProcessStarRatings(reviews, product);



                        }

                        //Procees the reviews

                        dynamic screviews = sc.GetReviews(id);

                        if (screviews != null)
                        {

                            List<GetReview> reviews = new List<GetReview>(screviews);
                            DisplayReview(reviews, product);

                        }






                        dynamic similarproducts = sc.GetProducts();
                        if (similarproducts != null)
                        {
                            List<GetProduct> productslist = new List<GetProduct>(similarproducts);
                            DisplayProducts(productslist, product);
                        }


                        if (Session["UserID"] != null && Session["UserType"].ToString().Equals("Customer"))
                        {
                            int userID = Convert.ToInt32(Session["UserID"].ToString());

                            var review = sc.GetReview(id, userID);

                            if (review != null)
                            {
                                txtname.Value = review.Username;
                                txtemail.Value = review.UserEmail;
                                txtmessage.Value = review.Comment;
                                ddlRating.SelectedItem.Text = review.Rating.ToString();


                                reviewexists = true;

                            }


                        }

                    }
                    else
                    {
                        Response.Redirect("Home.aspx");

                    }

                }
                else
                {
                    Response.Redirect("Home.aspx");
                }


            }

        }

        private void DisplayProducts(List<GetProduct> list, GetProduct product)
        {
            String Display = "";

            foreach (GetProduct p in list)
            {
                if (p.category.Equals(product.category) && !p.name.Equals(product.name))
                {
                    Display += $"<div class='product-item bg-light'>";
                    Display += $"<div class='product-img position-relative overflow-hidden'>";
                    Display += $"<img class='img-fluid w-100' src='{p.url}' alt=''>";
                    Display += $"<div class='product-action'>";

                    if (Session["UserType"] != null)
                    {
                        String type = Session["UserType"].ToString();

                        if (type.Equals("User") || type.Equals("Manager") )
                        {
                            Display += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                        }
                        else
                        {
                            Display += $"<a class='btn btn-outline-dark btn-square' href='cart.aspx?productID={p.id}'><i class='fa fa-shopping-cart'></i></a>";
                        }
                    }
                    else
                    {
                        Display += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                    }


                  


                    Display += $"<a class='btn btn-outline-dark btn-square' href='Wishlist.aspx?productID={p.id}'><i class='far fa-heart'></i></a>";
                    Display += $"</div>";
                    Display += $"</div>";
                    Display += $"<div class='text-center py-4'>";
                    Display += $"<a class='h6 text-decoration-none text-truncate' href='AboutProduct.aspx?ID={p.id}'>{p.name}</a>";
                    Display += $"<div class='d-flex align-items-center justify-content-center mt-2'>";
                    Display += $"<h5>R{Math.Round(p.price, 2)}</h5>";
                    Display += $"</div>";
                    Display += $"</div>";
                    Display += $"</div>";
                }
            }

            displaysimilarprods.InnerHtml = Display;
        }
        protected void btnReview_OnClick(object sender, EventArgs e)
        {

            if (Session["UserID"] != null)
            {

                if (Session["UserType"].ToString().Equals("Manager"))
                {
                    DisplayErrorMessage("This is only for customers.");
                }
                else if (Session["UserType"].ToString().Equals("Customer"))
                {

                    //Get Review from the user
                    String Comment = txtmessage.Value; String Name = txtname.Value; String Email = txtemail.Value;
                    int Rating = int.Parse(ddlRating.SelectedValue);
                    int userID = Convert.ToInt32(Session["UserID"].ToString());
                    int productID = Convert.ToInt32(Request.QueryString["ID"].ToString());

                    bool result = false;
                    if (reviewexists)
                    {
                        result = sc.EditReview(userID, Name, Email, productID, Comment, Rating);
                    }
                    else
                    {
                        result = sc.AddReview(userID, Name, Email, productID, Comment, Rating);

                    }





                    if (result)
                    {
                        DisplayErrorMessage("Review Has Been Added");
                        Response.Redirect(Request.RawUrl);
                    }
                    else
                    {
                        DisplayErrorMessage("Please Try Again");
                    }
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }


        }

        public void DisplayReview(List<GetReview> reviews, GetProduct product)
        {
            String Display = "";

            Display += $"<h4 class='mb-4'>" + product.NumberOfReviews + " Reviews for " + product.name + "</h4>";

            foreach (GetReview r in reviews)
            {
                Display += "<div class='media mb-4'>";
                Display += "<div class='media-body'>";
                Display += $"<h6>{r.Username}<small> - <i>{r.Date}</i></small></h6>";
                Display += "<div class='text-primary mb-2'>";
                Display += getreviewStars(r.Rating);
                Display += "</div>";
                Display += $"<p>{r.Comment}</p>";
                Display += "</div>";
                Display += "</div>";
            }


            DisplayReviews.InnerHtml = Display;
        }


        private String getreviewStars(Decimal Rating)
        {
            String Display = "";

            int fullStars = (int)Math.Floor(Rating); // Number of full stars
            bool hasHalfStar = (Rating - fullStars) >= 0.5m; // Check if there's a half star
            int emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0); // Number of empty stars

            for (int i = 0; i < fullStars; i++)
            {
                Display += "<i class='fas fa-star'></i>";
            }

            if (hasHalfStar)
            {
                Display += "<i class='fas fa-star-half-alt'></i>";
            }


            for (int i = 0; i < emptyStars; i++)
            {
                Display += "<i class='far fa-star'></i>";
            }

            return Display;
        }


        private void DisplayErrorMessage(string message)
        {
            string script = $"alert('{message}');";
            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
        }

        private void ProcessStarRatings(List<GetReview> reviews, GetProduct product)
        {
            int Ratings = 0;

            foreach (GetReview r in reviews)
            {
                Ratings += r.Rating;
            }
            Decimal finalRating = Ratings / product.NumberOfReviews;

            String Display = getreviewStars(finalRating);

            RatingStars.InnerHtml = Display;
        }
    }
}

