using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class AddProduct : System.Web.UI.Page
    {

        Snack_trekClient sc = new Snack_trekClient();


        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void BtnAddProduct_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] != null && Session["UserType"].ToString().Equals("Manager"))
            {  //Get product from the manager
                String Pname = txtName.Text; String PDecsription = txtDescription.Text; int Price = int.Parse(txtPrice.Text);
                int Squantity = int.Parse(txtStockQuantity.Text); String imageurl = txtImageUrl.Text; int category = int.Parse(ddlCategory.SelectedValue);
                String Status = ddlStatus.SelectedItem.Text; String Ingredients = txtIngredients.Text;


                bool success = sc.AddProduct(Pname, PDecsription, Price, Squantity, imageurl, category, Status, Ingredients);

                if (success)
                {
                    DisplayErrorMessage("Product added succesfully");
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