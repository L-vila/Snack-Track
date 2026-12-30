using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class Wishlist : Page
    {
        // Service Instance
        private Snack_trekClient client = new Snack_trekClient();

        protected void Page_Load(object sender, EventArgs e)
        {
             // Check if adding a product to the wishlist
                if (Request.QueryString["productID"] != null)
            {
                AddProductToWishlist(Request.QueryString["productID"]);
            }

            // Check if removing a product from the wishlist
            if (Request.QueryString["removeID"] != null)
            {
                RemoveProductFromWishlist(Request.QueryString["removeID"]);
            }

            // Display the wishlist items if not a postback
            if (!IsPostBack)
            {
                DisplayWishlistItems();
            }

          
        }

        // Method to add a product to the wishlist
        private void AddProductToWishlist(string productIdQuery)
        {
            if (int.TryParse(productIdQuery, out int productID))
            {
                // Initialize the wishlist session if it doesn't exist
                if (Session["WishList"] == null)
                {
                    Session["WishList"] = new List<int>();
                }

                List<int> wishlist = (List<int>)Session["WishList"];

                // Avoid adding duplicate products
                if (!wishlist.Contains(productID))
                {
                    wishlist.Add(productID);
                    Session["NumberOfWishes"] = wishlist.Count; // Update count of wishes
                }
            }
            else
            {
                Response.Write("Invalid Product ID.");
            }
        }

        // Method to remove a product from the wishlist
        private void RemoveProductFromWishlist(string removeIdQuery)
        {
            if (int.TryParse(removeIdQuery, out int removeID) && Session["WishList"] != null)
            {
                List<int> wishlist = (List<int>)Session["WishList"];

                // Check if the product exists in the wishlist before removing
                if (wishlist.Contains(removeID))
                {
                    wishlist.Remove(removeID);
                    Session["NumberOfWishes"] = wishlist.Count; // Update count of wishes
                }
            }
            else
            {
                Response.Write("Invalid Product ID or Wishlist is empty.");
            }

            Response.Redirect("Wishlist.aspx"); // Redirect to refresh the page
        }

        // Method to display wishlist items
        private void DisplayWishlistItems()
        {
            List<int> wishlist = (List<int>)Session["WishList"];
            StringBuilder displayBuilder = new StringBuilder();

            if (wishlist != null && wishlist.Count > 0)
            {
                foreach (int id in wishlist)
                {
                    var product = client.GetProduct(id);

                    if (product != null)
                    {
                        displayBuilder.Append("<tr>");
                        displayBuilder.Append($"<td class='align-middle'><img src='{product.url}' alt='' style='width: 50px;'> {product.name}</td>");
                        displayBuilder.Append($"<td class='align-middle'>R{product.price}</td>");
                        displayBuilder.Append("<td class='align-middle'>");


                        if (Session["UserType"] != null)
                        {
                            String type = Session["UserType"].ToString();

                            if (type.Equals("User") || type.Equals("Manager"))
                            {
                                displayBuilder.Append($"<a class='btn btn-primary'><i class='fas fa-shopping-cart'></i> Add to Cart</a>");
                            }
                            else
                            {
                                displayBuilder.Append($"<a href='cart.aspx?productID={product.id}' class='btn btn-primary'><i class='fas fa-shopping-cart'></i> Add to Cart</a>");
                            }
                        }
                        else
                        {
                            displayBuilder.Append($"<a class='btn btn-primary'><i class='fas fa-shopping-cart'></i> Add to Cart</a>");
                        }
                     


                        displayBuilder.Append("</td>");
                        displayBuilder.Append("<td class='align-middle'>");
                        displayBuilder.Append($"<a href='Wishlist.aspx?removeID={product.id}' class='btn btn-sm btn-danger'><i class='fa fa-times'></i> Remove</a>");
                        displayBuilder.Append("</td>");
                        displayBuilder.Append("</tr>");
                    }
                }

                WishlistView.InnerHtml = displayBuilder.ToString();
            }
            else
            {
                DisplayEmptyWishlist();
            }
        }

        // Method to display empty wishlist message
        private void DisplayEmptyWishlist()
        {
            EmptyView.InnerHtml = @"
                <style>
                    html, body { height: 100%; margin: 0; }
                    .center-content {
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        height: 100vh;
                        width: 100%;
                        margin: 0;
                    }
                    .center-content div { text-align: center; }
                </style>
                <div class='center-content'>
                    <div>
                        <img src='img/wish.png' alt='Empty wishlist' width='200' height='200' />
                        <p>Your wishlist is empty!</p>
                        <a href='Home.aspx' class='btn btn-primary'>Browse Products</a>
                    </div>
                </div>";
        }
    }
}
