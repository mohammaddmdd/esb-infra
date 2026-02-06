using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Models
{

    public class ResponseModelTest
    {
        [JsonProperty("chequeBeneficiaries")]
        public List<Chequebeneficiary> ChequeBeneficiaries { get; set; }
    }

    public class Chequebeneficiary
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
        [JsonProperty("customerType")]
        public string CustomerType { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("lastName")]
        public string LastName { get; set; }
    }
}