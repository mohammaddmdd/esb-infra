using Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models.SubModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models
{
    public class NixResponse
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }
    }
}
