using Newtonsoft.Json;

namespace Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode.Models
{
    public class InputRequestModel
    {

        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }
    }
    public class Customer
    {
        public string NationalCd { get; set; }
        public string LegalId { get; set; }

    }
}

