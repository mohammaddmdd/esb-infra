using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadPrivateFile.Models
{
    public class OutputRequest
    {
        [JsonProperty("tbc")]
        public string Tbc { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Tbc = inputRequest.Tbc
            };
        }
    }
}
