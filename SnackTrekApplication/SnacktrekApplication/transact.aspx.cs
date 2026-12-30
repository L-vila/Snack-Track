using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class transact : System.Web.UI.Page
    {

        Snack_trekClient client = new Snack_trekClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                String DisplayAddress = "";
                if (Session["UserID"] != null)
                {
                    int userid = int.Parse(Session["UserID"].ToString());
                    ServiceReference1.GetUser user = client.GetUser(userid);

                    if(user!=null)
                    {
                        DisplayAddress += $"<p> <b>Order For</b> : {user.Name} {user.Surname} </p>";
                        DisplayAddress += $" <p><b>Address</b>   : {user.Province} , {user.City} , {user.Address1} , {user.Address2}</p>";
                        DisplayAddress += $"<br/>";

                        AddressViews.InnerHtml = DisplayAddress.ToString();
                    }

                    dynamic List = client.GetCartItems();
                    String DisplayItems = "";
                    foreach(ServiceReference1.GetCartItem m in List)
                    {
                        var cart = client.Get_Cart(userid);

                        if(cart!=null && m!=null && m.IsActive==true)
                        {
                            if(cart.id.Equals(m.cart_id))
                            {
                                ServiceReference1.GetProduct p = client.GetProduct(m.product_id);

                                if(p!=null)
                                {
                                    DisplayItems += $"<b>Name</b>: {p.name} <b>Price</b>: {p.price} <b>Category</b>: {p.category} : <b>Quantity</b>: {m.quantity}";
                                    DisplayItems += $"<br/>";

                                }
                               
                            }
                        }
                    }

                    DisplayItems += $"<br/>";
                    ItemsView.InnerHtml = DisplayItems.ToString();

                    String DisplayTotals = "";
                    if(Session["discount"]!=null&& Session["tax"]!=null&& Session["Subtotal"]!=null&& Session["Shipping"]!=null&& Session["Total"]!=null&& Session["NumberOfItems"]!=null)
                    {
                        DisplayTotals += $"<b>Number Of Items</b> : {Session["NumberOfItems"].ToString()}";
                        DisplayTotals += $"<br/>";
                        DisplayTotals += $"<b>Discount</b> : R{Math.Round(double.Parse(Session["discount"].ToString())):F2}";
                        DisplayTotals += $"<br/>";
                        DisplayTotals += $"<b>Tax</b> : R{Math.Round(double.Parse(Session["tax"].ToString())):F2}";
                        DisplayTotals += $"<br/>";
                        DisplayTotals += $"<b>SubTotal</b> : R{Math.Round(double.Parse(Session["Subtotal"].ToString())):F2}";
                        DisplayTotals += $"<br/>";
                        DisplayTotals += $"<b>Shipping</b> : R{Math.Round(double.Parse(Session["Shipping"].ToString())):F2}";
                        DisplayTotals += $"<br/>";
                        DisplayTotals += $"<b>Total</b> : R{Math.Round(double.Parse(Session["Total"].ToString())):F2}";

                        totalView.InnerHtml = DisplayTotals.ToString();
                    }


                }

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //Crreating The Order
            if (Session["UserID"] != null)
            {
                int userid = int.Parse(Session["UserID"].ToString());
                bool Ordersuccess = client.AddOrder(userid, decimal.Parse(Session["Total"].ToString()));

                if(Ordersuccess)
                {
                    var order = client.GetOrder(userid);
                    if(order!=null)
                    {

                        dynamic List = client.GetCartItems();
                        foreach (ServiceReference1.GetCartItem m in List)
                        {
                            var cart = client.Get_Cart(userid);

                            if (cart != null && m != null && m.IsActive == true)
                            {
                                if (cart.id.Equals(m.cart_id))
                                {
                                    ServiceReference1.GetProduct p = client.GetProduct(m.product_id);

                                    if (p != null)
                                    {
                                        bool ItemSuccess = client.AddOrderItem(order.orderid, p.id, m.quantity, p.price * m.quantity);
                                    }

                                }
                            }
                        }
                       
                    }
                   
                }

                String Cardname =cardname.Value;
                int CardNumber = int.Parse(cardnumber.Value);
                String Expdate = expdate.Value;
                int CVV = int.Parse(cvv.Value);
                var order1 = client.GetOrder(userid);

                if(order1!=null)
                {
                    bool Pay_Success = client.AddPayment(order1.orderid, Cardname, CardNumber, Expdate, CVV, decimal.Parse(Session["Total"].ToString()),"PAID");
                    if(Pay_Success)
                    {
                        var user = client.GetUser(userid);

                        if(user!=null)
                        {
                            var payment = client.GetPayment(order1.orderid);
                            bool sucess = client.CreateInvoice(userid, user.Province + " " + user.City + " " + user.Address1 + " " + user.Address2, decimal.Parse(Session["Total"].ToString()), decimal.Parse(Session["tax"].ToString()), decimal.Parse(Session["discount"].ToString()), "Card", payment.CreatedAt);
                           
                            
                            if(sucess)
                            {
                                Response.Redirect("order.aspx");
                            }
                                
                        }
                      
                    }
                }




            }

        }

    }
}