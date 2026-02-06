using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.OutputRequestModel
{
    internal class OutputInvoiceRequest
    {
        [JsonProperty("timeType", NullValueHandling = NullValueHandling.Ignore)]
        public string TimeType { get; set; }

        [JsonProperty("fromDate", NullValueHandling = NullValueHandling.Ignore)]
        public string FromDate { get; set; }

        [JsonProperty("toDate", NullValueHandling = NullValueHandling.Ignore)]
        public string ToDate { get; set; }

        [JsonProperty("otherEvents", NullValueHandling = NullValueHandling.Ignore)]
        public OutputOtherEvent OtherEvents { get; set; }

        [JsonProperty("variables", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, string> Variables { get; set; }

        [JsonProperty("announcement", NullValueHandling = NullValueHandling.Ignore)]
        public bool Announcement { get; set; }

        [JsonProperty("owner", NullValueHandling = NullValueHandling.Ignore)]
        public bool Owner { get; set; }

        public static OutputInvoiceRequest Create(InputInvoiceRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputInvoiceRequest
            {
                TimeType = data.TimeType,
                FromDate = data.FromDate,
                ToDate = data.ToDate,
                OtherEvents = OutputOtherEvent.Create(data.OtherEvents),
                Announcement = data.Announcement,
                Owner = data.Owner,
                Variables = data.Variables
            };
        }
    }
}