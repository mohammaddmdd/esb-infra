using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result.Models
{
    public class PromissoryPublishFinalizeInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public SaftehResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class TransferSatnaRequestInputRequest
    {
        public string TransactionId { get; set; }
        
        public string TransactionDate { get; set; }

        public string TransactionCode { get; set; }

        public long? Amount { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationDepNum { get; set; }

        public string UserReferenceNumber { get; set; }
    }
}
