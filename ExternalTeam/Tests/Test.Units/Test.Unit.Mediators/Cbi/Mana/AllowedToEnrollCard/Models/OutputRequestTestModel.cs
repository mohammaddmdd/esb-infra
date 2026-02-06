using Newtonsoft.Json;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models
{
    internal class OutputRequestTest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public long Code { get; set; }

        internal static OutputRequestTest Set(InputRequestTest model)
        {
            if (model == null)
                return null;

            return new OutputRequestTest
            {
                Trace = model.Trace.ToSafeLong(),
                PersonType = model.PersonType,
                Code = model.Code.ToSafeLong(),
            };
        }
    }
}
