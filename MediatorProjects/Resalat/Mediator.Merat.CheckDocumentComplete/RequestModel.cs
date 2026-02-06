using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Merat.CheckDocumentComplete
{
    class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string NationalId { get; set; }

    }
}
