using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.BlockedPerson.Models
{
	public class InputRequest
	{
		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string BlockedDateFrom { get; set; }

		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string BlockedDateTo { get; set; }

		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string PersonType { get; set; }

		[JsonProperty(Required = Required.Always)]
		[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
		public string NationalCode { get; set; }

		public int? PageSize { get; set; }

		public int? Page { get; set; }
	}
}
