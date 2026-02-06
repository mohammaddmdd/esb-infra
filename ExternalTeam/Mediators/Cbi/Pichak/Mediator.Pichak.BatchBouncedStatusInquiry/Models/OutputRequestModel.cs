using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Pichak.BatchBouncedStatusInquiry.Models
{
    public class OutputRequest
    {
        [Description("لیستی از اطلاعات هویتی مشتری")]
        [JsonProperty("customers")]
        public List<OutputRequestCustomer> Customers { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest { Customers = inputRequest.Customers?.Select(OutputRequestCustomer.Set).ToList() };
        }
    }

    public class OutputRequestCustomer
    {
        [Description("کد شناسایی مشتری")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRequestCustomer Set(InputRequestCustomer inputRequestCustomer)
        {
            if (inputRequestCustomer == null) return null;

            return new OutputRequestCustomer { IdCode = inputRequestCustomer.IdCode, IdType = inputRequestCustomer.IdType };
        }
    }
}
