using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserType"] != null)
            {
                String type = Session["UserType"].ToString();

                if (type.Equals("Manager"))
                {
                    CartLink.Visible = false;
                    WishLink.Visible = false;
                    TrackLink.Visible = false;
                    InvoiceLink.Visible = false;

                }
                else if (type.Equals("Customer"))
                {
                    AddProductLink.Visible = false;

                }
                else
                {
                    AddProductLink.Visible = false;
                    CartLink.Visible = false;
                    TrackLink.Visible = false;
                    InvoiceLink.Visible = false;

                }
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {

            //Create an instance of the service
            var client = new Snack_trekClient();

            //Get Inputs from the user 
            String FirstName = txtName.Text; String LastName = txtSurname.Text; String Email = txtEmail.Text; String PhoneNumber = txtPhoneNumber.Text;
            String Address1 = txtAddress1.Text; String Address2 = txtAddress2.Text; String Province = ddlProvince.SelectedItem.Text;
            String City = txtCity.Text; String PostalCode = txtpostalcode.Text; String DOB = txtDOB.Text;
            String Gender = DropDownList1.SelectedItem.Text; String UserType = ddlRole.SelectedItem.Text;
            String Password = txtPassword.Text; String ConfirmedPassword = txtConfirmPass.Text;


            //Error Checking User Input

            if (!Password.Equals(ConfirmedPassword))
            {

                DisplayErrorMessage("Passwords Do Not Match");

            }
            else
            {
                //Get the from the service
                var response = client.Register(FirstName, LastName, Email, "url", PhoneNumber, Address1, Address2, City, Province,
                PostalCode, DOB, Gender, UserType, Password);


                if (response.Success != true)
                {
                    DisplayErrorMessage(response.Message);
                }
                else
                {


                    Response.Redirect("Login.aspx");

                }
            }

        }

        private void DisplayErrorMessage(string message)
        {
            string script = $"alert('{message}');";
            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
        }
    }
}