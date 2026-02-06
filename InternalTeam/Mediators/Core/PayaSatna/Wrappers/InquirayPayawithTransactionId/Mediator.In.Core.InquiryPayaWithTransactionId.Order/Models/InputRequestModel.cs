using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Order.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string EndToEndId { get; set; }
    }
}
