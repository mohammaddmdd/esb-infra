using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.RayanMehrGetStatusByRefId
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }
    }
}
