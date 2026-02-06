using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.RevokeLoan.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public static string Set(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode==1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }
    }
}
