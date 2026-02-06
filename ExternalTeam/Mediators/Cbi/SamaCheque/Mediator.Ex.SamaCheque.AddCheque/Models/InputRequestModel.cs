using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Ex.SamaCheque.AddCheque.Models
{
    public class InputRequest
    {
        [JsonProperty("NewCheque", Required = Required.Always)]
        public NewCheque NewCheque { get; set; }

        [JsonProperty("RequestInfo", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
        internal void ValidateRequest()
        {
            if (!NewCheque.Cheque.BouncedReason.Any())
                throw new MediatorException("Invalid BouncedReason", 1038, new List<ErrorItem>() { new ErrorItemWithValue { Code = 3064, ParamName = "BouncedReason", ParamPath = "NewCheque.Cheque.BouncedReason", Values = null } });
        }
    }

    public class NewCheque
    {
        [JsonProperty("Beneficiery")]
        public Beneficiery Beneficiery { get; set; }

        [JsonProperty("Cheque", Required = Required.Always)]
        public Cheque Cheque { get; set; }

        [JsonProperty("Owner", Required = Required.Always)]
        public Owner Owner { get; set; }
    }

    public class Cheque
    {
        [JsonProperty("Amount", Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty("BankCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(2:2)=>1417")]
        public int BankCode { get; set; }

        [JsonProperty("BouncedAmount", Required = Required.Always)]
        public long BouncedAmount { get; set; }

        [JsonProperty("BouncedDate", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
        public string BouncedDate { get; set; }

        [JsonProperty("BouncedReason", Required = Required.Always)]
        public List<int> BouncedReason { get; set; }

        [JsonProperty("BranchBounced", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:5)=>1114")]
        public string BranchBounced { get; set; }

        [JsonProperty("BranchOrigin", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:5)=>1114")]
        public string BranchOrigin { get; set; }

        [JsonProperty("ChannelKind", Required = Required.Always)]
        public int ChannelKind { get; set; }

        [JsonProperty("CurrencyCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencyCode { get; set; }

        [JsonProperty("CurrencyRate", Required = Required.Always)]
        public float CurrencyRate { get; set; }

        [JsonProperty("DeadlineDate", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
        public string DeadlineDate { get; set; }

        [JsonProperty("IBAN", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(26:26)=>1114")]
        public string Iban { get; set; }

        [JsonProperty("LetterDate")]
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyyMMdd)=>1207")]
        public string LetterDate { get; set; }

        [JsonProperty("LetterNumber")]
        public string LetterNumber { get; set; }

        [JsonProperty("Serial", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(10:10)=>1114")]
        public string Serial { get; set; }
    }

    #region Person

    public class PersonBase
    {
        [JsonProperty("Gender", Required = Required.Always)]
        public int Gender { get; set; }

        [JsonProperty("NationalId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalId { get; set; }

        [JsonProperty("PersonType", Required = Required.Always)]
        public int PersonType { get; set; }

        [JsonProperty("ShahabId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabId { get; set; }
    }

    public class Beneficiery : PersonBase
    {
    }

    public class Owner : PersonBase
    {
    }

    #endregion
}
