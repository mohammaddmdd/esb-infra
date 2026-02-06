using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }        

        public static Result Create(Message message)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,                
            };
        }       
    }
}
