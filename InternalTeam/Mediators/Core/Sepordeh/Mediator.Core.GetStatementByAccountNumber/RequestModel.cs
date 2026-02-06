using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.GetStatementByAccountNumber
{
    public class RequestModel
    {
        private string _uid;

        public string UID
        {
            get { return string.IsNullOrWhiteSpace(_uid) ? Guid.NewGuid().ToString().Replace("-", string.Empty) : _uid; }
            set { _uid = value; }
        }

        public string AccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss.fffff)")]
        public string FromTime { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss.fffff)")]
        public string ToTime { get; set; }
        public int? ResultCount { get; set; }
        public int? FirstResult { get; set; }
    }
}
