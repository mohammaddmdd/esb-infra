using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class UnitResponse
    {
        [JsonProperty("Code")]
        [Description("کد")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public long? State { get; set; }

        [JsonProperty("UnitName")]
        [Description("عنوان واحد")]
        public string UnitName { get; set; }
    }

    public class UnitResult
    {
        [JsonProperty("Code")]
        [Description("کد")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("UnitName")]
        [Description("عنوان واحد")]
        public string UnitName { get; set; }

        public static UnitResult Set(UnitResponse response)
        {
            if (response == null) return null;

            return new UnitResult
            {
                Code = response.Code,
                State = response.State.ToString(),
                UnitName = response.UnitName,
            };
        }
    }
}
