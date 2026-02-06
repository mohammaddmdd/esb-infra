using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

public class InquiryChequeRequestModel
{
    [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
    public string CustomerNumber { get; set; }
    [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
    public string NationalId { get; set; }

    [JsonConverter(typeof(ValidateLengthRange), 0, 16, true)]
    public string SayadId { get; set; }

    [JsonConverter(typeof(ValidateLengthRange), 0, 3, true)]
    public string BankCode { get; set; }

}