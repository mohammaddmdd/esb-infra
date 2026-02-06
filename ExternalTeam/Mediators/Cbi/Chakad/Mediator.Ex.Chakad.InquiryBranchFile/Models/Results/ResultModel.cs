using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Chakad.InquiryBranchFile.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;
using System;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Results
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }


        internal static Result CreateSuccess(Response successResponse, Message message, string traceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.Create(traceId, successResponse)
                
            };
        }
        internal static Result CreateUnsuccess(Message message, string traceId, List<ErrorItem> errorItems)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnsuccessResultData.Create(traceId),
                ErrorList = errorItems
            };
        }
    }
}
