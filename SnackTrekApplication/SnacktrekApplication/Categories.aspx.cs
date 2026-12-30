using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{

    public partial class Categories : System.Web.UI.Page
    {
        Snack_trekClient sc = new Snack_trekClient();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Request.QueryString["ID"].ToString());
                GetProduct product = sc.GetProdCategory(id);


                if (product != null)
                {

                    dynamic similarproducts = sc.GetProducts();
                    if (similarproducts != null)
                    {
                        List<GetProduct> productslist = new List<GetProduct>(similarproducts);
                        DisplayProducts(productslist, product);
                    }
                }
            }
        }
        private void DisplayProducts(List<GetProduct> list, GetProduct product)
        {
            String Display = "";
            Display += $"<h2 class='section - title position - relative text - uppercase mx - xl - 5 mb - 4'><span class='bg - secondary pr - 3'>{product.category}</span></h2>";
            Display += $"<div class=' row px-xl - 5' >";
            Display += $"<div>";
            Display += $"<hr>";
            Display += $"</div>";
            foreach (GetProduct p in list)
            {

                if (p.category.Equals(product.category))
                {



                    Display += $"<div class='col-lg-3 col-md-4 col-sm-6 pb-1'>";
                    Display += $"<div class='product-item bg-light mb-4'>";
                    Display += $"<div class='product-img position-relative overflow-hidden'>";
                    Display += $"<a href='AboutProduct.aspx?ID={p.id}'> <img class='img-fluid w-100' src='{p.url}' alt=''> </a>";
                    Display += $"<div class='product-action'>";

                    if (Session["UserType"] != null)
                    {
                        String type = Session["UserType"].ToString();

                        if (type.Equals("User") || type.Equals("Manager"))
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
                    Display += $"<h5>R{Math.Round(p.price, 2):F2}</h5>";
                    Display += $"<h6 class='text-muted ml-2'></h6>";
                    Display += $"</div>";
                    Display += $"<div class='d-flex align-items-center justify-content-center mb-1'>";
                    Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                    Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                    Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                    Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                    Display += $"<small class='fa fa-star text-primary mr-1'></small>";
                    Display += $"<small>({p.NumberOfReviews})</small>";
                    Display += $"</div>";
                    Display += $"</div>";
                    Display += $"</div>";
                    Display += $"</div>";
                }
            }
            Display += $"</div>";
            displaysimilarprods.InnerHtml = Display.ToString();
        }



    }

}
