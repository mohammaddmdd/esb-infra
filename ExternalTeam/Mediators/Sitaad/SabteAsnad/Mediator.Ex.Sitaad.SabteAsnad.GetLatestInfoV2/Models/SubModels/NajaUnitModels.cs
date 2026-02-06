using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class NajaUnitResponse
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        public int? State { get; set; }

        [JsonProperty("UnitName")]
        public string UnitName { get; set; }
    }

    public class NajaUnitResult
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string UnitName { get; set; }

        public static NajaUnitResult Set(NajaUnitResponse naja)
        {
            if (naja is null)
                return null;

            return new NajaUnitResult
            {
                Code = naja.Code,
                State = naja.State,
                UnitName = naja.UnitName
            };
        }
    }
}
