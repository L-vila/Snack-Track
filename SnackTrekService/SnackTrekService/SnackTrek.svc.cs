using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Net.Mail;
using HashPass;
using SnackTrekService;

namespace Snack_trek_database
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Snack_trek" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Snack-trek.svc or Snack-trek.svc.cs at the Solution Explorer and start debugging.
    public class Snack_trek : ISnack_trek
    {


        //CREATING AN INSTANCE OF THE DATABASE
        SnackTrekDataClassesDataContext _database = new SnackTrekDataClassesDataContext();

        public GetProduct GetProduct(int ProductID)
        {
            var prod = (from p in _database.Products where p.StockQuantity > 0 && p.Id.Equals(ProductID) select p).FirstOrDefault();

            if (prod != null)
            {
                GetProduct product = new GetProduct();
                product.id = prod.Id;
                product.category = prod.Category.Name;
                product.name = prod.Name;
                product.status = prod.ProductStatus;
                product.url = prod.ImageUrl;
                product.price = prod.Price;
                product.NumberOfReviews = int.Parse(prod.NumberOfReviews.ToString());
                product.ingredients = prod.Ingredients;
                product.description = prod.Description;
                product.quantity = prod.StockQuantity;


                return product;

            }
            else
            {
                return null;
            }
        }

        public GetCart Get_Cart(int UserID)
        {
            var cart = (from c in _database.Carts where c.Id.Equals(UserID) select c).FirstOrDefault();

            if(cart!=null)
            {
                GetCart CART = new GetCart();
                CART.id = cart.Id;
                CART.user_id = cart.User_ID;
                return CART;
            }
            else
            {
                return null;
            }
        }

        public GetCartItem Get_CartItem(int Product_Id)
        {
            var item = (from i in _database.CartItems where i.Product_Id.Equals(Product_Id) select i).FirstOrDefault();

            if(item!=null)
            {
                GetCartItem cartitem = new GetCartItem();
                cartitem.cart_id = item.Cart_Id;
                cartitem.product_id = item.Product_Id;
                cartitem.quantity = item.Quantity;
                cartitem.IsActive = item.IsActive;

                return cartitem;
            }
            else
            {
                return null;
            }
        }

        public bool UpdateQuantity(int ProductID, int Quantity)
        {
            var item = (from i in _database.CartItems where i.Product_Id.Equals(ProductID) select i).FirstOrDefault();

            if(item!=null)
            {
                item.Id = item.Id;
                item.Cart_Id = item.Cart_Id;
                item.Product_Id = item.Product_Id;
                item.Quantity = Quantity;
                item.CreatedAt = DateTime.Now;
                item.UpdatedAt = DateTime.Now;
                item.IsActive = item.IsActive;

                try
                {
                    _database.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return false;
                }

            }

            return false;

        }

        public GetOrder GetOrder(int userid)
        {
            var order = (from u in _database.Orders where u.User_Id.Equals(userid) select u).FirstOrDefault();

            if(order != null)
            {
                GetOrder objorder = new GetOrder();
                objorder.orderid = order.Id;
                objorder.userid = order.User_Id;
                objorder.totalamount = order.TotalAmount;
                objorder.status = order.Status;
                objorder.createdat = order.CreatedAt;
                return objorder;
            }

            return null;
        }

        public GetPayment GetPayment(int OrderID)
        {
            var payment = (from p in _database.Payments where p.Order_Id.Equals(OrderID) select p).FirstOrDefault();

            if(payment!=null)
            {
                GetPayment objpay = new GetPayment();
                objpay.orderid = payment.Order_Id;
                objpay.Amount = payment.Amount;
                objpay.paymentid = payment.Id;
                objpay.CreatedAt = payment.CreatedAt;

                return objpay;
            }

            return null;
        }

        public GetInvoice GetInvoice(int invoiceID)
        {
            var partialInvoice = (from p in _database.Invoices where p.InvoiceID.Equals(invoiceID) select p).FirstOrDefault();

            if(partialInvoice!=null)
            {
                GetInvoice objInvoice = new GetInvoice();

                objInvoice.invoiceid = partialInvoice.InvoiceID;
                objInvoice.invoicedate = partialInvoice.InvoiceDate;
                objInvoice.userid = partialInvoice.CustomerID;
                objInvoice.billingaddress = partialInvoice.BillingAddress;
                objInvoice.totalamount = partialInvoice.TotalAmount;
                objInvoice.taxamount = partialInvoice.TaxAmount;
                objInvoice.discountamount = (decimal)partialInvoice.DiscountAmount;
                objInvoice.paymentmethod = partialInvoice.PaymentMethod;
                objInvoice.paymentdate = (DateTime)partialInvoice.PaymentDate;

                return objInvoice;

            }

            return null;
        }

        public GetUser GetUser(int UserID)
        {
            var partialUser = (from u in _database.Users where u.Id.Equals(UserID) select u).FirstOrDefault();

            if(partialUser!=null)
            {
                GetUser objUser = new GetUser();
                objUser.Name = partialUser.FirstName;
                objUser.Surname = partialUser.LastName;
                objUser.Address1 = partialUser.AddressLine1;
                objUser.Address2 = partialUser.AddressLine2;
                objUser.City = partialUser.City;
                objUser.Email = partialUser.Email;
                objUser.Province = partialUser.Province;

                return objUser;
            }

            return null;
        }

        public bool DeactivateCartItem(int ProductId)
       {
            var item = (from i in _database.CartItems where i.Product_Id.Equals(ProductId) select i).FirstOrDefault();

            if(item!=null)
            {

                item.Id = item.Id;
                item.Cart_Id = item.Cart_Id;
                item.Product_Id = item.Product_Id;
                item.Quantity = item.Quantity;
                item.CreatedAt = DateTime.Now;
                item.UpdatedAt = DateTime.Now;
                item.IsActive = false;

                try
                {
                    _database.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return false;
                }

            }
          
           return false;
          
       }


        public bool ActivateCartItem(int ProductId)
        {
            var item = (from i in _database.CartItems where i.Product_Id.Equals(ProductId) select i).FirstOrDefault();

            if (item != null)
            {
                item.Id = item.Id;
                item.Cart_Id = item.Cart_Id;
                item.Product_Id = item.Product_Id;
                item.Quantity = item.Quantity;
                item.CreatedAt = DateTime.Now;
                item.UpdatedAt = DateTime.Now;
                item.IsActive = true;

                try
                {
                    _database.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return false;
                }

            }

            return false;

        }

        public List<GetCart> GetAllCarts()
        {
            dynamic carts = (from c in _database.Carts select c).DefaultIfEmpty();
            List<GetCart> ListCarts = new List<GetCart>();

            if(carts!=null)
            {
                foreach(Cart c in carts)
                {
                    GetCart cart = new GetCart();
                    cart.id = c.Id;
                    cart.user_id = c.User_ID;
                    ListCarts.Add(cart);
                }
            }
            else
            {
                return null;
            }

            return ListCarts;
        }

        public List<GetInvoice> GetInvoices()
        {
            dynamic invoices = (from i in _database.Invoices select i).DefaultIfEmpty();
            List<GetInvoice> ListInvoices = new List<GetInvoice>();

            if(invoices!=null)
            {
                foreach(Invoice i in invoices)
                {
                    GetInvoice objInvoice = new GetInvoice();

                    objInvoice.invoiceid = i.InvoiceID;
                    objInvoice.invoicedate = i.InvoiceDate;
                    objInvoice.userid = i.CustomerID;
                    objInvoice.billingaddress = i.BillingAddress;
                    objInvoice.totalamount = i.TotalAmount;
                    objInvoice.taxamount = i.TaxAmount;
                    objInvoice.discountamount = (decimal)i.DiscountAmount;
                    objInvoice.paymentmethod = i.PaymentMethod;
                    objInvoice.paymentdate = (DateTime)i.PaymentDate;

                    ListInvoices.Add(objInvoice);
                }
            }
            else
            {
                return null;
            }

            return ListInvoices;
        }

        public List<GetCartItem> GetCartItems()
        {
            dynamic cart_Items = (from c in _database.CartItems select c).DefaultIfEmpty();
            List<GetCartItem> ListItems = new List<GetCartItem>();

            if(cart_Items!=null)
            {
                foreach(CartItem ct in cart_Items)
                {
                    GetCartItem cartitem = new GetCartItem();

                    if(ct!=null)
                    {
                        cartitem.cart_id = ct.Cart_Id;
                        cartitem.product_id = ct.Product_Id;
                        cartitem.quantity = ct.Quantity;
                        cartitem.IsActive = ct.IsActive;
                        ListItems.Add(cartitem);
                    }
                   
                }
            }
            else
            {
                return null;
            }
            return ListItems;
        }

        public  List<GetProduct> GetProducts()
        {
            dynamic prod = (from p in _database.Products where p.StockQuantity > 0 select p).DefaultIfEmpty();
            List<GetProduct> ListProducts = new List<GetProduct>();

            if (prod != null)
            {

                foreach (Product p in prod)
                {

                    if(p!=null)
                    {
                        GetProduct product = new GetProduct();
                        product.id = p.Id;
                        product.category = p.Category.Name;
                        product.name = p.Name;
                        product.status = p.ProductStatus;
                        product.url = p.ImageUrl;
                        product.price = p.Price;
                        
                        if(p.IsActive==true)
                        {
                            product.IsActive = true;
                        }
                        else
                        {
                            product.IsActive = false;
                        }
                       
                        product.NumberOfReviews = int.Parse(p.NumberOfReviews.ToString());
                        ListProducts.Add(product);

                    }

                }
            }

            else
            {
                return null;
            }

            return ListProducts;

        }

        public GetUser Login(String email, String password)
        {

            String PwordHashed = Secrecy.HashPassword(password);
            var cus = (from c in _database.Users
                       where c.Email.Equals(email) && c.Password.Equals(PwordHashed)
                       select c).FirstOrDefault();


            

            if (cus != null)

            {   GetUser user = new GetUser()
                {
                      ID = cus.Id,
                      Name = cus.FirstName,
                      Surname = cus.LastName,
                      UserType = cus.UserRole,
                      Email = cus.Email

                };
            
                return user;
            }
            else
            {
               
                return null;
            }

        }

        public bool CreateInvoice(int userid, string billingAddress, decimal totalamount, decimal taxamount, decimal discountamount, string paymentmethod, DateTime paymentdate)
        {
            try
            {
                var invoice = new Invoice()
                { 
                    InvoiceDate = DateTime.Now,
                    CustomerID = userid,
                    BillingAddress = billingAddress,
                    TotalAmount = totalamount,
                    TaxAmount = taxamount,
                    DiscountAmount = discountamount,
                    PaymentMethod = paymentmethod,
                    PaymentDate = paymentdate
                
                };

                _database.Invoices.InsertOnSubmit(invoice);
                _database.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }


        public bool AddOrderItem(int orderid, int productid, int quantity, decimal price)
        {
            try
            {
                var orderitem = new OrderItem()
                { 
                    Order_Id = orderid,
                    Product_Id = productid,
                    Quantity = quantity,
                    Price = price,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                };

                _database.OrderItems.InsertOnSubmit(orderitem);
                _database.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool AddPayment(int orderid, String Cardname, int cardnumber, String date, int cvv, decimal amount, String status)
        {
            try
            {
                var payment = new Payment()
                {

                    Order_Id = orderid,
                    CardName = Cardname,
                    CardNumber = cardnumber,
                    ExpDate = date,
                    CVV = cvv,
                    Amount = amount,
                    Status = status,
                    CreatedAt = DateTime.Now,
                    UpdateAt = DateTime.Now,

                };

                _database.Payments.InsertOnSubmit(payment);
                _database.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool AddCartItem(int cart_id, int product_id, int quantity)
        {
            try
            {
                var item = new CartItem()
                {

                    Cart_Id = cart_id,
                    Product_Id = product_id,
                    Quantity = quantity,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsActive = true

                };

                _database.CartItems.InsertOnSubmit(item);
                _database.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool AddProduct(String PName, String PDescription, decimal PPrice, int PStockQuantity, String PimgUrl, int PCategoryID, String PStatus, String PIngredients)
        {
            try
            {
                var product = new Product()
                {
                    Name = PName,
                    Description = PDescription,
                    Price = PPrice,
                    StockQuantity = PStockQuantity,
                    ImageUrl = PimgUrl,
                    Category_Id = PCategoryID,
                    ProductStatus = PStatus,
                    Ingredients = PIngredients,
                    IsActive = true,
                    NumberOfReviews = 0

                };

                _database.Products.InsertOnSubmit(product);
                _database.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }
        public bool CreateCart(int UserID)
        {

            try
            {
                var cart = new Cart()
                { 
                
                    User_ID = UserID,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now

                };

                _database.Carts.InsertOnSubmit(cart);
                _database.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }

        }

        public RegistrationResult Register(String firstname, String lastname, String email, String profilepictureurl, String phonenumber, String addressline1, String addressline2, String city, String province, String postalcode, String dateofbirth, String gender, String userrole, String password)
        {
            //CREATING AN INSTANCE OF RegistrationResult IN ORDER TO HANDLE THE RESPONSE AFTER CLIENT ATTEMPTS TO REGISTER
            var Response = new RegistrationResult();

            //PERFORMING SOME VALIDATIONS
            if(string.IsNullOrWhiteSpace(firstname) || string.IsNullOrWhiteSpace(lastname) || string.IsNullOrWhiteSpace(email) ||string.IsNullOrWhiteSpace(phonenumber) || string.IsNullOrWhiteSpace(addressline1) || string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(province) || string.IsNullOrWhiteSpace(postalcode) || string.IsNullOrWhiteSpace(dateofbirth) || string.IsNullOrWhiteSpace(userrole) || string.IsNullOrWhiteSpace(password))
            {

                Response.Success = false; //THERE ARE EMPTY SPACES IN CLIENT ENTRY
                Response.Message =("All Fields Are Required To Register");
                return Response;

            }

            //CHECKIG IF ENTERED EMAIL IS IN CORRECT FORMAT
            try
            {
                //FUNCTION FOR CHECKING IF ENTERED EMAIL IS VALID - CREATED INSTACE TO COMPARE WITH CLIENT STRING
                var AddressToCheck = new MailAddress(email);
                if(AddressToCheck.Address!=email)
                {
                    Response.Success = false;
                    Response.Message = "Invalid email format.";
                    return Response;
                }

            }catch
            {
                //IN CASE SOME EXCEPTION OCCURS
                Response.Success = false;
                Response.Message = "Invalid email format.";
                return Response;
            }

            //CHECKING IF THE EMAIL PROVIDED ALREADY EXISTS
           var Customer = (from c in _database.Users
                            where c.Email.Equals(email)
                            select c).FirstOrDefault();

            if(Customer!=null)
            {
                Response.Success = false;
                Response.Message = "Email Already In Use";
                return Response;
            }
        

            //CHECKING THE DATE OF BIRTH FORMAT 
            DateTime ConvertedDateOfBirth;
            if(!DateTime.TryParse(dateofbirth,out ConvertedDateOfBirth))
            {
                Response.Success = false;
                Response.Message = "Date of birth is not in correct format.";
                return Response;
            }

            //CHECKING PASSWORD LENGTH AND ENSURING THERES PASSWORD STRENGTH -COMBINATION OF UPPER CASE AND LOWERCASE AND NUMBERS
            if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsDigit))
            {
                Response.Success = false;
                Response.Message = "Password must be at least 8 characters long, with at least one uppercase letter and one digit.";
                return Response;
            }

            //CREATING AN INSTANCE OF THE USER TABLE
            try
            {
                var NewUser = new User()
                {
                    FirstName = firstname,
                    LastName = lastname,
                    Email = email,
                    PhoneNumber = phonenumber,
                    AddressLine1 = addressline1,
                    AddressLine2 = addressline2,
                    City = city,
                    Province = province,
                    Gender = gender,
                    UserRole = userrole,
                    Password = Secrecy.HashPassword(password),
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now

                };

                _database.Users.InsertOnSubmit(NewUser);
                _database.SubmitChanges();

                //USER REGISTRATION HAS SUCCEEDED
                Response.Success = true;
                Response.Message = "User registered successfully.";
                return Response;
            }
            catch (Exception ex)
            {

                Response.Success = false;
                Response.Message = "User Registration Has Failed";
                ex.GetBaseException();
                return Response;
            }

        }

        public List<GetCategory> GetCategories()
        {
            dynamic categories = (from c in _database.Categories select c).DefaultIfEmpty();
            List<GetCategory> ListCategories = new List<GetCategory>();

            if(categories!=null)
            {
                foreach(Category c in categories)
                {
                    GetCategory gc = new GetCategory();
                    gc.id = c.Id;
                    gc.name = c.Name;
                    gc.url = c.ImageUrl;

                    ListCategories.Add(gc);
                }

            }
            else
            {
                return null;
            }

            return ListCategories;

        }

        public bool AddOrder(int userid, decimal totalAmount)
        {
            try
            {
                var order = new Order()
                { 
                    User_Id = userid,
                    TotalAmount = totalAmount,
                    Status = "Order Placed",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now

                };

                _database.Orders.InsertOnSubmit(order);
                _database.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool AddReview(int UserID, String Username, String Useremail, int ProductID, String comment, int rating)
        {

            try
            {
                //Create a new review
                var review = new Review()
                {
                    User_Id = UserID,
                    UserName = Username,
                    UserEmail = Useremail,
                    Product_Id = ProductID,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now

                };
                // Find the product by ProductID
                var product = _database.Products.FirstOrDefault(p => p.Id == ProductID);

                if (product != null)
                {
                    // Increment the number of reviews for the product
                    product.NumberOfReviews += 1;

                    // Save the updated product information
                    _database.SubmitChanges();
                }

                _database.Reviews.InsertOnSubmit(review);
                _database.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }



        }

        public List<GetReview> GetReviews(int ProductID)
        {
            //Get the reviews
            dynamic reviews = (from r in _database.Reviews
                               where r.Product_Id.Equals(ProductID)
                               select r).DefaultIfEmpty();



            if (reviews != null)
            {
                List<GetReview> getReviews = new List<GetReview>();
                //Add the reviews in the list
                foreach (Review r in reviews)
                {
                    if (r != null)
                    {
                        GetReview review = new GetReview()
                        {
                            Username = r.UserName,
                            UserEmail = r.UserEmail,
                            Comment = r.Comment,
                            Date = r.UpdatedAt.ToString(),
                            Rating = r.Rating
                        };

                        getReviews.Add(review);
                    }

                }


                return getReviews;
            }
            else
            {
                return null;
            }

        }

        public GetReview GetReview(int ProductID, int UserID)
        {
            //Get the review
            var rev = (from r in _database.Reviews
                       where r.Product_Id.Equals(ProductID) && r.User_Id.Equals(UserID)
                       select r).FirstOrDefault();




            if (rev != null)

            {
                GetReview review = new GetReview()
                {
                    Username = rev.UserName,
                    UserEmail = rev.UserEmail,
                    Comment = rev.Comment,
                    Date = rev.UpdatedAt.ToString(),
                    Rating = rev.Rating
                };

                return review;
            }
            else
            {

                return null;
            }

        }

        public bool EditProduct(int ProductID, string PName, string PDescription, decimal PPrice, int PStockQuantity, string PimgUrl, int PCategoryID, string PStatus, string PIngredients)
        {
            //Get the product

            var dbproduct = _database.Products.FirstOrDefault(p => p.Id == ProductID);

            if (dbproduct != null)
            {
                dbproduct.Name = PName;
                dbproduct.Category_Id = PCategoryID;
                dbproduct.Description = PDescription;
                dbproduct.ImageUrl = PimgUrl;
                dbproduct.Price = PPrice;
                dbproduct.StockQuantity = PStockQuantity;
                dbproduct.ProductStatus = PStatus;
                dbproduct.Ingredients = PIngredients;


                _database.SubmitChanges();
                return true;



            }
            else
            {
                return false;
            }


        }

        public bool DeleteProduct(int ProductID)
        {
            var dbproduct = _database.Products.FirstOrDefault(p => p.Id == ProductID);

            if (dbproduct != null)
            {
                dbproduct.IsActive = false;
                _database.SubmitChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool EditReview(int UserID, string Username, string Useremail, int ProductID, string Comment, int Rating)
        {


            var rev = (from r in _database.Reviews
                       where r.Product_Id.Equals(ProductID) && r.User_Id.Equals(UserID)
                       select r).FirstOrDefault();

            if (rev != null)
            {

                rev.User_Id = UserID;
                rev.UserName = Username;
                rev.UserEmail = Useremail;
                rev.Product_Id = ProductID;
                rev.Rating = Rating;
                rev.Comment = Comment;
                rev.UpdatedAt = DateTime.Now;

                _database.SubmitChanges();

                return true;


            }
            else
            {
                return false;
            }
        }

        public GetProduct GetProductn(string Productname)
        {

            var prod = (from p in _database.Products where p.StockQuantity > 0 && p.Name.Equals(Productname) select p).FirstOrDefault();

            if (prod != null)
            {
                GetProduct product = new GetProduct();
                product.id = prod.Id;
                product.category = prod.Category.Name;
                product.name = prod.Name;
                product.status = prod.ProductStatus;
                product.url = prod.ImageUrl;
                product.price = prod.Price;
                product.categoryid = prod.Category_Id;
                product.NumberOfReviews = int.Parse(prod.NumberOfReviews.ToString());

                product.description = prod.Description;
                return product;

            }
            else
            {
                return null;
            }
        }

        public GetProduct GetProdCategory(int cCategoryID)
        {
            var Cat = (from p in _database.Products where p.Category_Id.Equals(cCategoryID) select p).FirstOrDefault();

            if (Cat != null)
            {
                GetProduct prodcat = new GetProduct();
                prodcat.id = Cat.Id;
                prodcat.category = Cat.Category.Name;
                prodcat.name = Cat.Name;
                prodcat.status = Cat.ProductStatus;
                prodcat.url = Cat.ImageUrl;
                prodcat.price = Cat.Price;
                prodcat.categoryid = Cat.Category_Id;
                prodcat.NumberOfReviews = int.Parse(Cat.NumberOfReviews.ToString());

                prodcat.description = Cat.Description;


                return prodcat;

            }
            else
            {
                return null;
            }
        }

        public List<String> Searchforproduct(String ProductName)
        {

            try
            {

                dynamic prod = (from p in _database.Products where p.StockQuantity > 0 select p).DefaultIfEmpty();
                List<GetProduct> ListProducts = new List<GetProduct>();
                var keyword = ProductName;

                if (prod != null)
                {

                    foreach (Product p in prod)
                    {

                        GetProduct product = new GetProduct();
                        product.id = p.Id;
                        product.category = p.Category.Name;
                        product.name = p.Name;
                        product.status = p.ProductStatus;
                        product.url = p.ImageUrl;
                        product.price = p.Price;
                        product.NumberOfReviews = int.Parse(p.NumberOfReviews.ToString());
                        ListProducts.Add(product);

                    }
                    if (!string.IsNullOrEmpty(keyword))

                    {
                        var filteredProducts = ListProducts.Where(p => !string.IsNullOrEmpty(p.name) && p.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).Select(p => p.name).ToList();


                        return filteredProducts;
                    }
                    else
                    {

                        return new List<string>(); // return empty list
                    }

                }

                else
                {
                    return new List<string>(); // return empty list
                }
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return new List<string>();  // return empty list 
            }

        }
    }
}
