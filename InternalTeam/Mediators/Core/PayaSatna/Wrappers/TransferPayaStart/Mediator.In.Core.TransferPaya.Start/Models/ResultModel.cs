 
using ServiceBus.ApiGateway.Core.Business.Mediator;
 

namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public decimal? Amount { get; set; }
        public string RecieverFullNam { get; set; }
        public string DestinationIban { get; set; }
        public string Description { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }

        public static string CreateSuccessResult(CompleteSettlementResponseModel result)
        {
            return new ResultModel()
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                RsCode = result.RsCode,
                TransactionId = result.ResultData?.Result?.TransactionId,
                TransactionDate = result.ResultData?.Result?.TransactionDate,
                Amount = result.ResultData?.Result?.Amount,
                RecieverFullNam = result.ResultData?.Result?.RecieverName,
                DestinationIban = result.ResultData?.Result?.DestinationToolId,
                Description = result.ResultData?.Result?.Description,
                EndToEndId = result.ResultData?.Result?.ReferenceId
            }.ToJson();
        }

        public static string CreateUnsuccessResult(CompleteSettlementResponseModel result)
        {
            return new   {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                RsCode = result.RsCode,
            }.ToJson();
        }
    }
}
