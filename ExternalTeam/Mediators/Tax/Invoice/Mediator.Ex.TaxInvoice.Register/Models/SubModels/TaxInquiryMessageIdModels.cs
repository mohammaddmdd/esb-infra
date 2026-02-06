using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResponseTaxInquiryMessageId
    {
        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class ResultTaxInquiryMessageId
    {     
        public string ReferenceNumber { get; set; }
     
        public string Code { get; set; }

        public static ResultTaxInquiryMessageId Set (ResponseTaxInquiryMessageId model)
        {
            if (model is null) return null;

            return new ResultTaxInquiryMessageId { ReferenceNumber = model.ReferenceNumber,Code=model.Code};
        }
    }
}
