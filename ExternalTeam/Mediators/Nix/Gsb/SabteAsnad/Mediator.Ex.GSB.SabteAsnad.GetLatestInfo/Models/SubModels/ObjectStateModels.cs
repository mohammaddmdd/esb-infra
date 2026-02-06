using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class ObjectStateResponse
    {
        [JsonProperty("CODE")]
        public string Code { get; set; }

        [JsonProperty("TITLE")]
        public string Title { get; set; }

        [JsonProperty("StateType")]
        public int? StateType { get; set; }
    }

    public class ObjectStateResult
    {
        public string Code { get; set; }

        public string Title { get; set; }

        public int? StateType { get; set; }

        public static ObjectStateResult Set(ObjectStateResponse objectState)
        {
            if (objectState is null)
                return null;

            return new ObjectStateResult
            {
                Code = objectState.Code,
                Title = objectState.Title,
                StateType = objectState.StateType,
            };
        }
    }
}
