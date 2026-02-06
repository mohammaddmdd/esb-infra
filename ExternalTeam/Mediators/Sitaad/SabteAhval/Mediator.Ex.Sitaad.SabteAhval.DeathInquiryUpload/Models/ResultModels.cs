using Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }
        
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,                
            };
        }
    }
}
