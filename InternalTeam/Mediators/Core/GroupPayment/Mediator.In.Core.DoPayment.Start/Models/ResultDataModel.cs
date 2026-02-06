using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.DoPayment.Start.Models
{
    public class ResultDataModel
    {
        [JsonProperty("CustomerNumber")]
        public string CustomerNumber { get; set; }
       
        [JsonProperty("SourceDeposit")]
        public string SourceDeposit { get; set; }
       
        [JsonProperty("RefundDeposit")]
        public string RefundDeposit { get; set; }
       
        [JsonProperty("ProgressState")]
        public ProgressState ProgressState { get; set; }
       
        [JsonProperty("TransactionStatus")]
        public TransactionState TransactionStatus { get; set; }
        
        [JsonProperty("SourceDepositCommission")]
        public string SourceDepositCommission { get; set; }
        
        [JsonProperty("DiscountPercent")]
        public string DiscountPercent { get; set; }
        [JsonProperty("Billnumber")]
        public string Billnumber { get; set; }
        [JsonProperty("Description")]
        public string Description { get; set; }
    }

    
}
