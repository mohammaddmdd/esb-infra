using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RequestInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("draftId")]
        public string DraftId { get; set; }


        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                DraftId = inputRequest.DraftId           
            };
        }
    }
}
