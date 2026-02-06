using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.SelfCallCompleteSettlement.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }

    public class SuccessResultModel : ResultModel
    {
        public long? Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationDepNum { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }

        public static string Create(Message message, ResponseModel responseModel)
        {
            if (responseModel is null || responseModel.ResultData is null || responseModel.ResultData.Result is null)
            {
                return new ResultModel
                {
                    IsSuccess = message.RsCode == 1,
                    Message = message.FaMessage,
                    RsCode = message.RsCode
                }.ToJson();
            }

            return new SuccessResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                Amount = responseModel.ResultData.Result.Amount,
                RecieverName = responseModel.ResultData.Result.RecieverName,
                RecieverLastName = responseModel.ResultData.Result.RecieverLastName,
                DestinationDepNum = responseModel.ResultData.Result.DestinationToolId,
                UserReferenceNumber = responseModel.ResultData.Result.ReferenceId,
                TransactionDate = responseModel.ResultData.Result.TransactionDate,
                TransactionId = responseModel.ResultData.Result.TransactionId
            }.ToJson();
        }
    }
}