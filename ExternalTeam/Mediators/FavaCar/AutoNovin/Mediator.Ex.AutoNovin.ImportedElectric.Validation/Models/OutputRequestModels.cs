using System;
using Newtonsoft.Json;

namespace Mediators.AutoNovin.Save.Models
{
    /// <summary>
    /// Output model for external service request
    /// </summary>
    public class OutputRequest
    {
        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        [JsonProperty("grade")]
        public string Grade { get; set; }

        [JsonProperty("dateTime")]
        public string DateTime { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                NationalCode = input.NationalCode,
                Grade = input.Grade,
                DateTime = input.DateTime,
                Status = input.Status
            };
        }
    }
}
