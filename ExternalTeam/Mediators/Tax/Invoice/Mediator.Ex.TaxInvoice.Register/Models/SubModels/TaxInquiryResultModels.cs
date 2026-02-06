using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResponseTaxInquiryResult
    {
        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("invoice")]
        public string Invoice { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("messages")]
        public List<ResponseMessage> Messages { get; set; }
    }

    public class ResultTaxInquiryResult
    {        
        public string ReferenceNumber { get; set; }
     
        public string Invoice { get; set; }

        public string Content { get; set; }

        public string Status { get; set; }

        public List<ResultMessage> Messages { get; set; }

        public static ResultTaxInquiryResult Set(ResponseTaxInquiryResult model)
        {
            if (model is null) return null;

            return new ResultTaxInquiryResult
            {
                ReferenceNumber = model.ReferenceNumber,
                Content= model.Content,
                Invoice = model.Invoice,
                Status = model.Status,
                Messages = model.Messages?.Select(ResultMessage.Set).ToList()               
            };
        }
    }
}
