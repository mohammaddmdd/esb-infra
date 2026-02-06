using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.DeadCustomerDepositInfo.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message, DeadCustomerDepositInfoResponseModel deadCustomerDepositInfoResponseModel, BatchInquiryCardTransactionResponseModel batchInquiryCardTransactionResponseModel)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(deadCustomerDepositInfoResponseModel, batchInquiryCardTransactionResponseModel)
            }.ToJson();
        }
    }
}
