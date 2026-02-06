using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class UnitResponse
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        public int? State { get; set; }

        [JsonProperty("UnitName")]
        public string UnitName { get; set; }
    }

    public class UnitResult
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string UnitName { get; set; }

        public static UnitResult Set(UnitResponse unit)
        {
            if (unit is null)
                return null;

            return new UnitResult
            {
                Code = unit.Code,
                State = unit.State,
                UnitName = unit.UnitName,
            };
        }
    }
}
