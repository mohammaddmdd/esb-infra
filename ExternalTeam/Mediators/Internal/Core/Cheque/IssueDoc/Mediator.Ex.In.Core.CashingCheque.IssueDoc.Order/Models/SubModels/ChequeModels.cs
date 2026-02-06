using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

public class Cheque
{
    public string TransactionId { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string SayadId { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string HolderIban { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string DepositNumber { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
    public string DueDate { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
    public string Amount { get; set; }

    public List<string> SignId { get; set; }

    public List<Customer> HolderCustomer { get; set; }

    public List<Customer> CarrierCheque { get; set; }

    public void Edit(IssueDocument issueDocument)
    {
        TransactionId = issueDocument.TransactionId;
        Amount = Amount.SplitString(".").FirstOrDefault();
    }
}
