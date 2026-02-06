using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.ExceptionHandler.V13.Models
{
    public class TaxPayerError
    {
        [JsonProperty("rfn")]
        public string Rfn { get; set; }

        [JsonProperty("nd")]
        public string Nd { get; set; }

        [JsonProperty("dd")]
        public string Dd { get; set; }

        [JsonProperty("dtl")]
        public List<DtlError> Dtl { get; set; }

        public static TaxPayerError Set(int rsCode, string message)
        {
            return new TaxPayerError
            {
                Dd = string.Empty,
                Rfn = string.Empty,
                Nd = string.Empty,
                Dtl = new List<DtlError>() { DtlError.Create(rsCode, message) }
            };
        }
    }
    public class DtlError
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("fr")]
        public string Fr { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("nid")]
        public string Nid { get; set; }

        [JsonProperty("st")]
        public long? St { get; set; }

        [JsonProperty("dsc")]
        public List<DscError> Dsc { get; set; }

        internal static DtlError Create(int rsCode, string message)
        {
            return new DtlError
            {
                Dsc = new List<DscError>() { DscError.Create(rsCode, message) },
                Fr = string.Empty,
                Id = null,
                To = string.Empty,
                Nid = string.Empty,
                St = 0
            };
        }
    }
    public class DscError
    {
        [JsonProperty("mid")]
        public long? Mid { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        public static DscError Create(int rsCode, string message)
        {
            return new DscError { Mid = rsCode, Msg = message };
        }
    }
}
