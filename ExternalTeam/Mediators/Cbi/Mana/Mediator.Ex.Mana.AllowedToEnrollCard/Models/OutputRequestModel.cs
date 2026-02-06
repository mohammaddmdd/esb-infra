using Newtonsoft.Json;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("panProduct")]
        public string PanProduct { get; set; }

        internal static OutputRequest Set(InputRequest model)
        {
            if (model == null)
                return null;

            return new OutputRequest
            {
                Trace = model.Trace,
                PersonType = model.PersonType,
                Code = model.Code,
                Iban = model.Iban,
                PanProduct = model.PanProduct
            };
        }
    }
}
