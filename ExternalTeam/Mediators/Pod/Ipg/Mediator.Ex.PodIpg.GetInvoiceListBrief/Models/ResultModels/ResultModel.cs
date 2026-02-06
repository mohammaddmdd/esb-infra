using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; } 
        
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }

}