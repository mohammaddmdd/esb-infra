using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models
{

    public class ResponseModelTest
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("dataName")]
        public string DataName { get; set; }

        [JsonProperty("dataNumber")]
        public string DataNumber { get; set; }

        [JsonProperty("extraInfo")]
        public List<ExtraInfo> ExtraInfo { get; set; }

        [JsonProperty("mbSubSystem")]
        public string MbSubSystem { get; set; }

        [JsonProperty("isDefault")]
        public string IsDefault { get; set; }

        [JsonProperty("isFavorite")]
        public string IsFavorite { get; set; }

        [JsonProperty("isSource")]
        public string IsSource { get; set; }
    }
}
