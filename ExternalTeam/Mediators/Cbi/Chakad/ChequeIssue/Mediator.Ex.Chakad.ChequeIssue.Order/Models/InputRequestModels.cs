using Mediator.Ex.Chakad.ChequeIssue.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChequeIssue.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.ChequeIssue.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NonEmptyString=>1313;NumericString=>1194" })]
        public List<string> AccountOwnersNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputReceiver> Receivers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputSigner> SignersNationalCodelist { get; set; }

        public List<InputGuarantor> Guarantors { get; set; }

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
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9999999999999999)=>1194")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string DueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string ToIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChequeMedia { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Currency { get; set; }

        public string Reason { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SignTokenType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SigningStatus { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string SignerNationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string SignerOrganizationNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Owner { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Holder { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CertificateProfileTypeId { get; set; }

        public string PaymentId { get; set; }

        public string ClientId { get; set; }

        public bool IsPod { get; set; }

        public NotifKind NotifKind { get; set; }

        public List<Signers> Signers { get; set; }

        public int? MinimumRequiredSigner { get; set; }

        public bool? Notify { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (AccountOwnersNationalCode == null || !AccountOwnersNationalCode.Any())
                errorList.Add(new ErrorItemWithValue() { Code = 1313, ParamName = nameof(AccountOwnersNationalCode), ParamPath = nameof(AccountOwnersNationalCode), Values = null });

            if (Receivers == null || !Receivers.Any())
                errorList.Add(new ErrorItemWithValue() { Code = 1313, ParamName = nameof(Receivers), ParamPath = nameof(Receivers), Values = null });

            if (SignersNationalCodelist == null || !SignersNationalCodelist.Any())
                errorList.Add(new ErrorItemWithValue() { Code = 1313, ParamName = nameof(SignersNationalCodelist), ParamPath = nameof(SignersNationalCodelist), Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidInput", 1038, errorList);
        }
    }
}
