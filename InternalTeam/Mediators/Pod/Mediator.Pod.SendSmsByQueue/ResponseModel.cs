using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pod.SendSmsByQueue
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class ResponseModel : IResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public static IResponseModel Set(Message message)
        {
            if (message == null)
                return null;
            return new ResponseModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }
}
