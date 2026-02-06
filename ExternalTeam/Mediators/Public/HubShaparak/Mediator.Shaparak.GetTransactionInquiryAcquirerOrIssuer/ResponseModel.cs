using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class FailedResponseModel : IResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public static IResponseModel Set(Message model)
        {
            if (model == null)
                return null;
            return new FailedResponseModel
            {
                RsCode = model.RsCode,
                IsSuccess = model.RsCode == 1,
                Message = model.FaMessage
            };
        }
    }
}
