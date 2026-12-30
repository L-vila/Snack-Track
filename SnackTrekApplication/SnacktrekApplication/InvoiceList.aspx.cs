using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class InvoiceList : System.Web.UI.Page
    {

        Snack_trekClient client = new Snack_trekClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                dynamic InvoiceList = client.GetInvoices();
                String Display = "";
                if(InvoiceList!=null)
                {
                    foreach(ServiceReference1.GetInvoice inv in InvoiceList)
                    {
                        if (Session["UserID"] != null)
                        {
                            int userid = int.Parse(Session["UserID"].ToString());

                            if (inv.userid.Equals(userid))
                            {
                               
                                Display += $"<tr>";
                                Display += $"<td> {inv.invoiceid} </td>";
                                Display += $"<td> {inv.invoicedate} </td>";
                                Display += $"<td> R{inv.totalamount} </td>";
                                Display += $"<td> Credit Card </td>";
                                Display += $" <td><a href='InvoiceDetails.aspx?InvoiceID={inv.invoiceid}'> View Details </a></td>";
                                Display += $"</tr>";

                            }
                        }
                           
                    }


                    InvoiceView.InnerHtml = Display.ToString();
                }
            }        
        }
    }
}