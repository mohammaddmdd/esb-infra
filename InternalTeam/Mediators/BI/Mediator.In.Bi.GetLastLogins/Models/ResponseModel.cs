using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Bi.GetLastLogins.Models
{
    public class Response
    {
        [JsonProperty("CUSTOMER_NUMBER")]
        public string CustomerNumber { get; set; }
        [JsonProperty("USERNAME")]
        public string Username { get; set; }
        [JsonProperty("SUBSYSTEM")]
        public string Subsystem { get; set; }
        [JsonProperty("SUBSYSTEM_NAME")]
        public string SubsystemName { get; set; }
        [JsonProperty("TRANSACTION_DATE")]
        public string TransactionDate { get; set; }
        [JsonProperty("ACTION_TIME")]
        public string ActionTime { get; set; }
        [JsonProperty("IP_ADDRESS")]
        public string IPAddress { get; set; }
        [JsonProperty("IS_SUCCESSFUL")]
        public string IsSuccessful { get; set; }
        [JsonProperty("DESCRIPTION")]
        public string Description { get; set; }
    }
    public class ResponseModel
    {
        public List<Response> Report { get; set; }

    }
}