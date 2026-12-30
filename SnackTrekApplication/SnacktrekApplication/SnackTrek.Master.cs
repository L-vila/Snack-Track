using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class SnackTrek : System.Web.UI.MasterPage
    {
        Snack_trekClient client = new Snack_trekClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                if(productNameInput!=null)
                {
                    string productName = productNameInput.Value.Trim();
                    Searchforproduct(productName);
                }
               
            }


           
                if (Session["UserType"] == null)
                {
                    Session["UserType"] = "User";
                }
            
          

            if (Session["UserType"]!=null)
            {
                String type = Session["UserType"].ToString();

                if(type.Equals("Manager"))
                {
                    if(CartLink!=null && WishLink!=null && TrackLink!=null && InvoiceLink!=null)
                    {
                        if (CartLink != null)
                        {
                            CartLink.Visible = false;
                        }

                        if (WishLink != null)
                        {
                            WishLink.Visible = false;
                        }

                        if (TrackLink != null)
                        {
                            TrackLink.Visible = false;
                        }

                        if (InvoiceLink != null)
                        {
                            InvoiceLink.Visible = false;
                        }

                        if(linkForwish!=null)
                        {
                            linkForwish.Visible = false;
                        }

                        if(linkForCart!=null)
                        {
                            linkForCart.Visible = false;
                        }
                    }
                  
                    
                }
                else if(type.Equals("Customer"))
                {
                    if(AddProductLink!=null)
                    {
                        AddProductLink.Visible = false;
                       
                    }

                    if (ReportLink!=null)
                    {
                        ReportLink.Visible = false;
                    }
                  

                }
                else if(type.Equals("User"))
                {
                    if (AddProductLink != null)
                    {
                        AddProductLink.Visible = false;
                    }

                    if (CartLink != null)
                    {
                        CartLink.Visible = false;
                    }

                    if (TrackLink != null)
                    {
                        TrackLink.Visible = false;
                    }

                    if (InvoiceLink != null)
                    {
                        InvoiceLink.Visible = false;
                    }

                    if (linkForCart != null)
                    {
                        linkForCart.Visible = false;
                    }

                    if (ReportLink != null)
                    {
                        ReportLink.Visible = false;
                    }

                }
            }
        }

        protected void Searchforproduct(String keyword)
        {


            using (var client = new Snack_trekClient())
            {
                try
                {
                    // Call the search method, which returns a string array
                    string[] resultsArray = client.Searchforproduct(keyword);

                    // Convert the array to a List<string>
                    List<string> results = resultsArray.ToList();


                    // Bind the results to the repeater
                    ProductRepeater.DataSource = results;
                    ProductRepeater.DataBind();
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                }
            }
        }
    }
}