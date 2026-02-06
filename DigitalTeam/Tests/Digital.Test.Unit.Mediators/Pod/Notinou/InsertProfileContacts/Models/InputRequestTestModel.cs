using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models.InputRequestModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        public bool? Owner { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public long? EventId { get; set; }

        public string EventCategory { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputTestCommunications> Communications { get; set; }
    }
}
