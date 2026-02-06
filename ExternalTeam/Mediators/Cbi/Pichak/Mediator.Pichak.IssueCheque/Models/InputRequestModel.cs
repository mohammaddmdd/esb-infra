using System.Collections.Generic;
using System.Linq;
using Mediator.Pichak.IssueCheque.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.IssueCheque.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<AccountOwner> AccountOwners { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Receiver> Receivers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Signers> Signers { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string SerialNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:10)=>1114")]
        public string SeriesNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string FromIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:16)=>1194")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;PDateTime(yyyyMMdd)=>1194;Length(8:8)=>1114")]
        public string DueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string ToIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(7:7)=>1114")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeMedia { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int Currency { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(4:4)=>1114")]
        public string Reason { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItem>();
            if (!AccountOwners.Any())
                errors.Add(new ErrorItem { Code = 1313, ParamName = "AccountOwners", ParamPath = "AccountOwners" });

            if (!Receivers.Any())
                errors.Add(new ErrorItem { Code = 1313, ParamName = "Receivers", ParamPath = "Receivers" });

            if (!Signers.Any())
                errors.Add(new ErrorItem { Code = 1313, ParamName = "Signers", ParamPath = "Signers" });

            if (errors.Any())
                throw new MediatorException("Invalid Request!.", (int)ResultCodeType.WrongInputParam, errors);
        }
    }

    public class BeneficiaryBase
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class AccountOwner : BeneficiaryBase
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }

    public class Receiver : BeneficiaryBase
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }

    public class Signers
    {
        [JsonProperty(Required = Required.Always)]
        public Signer Signer { get; set; }

        public Signer SignGrantor { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }
    }

    public class Signer : BeneficiaryBase
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }
    }
}
