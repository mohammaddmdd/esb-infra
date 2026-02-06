using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models
{
	public class InputRequest
	{
		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string NationalCode { get; set; }

		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string BranchCode { get; set; }

		public string UserName { get; set; }
	}
}
