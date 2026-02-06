using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models.ResultModels
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
