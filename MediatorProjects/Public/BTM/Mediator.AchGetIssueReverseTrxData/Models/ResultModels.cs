using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.AchGetIssueReverseTrxData.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        
        public int RsCode { get; set; }
        
        public string Message { get; set; }               
        
        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
            };
        }
    }
}
