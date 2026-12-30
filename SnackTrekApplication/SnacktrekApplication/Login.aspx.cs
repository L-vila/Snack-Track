using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;

namespace SnacktrekApplication
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {



            // Create an instance of the service client
            var client = new Snack_trekClient();

            // Get user input from the form
            string email = EmailTextBox.Text;
            string password = PasswordText.Text;

            GetUser user = client.Login(email, password);
            // Handling the result
            if (user != null)
            {
                // Registration succeeded
                Session["UserID"] = user.ID;
                Session["UserType"] = user.UserType;

                Response.Redirect("Home.aspx");
            }
            else
            {
                DisplayErrorMessage("Invalid Username or Password");
            }

        }

        private void DisplayErrorMessage(string message)
        {
            string script = $"alert('{message}');";
            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
        }
    }
}