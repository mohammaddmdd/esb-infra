using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.OutputRequestModels
{
    public class OutputPushInfo
    {

        //[JsonProperty("androidConfig")]
        //public OutputAndroidConfig AndroidConfig { get; set; }

        [JsonProperty("appId")]
        public string AppId { get; set; }

        [JsonProperty("data")]
        public Dictionary<string, string> Data { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("platforms")]
        public List<string> Platforms { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        public static OutputPushInfo Create(BaseInputPushInfo input)
        {
            if (input == null) return null;
            return new OutputPushInfo
            {
                //AndroidConfig = OutputAndroidConfig.Create(input.AndroidConfig),//OutputAndroidConfig.CheckIsNull(input.AndroidConfig) ? null : OutputAndroidConfig.Create(input.AndroidConfig),
                AppId = input.AppId,//CommonHelper.CalcNullObject(input.AppId),
                Data = input.Data,//CommonHelper.CalcNullObject(input.Data),
                Image = input.Image,//CommonHelper.CalcNullObject(input.Image),
                Platforms = input.Platforms,//CommonHelper.CalcNullObject(input.Platforms),
                Title = input.Title,//CommonHelper.CalcNullObject(input.Title)
            };
        }
    }

}