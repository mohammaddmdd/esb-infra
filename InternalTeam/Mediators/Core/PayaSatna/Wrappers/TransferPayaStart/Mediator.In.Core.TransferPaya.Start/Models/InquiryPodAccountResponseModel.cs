using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public class InquiryPodAccountResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        public class ResultDataModel
        {
            public ResultPodAccount PodAccount { get; set; }
        }
        public class ResultPodAccount
        {
            public string Sheba { get; set; }
        }
        public static string Create(InquiryPodAccountResponseModel responseModel)
        {
            return new InquiryPodAccountResponseModel
            {
                RsCode = responseModel.RsCode,
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message
            }.ToSafeJson();
        }
    }
}
