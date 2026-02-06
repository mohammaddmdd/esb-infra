using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels
{
    public class ResultData
    {
        public string Image { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public object Exceptions { get; set; }

        public static ResultData Set(string image, object exception = null)
        {
            if (string.IsNullOrWhiteSpace(image))
                return null;

            return new ResultData
            {
                Image = image,
                Exceptions = exception
            };
        }
    }
}
