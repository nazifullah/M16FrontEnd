using System;
using System.Text.Json.Serialization;

namespace M16FrontEnd.Models
{
    public class M16Model
    {
        public string id { get; set; }
        public string applicationid { get; set; }
        public string invoicenumber { get; set; }
        public string organization { get; set; }
        public string fundtype { get; set; }
        public string chequenumber { get; set; }
        public string m16 { get; set; }
        public string location { get; set; }
        public string vendorName { get; set; }
        public string vendorAccountNumber { get; set; }
        public decimal totalamount { get; set; }
        public DateTime createvoucherdate { get; set; }
        public DateTime approveddate { get; set; }
        public DateTime released { get; set; }
        public DateTime chequedate { get; set; }
        public DateTime? chequeprintdate { get; set; }
    }
    //public class M16Model
    //{
    //    public string Id { get; set; }
    //    public string Applicationid { get; set; }
    //    public string Invoicenumber { get; set; }
    //    public string Organization { get; set; }
    //    public string Fundtype { get; set; }
    //    public string Chequenumber { get; set; }
    //    public string M16 { get; set; }
    //    public string Location { get; set; }
    //    public string VendorName { get; set; }
    //    public string VendorAccountNumber { get; set; }
    //    public decimal Totalamount { get; set; }
    //    public DateTime Createvoucherdate { get; set; }
    //    public DateTime Approveddate { get; set; }
    //    public DateTime Released { get; set; }
    //    public DateTime Chequedate { get; set; }
    //    public DateTime Chequeprintdate { get; set; }
    //}
    //public class M16Model
    //{
    //    //[JsonPropertyName("id")]
    //    //public string Id { get; set; }

    //    [JsonPropertyName("applicationid")]
    //    public string Applicationid { get; set; }

    //    [JsonPropertyName("invoicenumber")]
    //    public string InvoiceNumber { get; set; }

    //    [JsonPropertyName("organization")]
    //    public string Organization { get; set; }

    //    [JsonPropertyName("fundtype")]
    //    public string FundType { get; set; }

    //    [JsonPropertyName("chequenumber")]
    //    public string ChequeNumber { get; set; }

    //    [JsonPropertyName("m16")]
    //    public string M16 { get; set; }

    //    [JsonPropertyName("location")]
    //    public string Location { get; set; }

    //    [JsonPropertyName("vendorName")]
    //    public string VendorName { get; set; }

    //    [JsonPropertyName("vendorAccountNumber")]
    //    public string VendorAccountNumber { get; set; }

    //    [JsonPropertyName("totalamount")]
    //    public decimal TotalAmount { get; set; }

    //    [JsonPropertyName("createvoucherdate")]
    //    public DateTime CreateVoucherDate { get; set; }

    //    [JsonPropertyName("approveddate")]
    //    public DateTime ApprovedDate { get; set; }

    //    [JsonPropertyName("released")]
    //    public DateTime Released { get; set; }

    //    [JsonPropertyName("chequedate")]
    //    public DateTime ChequeDate { get; set; }

    //    [JsonPropertyName("chequeprintdate")]
    //    public DateTime ChequePrintDate { get; set; }
    //}
}

//namespace M16FrontEnd.Models
//{
//    public class M16Model
//    {
//        public string Id { get; set; }
//        public string applicationid { get; set; }
//        public string invoicenumber { get; set; }
//        public string organization { get; set; }
//        public string fundtype { get; set; }
//        public string chequenumber { get; set; }
//        public string m16 { get; set; }
//        public string location { get; set; }
//        public string vendorName { get; set; }
//        public string vendorAccountNumber { get; set; }
//        public decimal totalamount { get; set; }
//        public DateTime createvoucherdate { get; set; }
//        public DateTime approveddate { get; set; }
//        public DateTime released { get; set; }
//        public DateTime chequedate { get; set; }
//        public DateTime chequeprintdate { get; set; }
//    }
//}
