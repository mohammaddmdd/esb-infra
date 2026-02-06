
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class InputRequestPostCode
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }
    }

    public class OutputRequestPostCode
    {
        [JsonProperty("ClientRowID")]
        public long ClientRowID { get; set; }

        [JsonProperty("PostCode")]
        public string PostCode { get; set; }

        public static OutputRequestPostCode Set(InputRequestPostCode inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestPostCode()
            {
                ClientRowID = inputRequest.ClientRowID,
                PostCode = inputRequest.PostCode
            };
        }
    }
}
