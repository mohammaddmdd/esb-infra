using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResponseMessage
    {
        [JsonProperty("taxInquiryMessageId")]
        public ResponseTaxInquiryMessageId TaxInquiryMessageId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("taxInquiryResult")]
        public string TaxInquiryResult { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class ResultMessage
    {        
        public ResultTaxInquiryMessageId TaxInquiryMessageId { get; set; }
     
        public string Type { get; set; }

        public string Message { get; set; }

        public string TaxInquiryResult { get; set; }

        public string Code { get; set; }

        public static ResultMessage Set(ResponseMessage model)
        {
            if(model is null) return null;

            return new ResultMessage
            {
                Code = model.Code,
                Message = model.Message,
                TaxInquiryMessageId = ResultTaxInquiryMessageId.Set(model.TaxInquiryMessageId),
                Type = model.Type,
                TaxInquiryResult = model.TaxInquiryResult
            };
        }
    }
}
