using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class ObjectStateResponse
    {
        [JsonProperty("Code")]
        [Description("کد")]
        public string Code { get; set; }

        [JsonProperty("StateType")]
        [Description("وضعیت")]
        public long? StateType { get; set; }

        [JsonProperty("Title")]
        [Description("عنوان")]
        public string Title { get; set; }
    }

    public class ObjectStateResult
    {
        [JsonProperty("Code")]
        [Description("کد")]
        public string Code { get; set; }

        [JsonProperty("StateType")]
        [Description("وضعیت")]
        public string StateType { get; set; }

        [JsonProperty("Title")]
        [Description("عنوان")]
        public string Title { get; set; }

        public static ObjectStateResult Set(ObjectStateResponse response)
        {
            if (response == null) return null;

            return new ObjectStateResult
            {
                Code = response.Code,
                StateType = response.StateType.ToString(),
                Title = response.Title
            };
        }
    }
}
