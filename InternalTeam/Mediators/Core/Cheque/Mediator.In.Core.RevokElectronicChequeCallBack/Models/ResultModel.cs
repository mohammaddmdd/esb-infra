using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.In.Core.RevokElectronicChequeCallBack.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static ResultModel Create(Message message)
        {
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage
            }; 
        }
        //[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        //public ResultDataModel ResultData { get; set; }
    }
}
