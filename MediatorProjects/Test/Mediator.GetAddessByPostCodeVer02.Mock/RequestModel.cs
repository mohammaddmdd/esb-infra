using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.GetAddessByPostCodeVer02.Mock
{
    internal class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int ClientBatchID { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<PostCodeModel> PostCodes { get; set; }
        public string Signature { get; set; }
    }

    internal class PostCodeModel
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }
    }
}
