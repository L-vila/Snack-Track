using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Web.UI;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }

    public partial class cart : System.Web.UI.Page
    {
        // Service Instance
        Snack_trekClient client = new Snack_trekClient();

        protected void CheckOutButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("transact.aspx");
        }
          protected void Page_Load(object sender, EventArgs e)
          {
          
            if (Session["CartList"] == null)
            {
                Session["CartList"] = new List<CartItem>();
                List<CartItem> Cartlist = (List<CartItem>)Session["CartList"];

                dynamic items = client.GetCartItems();

                foreach(ServiceReference1.GetCartItem m in items)
                {
                    CartItem objItem = new CartItem();

                    if (Session["UserID"] != null)
                    {
                        int userid = int.Parse(Session["UserID"].ToString());
                        ServiceReference1.GetCart cart = client.Get_Cart(userid);

                        if(cart!=null)
                        {
                            if (m.cart_id == cart.id && m.IsActive == true && m.quantity > 0)
                            {
                                objItem.ProductID = m.product_id;
                                objItem.Quantity = m.quantity;

                                if (!Cartlist.Contains(objItem))
                                {
                                    Cartlist.Add(objItem);
                                }

                            }
                        }
                      
                        
                    }
                }

                Session["NumberOfItems"] = Cartlist.Count;

            }

            HandleCartChanges();
 
            if (!IsPostBack)
            {
                DisplayCart();
            }
        }

        private void HandleCartChanges()
        {
            var Cartlist = (List<CartItem>)Session["CartList"];

            if (Cartlist != null)
            {
                
                if (int.TryParse(Request.QueryString["change"], out int changeAmount) &&
                    int.TryParse(Request.QueryString["productID"], out int productID))
                {
                    UpdateCartQuantity(Cartlist, productID, changeAmount);
                }
               
                if (int.TryParse(Request.QueryString["removeID"], out int removeID))
                {
                    RemoveCartItem(Cartlist, removeID);
                    
                }
                
                if (int.TryParse(Request.QueryString["productID"], out int ProductID))
                {
                    AddProductToCart(Cartlist, ProductID);
                }
            }
        }

        private void UpdateCartQuantity(List<CartItem> Cartlist, int productID, int changeAmount)
        {
            var item = Cartlist.FirstOrDefault(x => x.ProductID == productID);
            if (item != null)
            {
                item.Quantity += changeAmount;

                if (item.Quantity <= 0)
                {
                    Cartlist.Remove(item);
                    client.UpdateQuantity(productID, 0);  
                    client.DeactivateCartItem(productID);  
                }
                else
                {
                    client.UpdateQuantity(productID, item.Quantity);   
                }

                Session["CartList"] = Cartlist;
                Response.Redirect("cart.aspx");
            }
        }

        private void RemoveCartItem(List<CartItem> Cartlist, int productID)
        {
            var itemToRemove = Cartlist.FirstOrDefault(x => x.ProductID == productID);
            if (itemToRemove != null)
            {
                Cartlist.Remove(itemToRemove);
                client.UpdateQuantity(productID, 0);   
                client.DeactivateCartItem(productID);  

                Session["CartList"] = Cartlist;

                if (Session["NumberOfItems"]!=null)
                {
                    int count = int.Parse(Session["NumberOfItems"].ToString());
                    count =+-1;

                    if (count < 0)
                    {
                        Session["NumberOfItems"] = 0;
                    }
                    else
                    {
                        Session["NumberOfItems"] = count;
                    }
                    
                }
                Response.Redirect("cart.aspx");
            }
        }

        private void AddProductToCart(List<CartItem> Cartlist, int ProductID)
        {
            var existingItem = Cartlist.FirstOrDefault(x => x.ProductID == ProductID);


            foreach(CartItem m in Cartlist)
            {
                if (Session["UserID"] != null)
                {
                    int userid = int.Parse(Session["UserID"].ToString());

                    var cart = client.Get_Cart(userid);
                    if (cart == null)
                    {
                        bool success = client.CreateCart(userid);
                        if (success)
                        {
                            cart = client.Get_Cart(userid);
                            var itemTocheck = client.Get_CartItem(ProductID);

                            if (itemTocheck != null)
                            {
                                int counter = itemTocheck.quantity + 1;
                                client.UpdateQuantity(itemTocheck.product_id, counter);
                            }
                            else
                            {
                                client.AddCartItem(cart.id, ProductID, m.Quantity);
                                client.ActivateCartItem(ProductID);
                            }
                        }
          
                    }
                    else if(cart!=null)
                    {
                        cart = client.Get_Cart(userid);

                        var itemTocheck = client.Get_CartItem(ProductID);
                        
                        if(itemTocheck!=null)
                        {
                            int counter = itemTocheck.quantity + 1;
                            client.UpdateQuantity(itemTocheck.product_id, counter);
                        }
                        else
                        {
                            client.AddCartItem(cart.id, ProductID, m.Quantity);
                            client.ActivateCartItem(ProductID);
                        }
                       
                    }
                }
                
            }

            if (existingItem != null)
            {
                existingItem.Quantity++;
                client.UpdateQuantity(existingItem.ProductID, existingItem.Quantity);  
                client.ActivateCartItem(existingItem.ProductID);   
            }
            else
            {
                Cartlist.Add(new CartItem { ProductID = ProductID, Quantity = 1 });

                if (Session["UserID"] != null)
                {
                    int userid = int.Parse(Session["UserID"].ToString());

                    var cart = client.Get_Cart(userid);
                    if (cart == null)
                    {
                        bool success = client.CreateCart(userid);
                        if (success)
                        {
                            cart = client.Get_Cart(userid);
                            var itemTocheck = client.Get_CartItem(ProductID);

                            if (itemTocheck != null)
                            {
                                int counter = itemTocheck.quantity + 1;
                                client.UpdateQuantity(itemTocheck.product_id, counter);
                            }
                            else
                            {
                                client.AddCartItem(cart.id, ProductID,1);
                                client.ActivateCartItem(ProductID);
                            }
                        }
                    }
                    else if(cart!=null)
                    {
                        cart = client.Get_Cart(userid);
                        var itemTocheck = client.Get_CartItem(ProductID);

                        if (itemTocheck != null)
                        {
                            int counter = itemTocheck.quantity + 1;
                            client.UpdateQuantity(itemTocheck.product_id, counter);
                        }
                        else
                        {
                            client.AddCartItem(cart.id, ProductID, 1);
                            client.ActivateCartItem(ProductID);
                        }
                    }
                }
            }

            Session["CartList"] = Cartlist;
        }

        private void DisplayCart()
        {
            List<CartItem> Cartlist = (List<CartItem>)Session["CartList"];
            if (Cartlist != null && Cartlist.Count > 0)
            {
                string Display = "";
                decimal subtotal = 0;
                int Counter = 0;
                foreach (CartItem item in Cartlist)
                {
                    Counter++;
                    var product = client.GetProduct(item.ProductID);

                    if (Session["UserType"]!=null)
                    {
                        String type = Session["UserType"].ToString();

                        if (product != null && type.Equals("Customer"))
                        {
                            decimal productTotal = product.price * item.Quantity;
                            subtotal += productTotal;

                            Display += $"<tr>";
                            Display += $"<td class='align-middle'>";
                            Display += $"<img src='{product.url}' alt='{product.name}' style='width: 50px;' /> {product.name}</td>";
                            Display += $"<td class='align-middle'>R{Math.Round(product.price, 2):F2}</td>";

                            Display += $"<td class='align-middle'>";
                            Display += $"<div class='input-group quantity mx-auto' style='width: 100px;'>";
                            Display += $"<div class='input-group-btn'>";
                            Display += $"<button type='button' class='btn btn-sm btn-primary btn-minus' onclick='updateQuantity({product.id}, -1)'>";
                            Display += $"<i class='fa fa-minus'></i>";
                            Display += $"</button>";
                            Display += $"</div>";
                            Display += $"<input type='text' class='form-control form-control-sm bg-secondary border-0 text-center' value='{item.Quantity}' readonly>";
                            Display += $"<div class='input-group-btn'>";
                            Display += $"<button type='button' class='btn btn-sm btn-primary btn-plus' onclick='updateQuantity({product.id}, 1)'>";
                            Display += $"<i class='fa fa-plus'></i>";
                            Display += $"</button>";
                            Display += $"</div>";
                            Display += $"</div>";
                            Display += $"</td>";

                            Display += $"<td class='align-middle'>R{productTotal:F2}</td>";
                            Display += $"<td class='align-middle'>";
                            Display += $"<a href='cart.aspx?removeID={item.ProductID}' class='btn btn-sm btn-danger'><i class='fa fa-times'></i></a>";
                            Display += $"</td>";
                            Display += $"</tr>";
                        }
                    }

                }

                decimal shipping = 10.00m;
                decimal taxRate = 0.15m;   
                decimal discountRate = 0.10m;  
                decimal discount = 0;  
 
                if (subtotal >= 1000)
                {
                    discount = subtotal * discountRate;
                    subtotal -= discount;   
                }

                decimal tax = subtotal * taxRate;
                decimal total = subtotal + shipping + tax;
 
                if (subtotal >= 500)
                {
                    total = subtotal + tax;   
                    RenderSummary(subtotal, 0, tax, total, discount);   
                }
                else
                {
                    RenderSummary(subtotal, shipping, tax, total, discount);  
                }

                Session["NumberOfItems"] = Counter;
                Session["discount"] = discount;
                Session["tax"] = tax;
                Session["Subtotal"] = subtotal;
                Session["Shipping"] = shipping;
                Session["Total"] = total;

                CartView.InnerHtml = Display;
            }
            else
            {
                ShowEmptyCart();
            }
        }


        private void ShowEmptyCart()
        {
            EmptyView.InnerHtml = @"
            <div class='center-content'>
                <div>
                    <img src='img/cart.png' alt='Empty Cart' width='200' height='200' />
                    <p>Your Cart is empty!</p>
                    <a href='Home.aspx' class='btn btn-primary'>Browse Products</a>
                </div>
            </div><br/>";
        }

        void RenderSummary(decimal subtotal, decimal shipping, decimal tax, decimal total, decimal discount)
        {
            string discountHtml = discount > 0 ? $@"
        <div class='d-flex justify-content-between mb-3'>
            <h6>Discount (10%)</h6>
            <h6>-{discount.ToString("C", CultureInfo.GetCultureInfo("en-ZA"))}</h6>
        </div>" : "";

            Summary.InnerHtml = $@"
        <div class='border-bottom pb-2'>
            <div class='d-flex justify-content-between mb-3'>
                <h6>Subtotal</h6>
                <h6>{subtotal.ToString("C", CultureInfo.GetCultureInfo("en-ZA"))}</h6>
            </div>
            {discountHtml}
            <div class='d-flex justify-content-between mb-3'>
                <h6>Tax (15%)</h6>
                <h6>{tax.ToString("C", CultureInfo.GetCultureInfo("en-ZA"))}</h6>
            </div>
            <div class='d-flex justify-content-between'>
                <h6>Shipping  : <span> <p> Free Delivery For Orders Above R500</p> </span> </h6>
                <h6>{shipping.ToString("C", CultureInfo.GetCultureInfo("en-ZA"))}</h6>
            </div>
        </div>
        <div class='pt-2'>
            <div class='d-flex justify-content-between mt-2'>
                <h5>Total</h5>
                <h5>{total.ToString("C", CultureInfo.GetCultureInfo("en-ZA"))}</h5>
            </div>
        </div>";
        }

    }
}
