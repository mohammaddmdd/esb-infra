using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.ModernBanking.MergedSepahGetLoanInstallments.Models
{
    public class InputRequestTestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractNumber { get; set; }
    }
}
