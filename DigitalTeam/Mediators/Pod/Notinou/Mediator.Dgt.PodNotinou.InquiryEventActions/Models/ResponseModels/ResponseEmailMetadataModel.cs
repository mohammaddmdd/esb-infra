using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResponseEmailMetadata
    {
        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("cc")]
        public List<string> Cc { get; set; }

        [JsonProperty("bcc")]
        public List<string> Bcc { get; set; }

        [JsonProperty("fileHashes")]
        public List<string> FileHashes { get; set; }
    }
}
