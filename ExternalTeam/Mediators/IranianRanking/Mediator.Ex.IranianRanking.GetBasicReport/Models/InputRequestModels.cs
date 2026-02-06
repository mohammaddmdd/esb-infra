using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models
{
    public class InputRequest
	{
		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string RequestTrackingToken { get; set; }
	}    
}
