
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Models
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
    }

    public class Result : IResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static IResponseModel Set(Message message)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }
}
