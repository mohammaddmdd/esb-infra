using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models.SubModels
{
    public class NAJAUnitResponse
    {
        [Description("کد")]
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("UnitName")]
        [Description("عنوان واحد")]
        public string UnitName { get; set; }
    }

    public class NAJAUnitResult
    {
        [Description("کد")]
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("UnitName")]
        [Description("عنوان واحد")]
        public string UnitName { get; set; }

        public static NAJAUnitResult Set(NAJAUnitResponse response)
        {
            if (response == null) return null;

            return new NAJAUnitResult
            {
                Code = response.Code,
                State = response.State,
                UnitName = response.UnitName,
            };
        }
    }
}