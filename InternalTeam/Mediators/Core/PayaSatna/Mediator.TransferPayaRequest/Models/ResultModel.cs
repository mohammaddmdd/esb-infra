using Mediator.TransferPayaRequest.Share;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.TransferPayaRequest.Models
{
   
    public class SuccessResultModel 
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public long? Amount { get; set; }
        public string RecieverFullName { get; set; }
        public string DestinationIban { get; set; }
        public string Description { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }

        public static SuccessResultModel Create(ACHCreditTransferRegistrationVO result, Message message, DispatcherMessage dispatcherMessage )
        {
            return new SuccessResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                Amount = result.cts.CTRequestReturnResult.amount,
                RecieverFullName = result.cts.CTRequestReturnResult.receiverFullName,
                DestinationIban = result.cts.CTRequestReturnResult.destinationIBAN,
                Description = result.cts.CTRequestReturnResult.transferDescription,
                TransactionDate = result.cts.CTRequestReturnResult.dueDate.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                TransactionId = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.TransactionId),
                EndToEndId = result.cts.CTRequestReturnResult.endToEndId.ToString(),
                TransactionCode = result.transactionCode

            }; 
        }

    }
    public class FailedResultModel 
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }


        public static FailedResultModel Create( Message message,bool isSuccess, string transactionCode,string transactionDate = null)
        {
            return new FailedResultModel()
            {
                IsSuccess = isSuccess,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                TransactionCode = transactionCode,
                TransactionDate = transactionDate,

            }; 
        }
    }
}
