using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class DeleteProduct : System.Web.UI.Page
    {
        Snack_trekClient sc = new Snack_trekClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["productID"] != null)
            {
                int id = Convert.ToInt32(Request.QueryString["productID"].ToString());
                GetProduct product = sc.GetProduct(id);

                txtName.Text = product.name;
            }
            else
            {
                Response.Redirect("Home.aspx");
            }



        }

        protected void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] != null && Session["UserType"].ToString().Equals("Manager"))
            {
                int id = Convert.ToInt32(Request.QueryString["productID"].ToString());

                bool result = sc.DeleteProduct(id);

                if (result)
                {

                    Response.Redirect("Home.aspx");

                }
                else
                {
                    DisplayErrorMessage("Please try again");
                }



            }
            else
            {

                Response.Redirect("Login.aspx");
            }


        }

        private void DisplayErrorMessage(string message)
        {
            string script = $"alert('{message}');";
            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
        }
    }
}