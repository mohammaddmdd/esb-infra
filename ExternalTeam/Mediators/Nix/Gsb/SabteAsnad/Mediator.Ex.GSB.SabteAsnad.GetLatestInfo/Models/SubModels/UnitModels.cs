using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class UnitResponse
    {
        [JsonProperty("CODE")]
        public string Code { get; set; }

        [JsonProperty("STATE")]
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
