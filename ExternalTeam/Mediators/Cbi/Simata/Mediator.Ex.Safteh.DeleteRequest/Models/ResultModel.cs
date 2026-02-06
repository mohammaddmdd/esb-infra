using Mediator.Ex.Safteh.DeleteRequest.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.DeleteRequest.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message)
        {
            if (message == null) return null;
            return new Result 
            { 
                IsSuccess = message.RsCode==(int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message=message.FaMessage                
            };
        }
    }
}
