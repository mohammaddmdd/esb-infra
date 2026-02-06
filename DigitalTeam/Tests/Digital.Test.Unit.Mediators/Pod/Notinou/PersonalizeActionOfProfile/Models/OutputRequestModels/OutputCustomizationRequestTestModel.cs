using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.OutputRequestModels
{
    public class OutputCustomizationRequestTest
    {
        [JsonProperty("price", NullValueHandling = NullValueHandling.Ignore)]
        public decimal Price { get; set; }

        [JsonProperty("template", NullValueHandling = NullValueHandling.Ignore)]
        public string Template { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        public static OutputCustomizationRequestTest Create(InputCustomizationRequestTest data)
        {
            if (data == null)
                return null;

            return new OutputCustomizationRequestTest
            {
                Price = data.Price,
                Template = data.Template,
                Title = data.Title,
            };
        }
    }
}
