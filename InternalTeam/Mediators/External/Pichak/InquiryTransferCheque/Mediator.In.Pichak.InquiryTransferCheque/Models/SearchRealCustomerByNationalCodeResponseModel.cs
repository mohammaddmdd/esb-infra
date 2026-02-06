using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pichak.InquiryTransferCheque.Models
{
    internal class SearchRealCustomerByNationalCodeResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Create(Message message)
        {
            return new SearchRealCustomerByNationalCodeResponseModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage

            }.ToJson();
        }
    }
    public class ResultData
    {
        public string Shahab { get; set; }
    }
}
