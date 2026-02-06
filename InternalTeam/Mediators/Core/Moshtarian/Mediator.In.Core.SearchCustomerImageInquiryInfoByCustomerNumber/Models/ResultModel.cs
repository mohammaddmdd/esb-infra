using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        internal static string Create(Message message, CustomerImageInquiryInfoVO response = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData =ResultDataModel.Set(response)
            }.ToJson();
        }
    }
}
