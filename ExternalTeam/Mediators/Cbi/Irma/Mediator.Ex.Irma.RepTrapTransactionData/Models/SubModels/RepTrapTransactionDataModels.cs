using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.RepTrapTransactionData.Models.SubModels
{
    public class RepTrapTransactionDataInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int UnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:4)=>1114;")]
        public string DateTimeTrace { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:6)=>1114;")]
        public string Trace { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RespCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:16)=>1114;")]
        public string Pan { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
    }

    public class RepTrapTransactionDataOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int UnitNumber { get; set; }

        public int TransactionDate { get; set; }

        public int TransactionTime { get; set; }

        public string DateTimeTrace { get; set; }

        public string Trace { get; set; }

        public int TransactionType { get; set; }

        public int RespCode { get; set; }

        public string Pan { get; set; }

        public long Amount { get; set; }

        public static RepTrapTransactionDataOutput Set(RepTrapTransactionDataInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new RepTrapTransactionDataOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                UnitNumber = inputRequest.UnitNumber,
                TransactionDate = inputRequest.TransactionDate,
                TransactionTime = inputRequest.TransactionTime,
                DateTimeTrace = inputRequest.DateTimeTrace,
                Trace = inputRequest.Trace,
                TransactionType = inputRequest.TransactionType,
                RespCode = inputRequest.RespCode,
                Pan = inputRequest.Pan,
                Amount = inputRequest.Amount
            };
        }
    }
}