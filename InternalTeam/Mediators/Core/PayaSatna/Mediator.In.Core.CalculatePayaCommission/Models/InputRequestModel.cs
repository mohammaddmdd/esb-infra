using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CalculatePayaCommission.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string FileContent { get; set; }
        public decimal? Amount { get; set; }
        public int? DestBankCode { get; set; }
        public bool? IsGroupCt { get; set; }
        public string TransactionId { get; set; }
    }
}
