using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.EnableCard.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        
        public static string CreateResult(Message message)
        {
            var result = new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };

            return result.ToJson();
        }
    }
}
