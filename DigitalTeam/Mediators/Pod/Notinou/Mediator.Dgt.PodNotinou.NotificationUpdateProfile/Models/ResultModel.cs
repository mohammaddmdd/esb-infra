using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,              
            };
        }
    }
}
