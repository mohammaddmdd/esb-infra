using Mediator.Ex.Sahand.Provisioning.Extensions;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class RecordResponse
    {

        [JsonProperty("sfi1Record1")]
        public string Sfi1Record1 { get; set; }

        [JsonProperty("sfi1Record2")]
        public string Sfi1Record2 { get; set; }

        [JsonProperty("sfi1Record3")]
        public string Sfi1Record3 { get; set; }

        [JsonProperty("sfi1Record4")]
        public string Sfi1Record4 { get; set; }

        [JsonProperty("sfi1Record5")]
        public string Sfi1Record5 { get; set; }
    }

    public class RecordResult
    {
        public string Sfi1Record1 { get; set; }

        public string Sfi1Record2 { get; set; }

        public string Sfi1Record3 { get; set; }

        public string Sfi1Record4 { get; set; }

        public string Sfi1Record5 { get; set; }

        internal static RecordResult Create(RecordResponse response)
        {
            if (response is null)
                return null;
            return new RecordResult
            {
                Sfi1Record1 = response.Sfi1Record1.ConvertToBase64(),
                Sfi1Record2 = response.Sfi1Record2.ConvertToBase64(),
                Sfi1Record3 = response.Sfi1Record3.ConvertToBase64(),
                Sfi1Record4 = response.Sfi1Record4.ConvertToBase64(),
                Sfi1Record5 = response.Sfi1Record5.ConvertToBase64(),
            };
        }
    }
}
