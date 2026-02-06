using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.ValidateGetPayaTransferListRequest
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }


        public string FromDate { get; set; }


        public string ToDate { get; set; }

        public string DepositNumber { get; set; }

        public int? FirstResult { get; set; }

        public int? AmountFrom { get; set; }

        public int? AmountTo { get; set; }

        public string TransactionNumber { get; set; }

        public string Status { get; set; }
        public string FromTransactionDate { get; set; } = "";
        public string ToTransactionDate { get; set; } = "";
        public string DestinationIban { get; set; } = "";
    }
}
