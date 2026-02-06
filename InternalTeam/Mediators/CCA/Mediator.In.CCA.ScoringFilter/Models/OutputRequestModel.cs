using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;

namespace Mediator.In.CCA.ScoringFilter.Models
{
    public class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel
            {
                StartDate = inputRequestModel.StartDate,
                EndDate = inputRequestModel.EndDate,
                SearchParameters = inputRequestModel.SearchParameters,
                ProcessBusinessId = inputRequestModel.ProcessBusinessId
            }.ToSafeJson().ConvertToBytes();
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StartDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EndDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Parameter> SearchParameters { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Guid? ProcessBusinessId { get; set; }
    }

}