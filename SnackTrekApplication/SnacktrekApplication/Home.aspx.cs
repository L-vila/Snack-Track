using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class Home : System.Web.UI.Page
    {
        Snack_trekClient client = new Snack_trekClient();

        private String getreviewStars(GetProduct product)
        {

            int initialRating = 0;
            String Display = "";

            //Get the reviews
            dynamic dbreviews = client.GetReviews(product.id);


            foreach (GetReview r in dbreviews)
            {
                initialRating += r.Rating;
            }

            if (product.NumberOfReviews == 0)
            {
                Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                Display += $"<small class='fa fa-star text-primary mr-1'></small>";
            }
            else
            {
                Decimal Rating = initialRating / product.NumberOfReviews;



                int fullStars = (int)Math.Floor(Rating); // Number of full stars
                bool hasHalfStar = (Rating - fullStars) >= 0.5m; // Check if there's a half star
                int emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0); // Number of empty stars

                for (int i = 0; i < fullStars; i++)
                {
                    Display += "<small class='fas fa-star text-primary mr-1'></small>";
                }

                if (hasHalfStar)
                {
                    Display += "<small class='fas fa-star-half-alt text-primary mr-1'></small>";
                }


                for (int i = 0; i < emptyStars; i++)
                {
                    Display += "<small class='far fa-star text-primary mr-1'></small>";
                }

            }

            return Display;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                dynamic CategoryList = client.GetCategories();
                String Display = "";

                foreach(ServiceReference1.GetCategory c in CategoryList)
                {
                    if(c!=null)
                    {
                        Display += $"<div class='col-lg-3 col-md-4 col-sm-6 pb-1'>";
                        Display += $"<a class='text-decoration-none' href=''>";
                        Display += $"<div class='cat-item d-flex align-items-center mb-4'>";
                        Display += $"<div class='overflow-hidden' style='width: 300px; height: 300px;'>";
                        Display += $"<a href='Categories.aspx?ID={c.id}'> <img class='img-fluid' src='{c.url}' alt=''> </a>";
                        Display += $"</div>";
                        Display += $"<div class='flex-fill pl-3'>";
                        Display += $"<a href='Categories.aspx?ID={c.id}'><h6>{c.name}</h6> </a>";
                        Display += $"<small class='text-body'></small>";
                        Display += $"</div>";
                        Display += $"</div>";
                        Display += $"</a>";
                        Display += $"</div>";
                    }

                }

                dynamic ProductList = client.GetProducts();
                String DisplayFeatured = "";
                String DisplayRecent = "";
                String DisplaySale = "";

                foreach(ServiceReference1.GetProduct p in ProductList)
                {

                    if(p.status.Equals("Featured")&& p.IsActive==true)
                    {
                        DisplayFeatured += $"<div class='col-lg-3 col-md-4 col-sm-6 pb-1'>";
                        DisplayFeatured += $"<div class='product-item bg-light mb-4'>";
                        DisplayFeatured += $"<div class='product-img position-relative overflow-hidden'>";
                        DisplayFeatured += $"<a href='AboutProduct.aspx?ID={p.id}'> <img class='img-fluid w-100' src='{p.url}' alt=''> </a>";
                        DisplayFeatured += $"<div class='product-action'>";


                        if (Session["UserType"] != null)
                        {
                            String type = Session["UserType"].ToString();

                            if(type.Equals("User") || type.Equals("Manager"))
                            {
                                DisplayFeatured += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                            }
                            else
                            {
                                DisplayFeatured += $"<a class='btn btn-outline-dark btn-square' href='cart.aspx?productID={p.id}'><i class='fa fa-shopping-cart'></i></a>";
                            }
                        }
                        else
                        {
                            DisplayFeatured += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                        }
                          


                        DisplayFeatured += $"<a class='btn btn-outline-dark btn-square' href='Wishlist.aspx?productID={p.id}'><i class='far fa-heart'></i></a>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"<div class='text-center py-4'>";
                        DisplayFeatured += $"<a class='h6 text-decoration-none text-truncate' href='AboutProduct.aspx?ID={p.id}' >{p.name}</a>";
                        DisplayFeatured += $"<div class='d-flex align-items-center justify-content-center mt-2'>";
                        DisplayFeatured += $"<h5>R{Math.Round(p.price, 2):F2}</h5>";
                        DisplayFeatured += $"<h6 class='text-muted ml-2'></h6>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"<div class='d-flex align-items-center justify-content-center mb-1'>";
                        DisplayFeatured += getreviewStars(p);
                        DisplayFeatured += $"<small>({p.NumberOfReviews})</small>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"</div>";
                        DisplayFeatured += $"</div>";
                    }
                }

                foreach (ServiceReference1.GetProduct p in ProductList)
                {

                    if (p.status.Equals("Recent") && p.IsActive == true)
                    {
                        DisplayRecent += $"<div class='col-lg-3 col-md-4 col-sm-6 pb-1'>";
                        DisplayRecent += $"<div class='product-item bg-light mb-4'>";
                        DisplayRecent += $"<div class='product-img position-relative overflow-hidden'>";
                        DisplayRecent += $"<a href='AboutProduct.aspx?ID={p.id}'> <img class='img-fluid w-100' src='{p.url}' alt=''> </a>";
                        DisplayRecent += $"<div class='product-action'>";


                        if (Session["UserType"] != null)
                        {
                            String type = Session["UserType"].ToString();

                            if (type.Equals("User") || type.Equals("Manager"))
                            {
                                DisplayRecent += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                            }
                            else
                            {
                                DisplayRecent += $"<a class='btn btn-outline-dark btn-square' href='cart.aspx?productID={p.id}'><i class='fa fa-shopping-cart'></i></a>";
                            }
                        }
                        else
                        {
                            DisplayRecent += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                        }

                       


                        DisplayRecent += $"<a class='btn btn-outline-dark btn-square' href='Wishlist.aspx?productID={p.id}'><i class='far fa-heart'></i></a>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"<div class='text-center py-4'>";
                        DisplayRecent += $"<a class='h6 text-decoration-none text-truncate' href='AboutProduct.aspx?ID={p.id}'>{p.name}</a>";
                        DisplayRecent += $"<div class='d-flex align-items-center justify-content-center mt-2'>";
                        DisplayRecent += $"<h5>R{Math.Round(p.price, 2):F2}</h5>";
                        DisplayRecent += $"<h6 class='text-muted ml-2'></h6>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"<div class='d-flex align-items-center justify-content-center mb-1'>";
                        DisplayRecent += getreviewStars(p);
                        DisplayRecent += $"<small>({p.NumberOfReviews})</small>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"</div>";
                        DisplayRecent += $"</div>";
                    }
                }

                foreach (ServiceReference1.GetProduct p in ProductList)
                {

                    if (p.status.Equals("Sale") && p.IsActive == true)
                    {
                        DisplaySale += $"<div class='col-lg-3 col-md-4 col-sm-6 pb-1'>";
                        DisplaySale += $"<div class='product-item bg-light mb-4'>";
                        DisplaySale += $"<div class='product-img position-relative overflow-hidden'>";
                        DisplaySale += $"<a href='AboutProduct.aspx?ID={p.id}'> <img class='img-fluid w-100' src='{p.url}' alt=''> </a>";
                        DisplaySale += $"<div class='product-action'>";

                        if (Session["UserType"] != null)
                        {
                            String type = Session["UserType"].ToString();

                            if (type.Equals("User") || type.Equals("Manager"))
                            {
                                DisplaySale += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                            }
                            else
                            {
                                DisplaySale += $"<a class='btn btn-outline-dark btn-square' href='cart.aspx?productID={p.id}'><i class='fa fa-shopping-cart'></i></a>";
                            }
                        }
                        else
                        {
                            DisplaySale += $"<a class='btn btn-outline-dark btn-square'><i class='fa fa-shopping-cart'></i></a>";
                        }


                      


                        DisplaySale += $"<a class='btn btn-outline-dark btn-square' href='Wishlist.aspx?productID={p.id}'><i class='far fa-heart'></i></a>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"<div class='text-center py-4'>";
                        DisplaySale += $"<a class='h6 text-decoration-none text-truncate' href='AboutProduct.aspx?ID={p.id}'>{p.name}</a>";
                        DisplaySale += $"<div class='d-flex align-items-center justify-content-center mt-2'>";
                        DisplaySale += $"<h5>R{Math.Round(p.price, 2):F2}</h5>";
                        DisplaySale += $"<h6 class='text-muted ml-2'></h6>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"<div class='d-flex align-items-center justify-content-center mb-1'>";
                        DisplaySale += getreviewStars(p);
                        DisplaySale += $"<small>({p.NumberOfReviews})</small>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"</div>";
                        DisplaySale += $"</div>";
                    }
                }

                SalesView.InnerHtml = DisplaySale.ToString();
                RecentView.InnerHtml = DisplayRecent.ToString();
                CategoryView.InnerHtml = Display.ToString();
                FeaturedView.InnerHtml = DisplayFeatured.ToString();

            }
        }
    }
}