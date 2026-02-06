using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.AcceptorList.Models
{
    internal class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int Type { get; set; }
    }
}
