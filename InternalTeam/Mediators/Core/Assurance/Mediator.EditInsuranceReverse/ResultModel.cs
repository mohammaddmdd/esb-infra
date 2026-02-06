using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.EditInsuranceReverse
{
    public interface IResult
    {
         string Message { get; set; }
        int RsCode { get; set; }        
    }

    public class FailedResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }        

        public static IResult Set(Message modelMessage)
        {
            return new SuccessResult
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1
            };
        }
    }

    public class SuccessResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }

        public static IResult Set(Message modelMessage, string transactionCode)
        {
            return new SuccessResult
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                TransactionCode = transactionCode
            };
        }
    }
}
