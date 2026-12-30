using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SnacktrekApplication.ServiceReference1;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using Image = iText.Layout.Element.Image;

namespace SnacktrekApplication
{
    public partial class InvoiceDetails : System.Web.UI.Page
    {
        Snack_trekClient client = new Snack_trekClient();

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("InvoiceList.aspx");
        }

        protected void Print_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["InvoiceID"] != null)
            {
                int invID = int.Parse(Request.QueryString["InvoiceID"].ToString());
                var invoice = client.GetInvoice(invID);

                if (invoice != null)
                {
                    using (MemoryStream stream = new MemoryStream())
                    {
                        PdfWriter writer = new PdfWriter(stream);
                        using (PdfDocument pdfDoc = new PdfDocument(writer))
                        {
                            Document document = new Document(pdfDoc);
 
                            string logoPath = Server.MapPath("~/images/logo.jpg");  
                            Image logo = new Image(ImageDataFactory.Create(logoPath)).SetWidth(100).SetHeight(50);
                            document.Add(logo.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER));
 
                            Paragraph title = new Paragraph("Invoice Details")
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFontSize(24)
                                .SetBold()
                                .SetMarginBottom(20);
                            document.Add(title);

                            float[] columnWidths = { 1, 4 };
                            iText.Layout.Element.Table table = new iText.Layout.Element.Table(columnWidths)
                                .SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100))
                                .SetMarginBottom(20);
 
                            table.AddHeaderCell(new Cell().Add(new Paragraph("Field").SetBold()).SetBackgroundColor(new iText.Kernel.Colors.DeviceRgb(204, 204, 204)));
                            table.AddHeaderCell(new Cell().Add(new Paragraph("Value").SetBold()).SetBackgroundColor(new iText.Kernel.Colors.DeviceRgb(204, 204, 204)));
 
                            table.AddCell("Invoice ID:");
                            table.AddCell(invoice.invoiceid.ToString());

                            table.AddCell("Invoice Date:");
                            table.AddCell(invoice.invoicedate.ToString("yyyy-MM-dd"));

                            table.AddCell("Customer ID:");
                            table.AddCell(invoice.userid.ToString());

                            table.AddCell("Billing Address:");
                            table.AddCell(invoice.billingaddress);

                            table.AddCell("Total Amount:");
                            table.AddCell($"R{invoice.totalamount:F2}");

                            table.AddCell("Tax Amount:");
                            table.AddCell($"R{invoice.taxamount:F2}");

                            table.AddCell("Discount Amount:");
                            table.AddCell($"R{invoice.discountamount:F2}");

                            table.AddCell("Payment Method:");
                            table.AddCell(invoice.paymentmethod ?? "N/A");

                            table.AddCell("Payment Date:");
                            table.AddCell(invoice.paymentdate.ToString("yyyy-MM-dd"));
 
                            document.Add(table);
 
                            Paragraph footer = new Paragraph("Thank you for your business!")
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetMarginTop(30)
                                .SetFontSize(12);
                            document.Add(footer);

                            document.Close();
                        }
  
                        Response.ContentType = "application/pdf";
                        Response.AddHeader("Content-Disposition", "attachment; filename=Invoice_" + invID + ".pdf");
                        Response.BinaryWrite(stream.ToArray());
                        Response.End();
                    }
                }
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if(Request.QueryString["InvoiceID"]!=null)
            {
                int invID = int.Parse(Request.QueryString["InvoiceID"].ToString());
                var invoice = client.GetInvoice(invID);

                if(invoice!=null)
                {
                    invView.InnerHtml = $@" <tr>
                        <th>Invoice ID</th>
                        <td>{invoice.invoiceid}</td>
                    </tr>
                   
                    <tr>
                        <th>Invoice Date</th>
                        <td>{invoice.invoicedate}</td>
                    </tr>
                    <tr>
                        <th>Customer ID</th>
                        <td>{invoice.userid}</td>
                    </tr>
                    <tr>
                        <th>Billing Address</th>
                        <td>{invoice.billingaddress}</td>
                    </tr>
                    <tr>
                        <th>Total Amount</th>
                        <td>R{invoice.totalamount}</td>
                    </tr>
                    <tr>
                        <th>Tax Amount</th>
                        <td>R{invoice.taxamount}</td>
                    </tr>
                    <tr>
                        <th>Discount Amount</th>
                        <td>R{invoice.discountamount}</td>
                    </tr>
                    <tr>
                        <th>Payment Method</th>
                        <td>Credit Card</td>
                    </tr>
                    <tr>
                        <th>Payment Date</th>
                        <td>{invoice.paymentdate}</td>
                    </tr>";
                }
            }
        }
    }
}