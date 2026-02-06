using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IranNara.InvalidateBlankChequesOfBranch
{
    public interface IResultModel
    {

    }
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static ResultModel Set(Message message)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }
}
