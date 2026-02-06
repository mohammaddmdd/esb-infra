using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResponseDetail
    {
        [JsonProperty("syncDetail")]
        public string SyncDetail { get; set; }

        [JsonProperty("invoiceId")]
        public string InvoiceId { get; set; }

        [JsonProperty("isError")]
        public bool? IsError { get; set; }

        [JsonProperty("invoicePart")]
        public string InvoicePart { get; set; }

        [JsonProperty("invoicePartId")]
        public string InvoicePartId { get; set; }

        [JsonProperty("invoicePartIndex")]
        public long? InvoicePartIndex { get; set; }

        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
    }

    public class ResultDetail
    {
        public string SyncDetail { get; set; }
        
        public string InvoiceId { get; set; }

        public bool? IsError { get; set; }
        
        public string InvoicePart { get; set; }

        public string InvoicePartId { get; set; }

        public long? InvoicePartIndex { get; set; }

        public string Field { get; set; }

        public string Message { get; set; }

        public long? ErrorCode { get; set; }

        public static ResultDetail Set(ResponseDetail model)
        {
            if (model is null) return null;

            return new ResultDetail
            {
                ErrorCode= model.ErrorCode,
                Field= model.Field,
                InvoiceId= model.InvoiceId,
                InvoicePart= model.InvoicePart,
                InvoicePartId= model.InvoicePartId,
                InvoicePartIndex= model.InvoicePartIndex,
                IsError= model.IsError,
                Message= model.Message,
                SyncDetail = model.SyncDetail
            };
        }
    }
}
