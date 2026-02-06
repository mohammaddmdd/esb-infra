using Mediator.Ex.TaxInvoice.Register.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models
{
    public class Response
    {
        [JsonProperty("invoiceId")]
        public string InvoiceId { get; set; }

        [JsonProperty("hasError", Required = Required.Always)]        
        public bool? HasError { get; set; }      

        [JsonProperty("itemsCount")]
        public long? ItemsCount { get; set; }

        [JsonProperty("totalInvoicePrice")]
        public long? TotalInvoicePrice { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("taxId")]
        public string TaxId { get; set; }

        [JsonProperty("irTaxId")]
        public string IrTaxId { get; set;}

        [JsonProperty("invoiceTime")]
        public string InvoiceTime { get; set; }

        [JsonProperty("invoiceSubject")]
        public long? InvoiceSubject { get; set; }

        [JsonProperty("invoicePattern")]
        public long? InvoicePattern { get; set; }

        [JsonProperty("inno")]
        public string Inno { get; set; }

        [JsonProperty("invoiceType")]
        public long? InvoiceType { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("details")]
        public List<ResponseDetail> Details { get; set; }

        [JsonProperty("taxInquiryResult")]
        public ResponseTaxInquiryResult TaxInquiryResult { get; set; }
    }   

    public class FailedResponse
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
