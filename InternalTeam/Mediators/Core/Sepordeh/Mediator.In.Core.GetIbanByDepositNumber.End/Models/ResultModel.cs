using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.GetIbanByDepositNumber.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Iban { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, PodResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                Iban = responseModel?.ResultData?.PodAccount?.Sheba,
            }.ToJson();
        }
    }
}

