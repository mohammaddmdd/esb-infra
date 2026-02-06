using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> VoucherHash { get; set; }

        public string Preview { get; set; }

        public void ValidateRequest()
        {
            if (!VoucherHash.Any() || VoucherHash.Any(string.IsNullOrWhiteSpace))
            {
                throw new MediatorException("InvalidInputVoucherHash", 1038, new List<ErrorItem>
                { new ErrorItem { Code = 3064, Desc = "", ParamName = "VoucherHash" } });
            }
        }
    }
}
