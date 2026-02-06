
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.PodChat.SendMessage.Proxy.Models
{
    public class ResultEsbNotifStatusInquiry
    {
        public ResultDataEsb ResultData { get; set; }
    }

    public class ResultDataEsb
    {
        public bool IsActiveSms { get; set; }

        public bool IsActiveNotif { get; set; }
    }

    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public static Result Set(Message message)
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
