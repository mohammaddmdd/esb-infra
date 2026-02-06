using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.SettlementFinalize.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {    
        [Description("شناسه درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }


        [Description("رشته PDF امضا شده توسط كارگزار و ظهرنويس")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
