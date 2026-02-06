

using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftRequestInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("draftId")]
        public string DraftId { get; set; }
        
        public static OutputRequest Create(InputRequest input)
        {
            if (input is null) 
                return null;

            return new OutputRequest
            {
                DraftId = input.DraftId
            };
        }
    }
}
