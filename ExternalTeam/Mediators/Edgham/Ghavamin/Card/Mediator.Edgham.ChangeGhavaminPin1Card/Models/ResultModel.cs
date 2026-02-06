using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Edgham.ChangeGhavaminPin1Card.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }        

        public static Result Set(Message message)
        {            
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message =  message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
