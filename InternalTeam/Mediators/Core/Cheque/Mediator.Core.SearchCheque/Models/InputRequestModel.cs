using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.SearchCheque.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public bool IssuableCheque { get; set; }
        public string ChequeBookId { get; set; }
        public string FromChequeDepositDate { get; set; }
        public string ToChequeDepositDate { get; set; }
        public string FromChequeDate { get; set; }
        public string ToChequeDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int IssuerBankId { get; set; }
        public string MinChequeAmount { get; set; }
        public string MaxChequeAmount { get; set; }
        public string ChequeNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int FirstResult { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string PayeeDepositNumber { get; set; }
        public string ChequeStateId { get; set; }
        public string CurrencyId { get; set; }
        public string SayadSerialNumber { get; set; }
        public string IssuerBranchCode { get; set; }
        public bool? Blocked { get; set; }
        public bool? IssuableMICR { get; set; }
        public bool? AvailableInCurrentBranch { get; set; }
        public bool? ResolvedNegative { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0, 1, false)]
        public string ChequeType { get; set; } = "1";
    }
}
