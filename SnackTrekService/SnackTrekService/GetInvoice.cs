using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SnackTrekService
{
    public class GetInvoice
    {
        public int invoiceid;
        public DateTime invoicedate;
        public int userid;
        public String billingaddress;
        public decimal totalamount;
        public decimal discountamount;
        public decimal taxamount;
        public String paymentmethod;
        public DateTime paymentdate;
    }
}