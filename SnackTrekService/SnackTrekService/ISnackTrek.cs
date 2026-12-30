using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SnackTrekService;

namespace Snack_trek_database
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ISnack_trek" in both code and config file together.
    [ServiceContract]
    public interface ISnack_trek
    {

        [OperationContract]
        RegistrationResult Register(String firstname,String lastname,String email,String profilepictureurl, String phonenumber,String addressline1,String addressline2,String city,String province,String postalcode,String dateofbirth,String gender,String userrole,String password);

        [OperationContract]
        GetUser Login(String email, String password); //BASIC LOGIN FUNCTION

        [OperationContract]
        GetUser GetUser(int UserID);

        [OperationContract]
        GetProduct GetProductn(string Productname);

        [OperationContract]
        GetProduct GetProdCategory(int cCategoryID); 

        [OperationContract]
        GetProduct GetProduct(int ProductID); //RETURNS A SPECIFIC PRODUCT FROM THE DATABASE

        [OperationContract]
        GetCart Get_Cart(int UserID);

        [OperationContract]
        GetCartItem Get_CartItem(int Product_Id);

        [OperationContract]
        bool AddProduct(String PName, String PDescription, decimal PPrice, int PStockQuantity, String PimgUrl, int PCategoryID, String PStatus, String PIngredients); //FOR ADDING ONE PRODUCT ON ADMIN SIDE

        [OperationContract]
        List<GetCategory> GetCategories();

        [OperationContract]
        List<GetProduct> GetProducts();

        [OperationContract]
        List<GetCart> GetAllCarts();

        [OperationContract]
        bool AddPayment(int orderid,String Cardname,int cardnumber,String date,int cvv, decimal amount, String status);

        [OperationContract]
        bool AddOrderItem(int orderid, int productid, int quantity, decimal price);

        [OperationContract]
        GetOrder GetOrder(int userid);

        [OperationContract]
        GetPayment GetPayment(int OrderID);

        [OperationContract]
        GetInvoice GetInvoice(int invoiceID);

        [OperationContract]
        bool AddOrder(int userid, decimal totalAmount);

        [OperationContract]
        List<GetCartItem> GetCartItems();

        [OperationContract]
        List<GetInvoice> GetInvoices();

        [OperationContract]

        bool AddReview(int UserID, String Username, String Useremail, int ProductID, String Comment, int Rating);


        [OperationContract]
        bool DeactivateCartItem(int ProductId);

        [OperationContract]
        bool ActivateCartItem(int ProductId);

        [OperationContract]
        List<String> Searchforproduct(String ProductName);

        [OperationContract]

        List<GetReview> GetReviews(int ProductID);

        [OperationContract]
        GetReview GetReview(int ProductID, int UserID);

        [OperationContract]
        bool UpdateQuantity(int ProductID,int Quantity);

        [OperationContract]
        bool AddCartItem(int cart_id, int product_id, int quantity);

        [OperationContract]
        bool CreateCart(int UserID);

        [OperationContract]
        bool CreateInvoice(int userid, string billingAddress, decimal totalamount, decimal taxamount, decimal discountamount, string paymentmethod, DateTime paymentdate);

        [OperationContract]

        bool EditProduct(int ProductID, String PName, String PDescription, decimal PPrice, int PStockQuantity, String PimgUrl, int PCategoryID, String PStatus, String PIngredients);


        [OperationContract]

        bool DeleteProduct(int ProductID);

        [OperationContract]

        bool EditReview(int UserID, String Username, String Useremail, int ProductID, String Comment, int Rating);



    }
}
