using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
 

namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public class CompleteSettlementResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        
    }

    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultSettlement Result { get; set; }

        
    }

    public class ResultSettlement
    {
        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string ReferenceId { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationToolId { get; set; }

        public long? SettlementId { get; set; }

        public long? DocumentItemId { get; set; }

        public string ReturnDepositNumber { get; set; }
    }
}
