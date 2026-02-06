using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models
{
    public class InputRequest
	{
		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
		public string CenterId { get; set; }		
	}
}
