using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
