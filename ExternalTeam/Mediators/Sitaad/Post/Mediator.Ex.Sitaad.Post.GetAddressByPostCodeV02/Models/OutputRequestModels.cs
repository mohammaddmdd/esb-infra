
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models
{
    public class OutputRequest
    {
        [JsonProperty("ClientBatchID")]
        public long ClientBatchID { get; set; }

        [JsonProperty("Postcodes")]
        public List<OutputRequestPostCode> PostCodes { get; set; }

        [JsonProperty("Signature")]
        public string Signature { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                ClientBatchID = inputRequest.ClientBatchID,
                PostCodes = inputRequest.PostCodes == null || !inputRequest.PostCodes.Any() ? null : inputRequest.PostCodes.Select(OutputRequestPostCode.Set).ToList(),
                Signature = string.Empty
            };
        }
    }
}
