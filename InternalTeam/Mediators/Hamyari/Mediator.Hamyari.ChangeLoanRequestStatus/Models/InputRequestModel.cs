using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Hamyari.ChangeLoanRequestStatus.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]

        public string SerialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long RequestVersion { get; set; }

        public string Comment { get; set; }

        public string CommentForCustomer { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Status { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]

        public string CustomerNumber { get; set; }

        public string PanelType { get; set; }

        public string ClientIp { get; set; }
    }
    public enum PanelType
    {
        InternetBankPanel,
        EsbCustomerMobileBank,
        EsbCustomerPishkhan
    }
}
