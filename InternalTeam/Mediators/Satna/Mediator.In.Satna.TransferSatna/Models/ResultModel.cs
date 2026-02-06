using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Satna.TransferSatna.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public long? Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationDepNum { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }


        public static string Set(NewSatnaResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModels.IsSuccess,
                Message = responseModels.Message,
                RsCode = responseModels.RsCode,

                Amount = responseModels.ResultData?.Amount,
                RecieverName = responseModels.ResultData?.RecieverName,
                RecieverLastName = responseModels.ResultData?.RecieverLastName,
                DestinationDepNum = responseModels.ResultData?.DestinationDepNum,
                UserReferenceNumber = responseModels.ResultData?.UserReferenceNumber,
                TransactionDate = responseModels.ResultData?.TransactionDate,
                TransactionId = responseModels.ResultData?.TransactionId,
                TransactionCode = responseModels.ResultData?.TransactionCode,
            }.ToJson();
        }
    }
}
