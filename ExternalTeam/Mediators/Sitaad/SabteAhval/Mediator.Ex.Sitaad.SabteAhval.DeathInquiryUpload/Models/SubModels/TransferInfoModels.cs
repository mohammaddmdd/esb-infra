using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models.SubModels
{
    public class TransferInfo
    {
        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; } = 1;

        [JsonProperty("data")]
        public string Data { get; set; }

        [JsonProperty("errMsg")]
        public string ErrMsg { get; set; }

        public static TransferInfo Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new TransferInfo()
            {
                Data = inputRequest.Data,
                FileName = inputRequest.FileName,
                Index = inputRequest.Index,
                ErrMsg = string.Empty
            };
        }
    }
}
