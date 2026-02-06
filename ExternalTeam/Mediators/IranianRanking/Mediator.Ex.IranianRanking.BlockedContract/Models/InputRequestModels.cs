using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.BlockedContract.Models
{
	public class InputRequest
	{
		public string BlockedDateFrom { get; set; }

		public string BlockedDateTo { get; set; }

		public string TypeOfFinancing { get; set; }

		public string ContractNumber { get; set; }

		public int? PageSize { get; set; }

		public int? Page { get; set; }
	}
}
