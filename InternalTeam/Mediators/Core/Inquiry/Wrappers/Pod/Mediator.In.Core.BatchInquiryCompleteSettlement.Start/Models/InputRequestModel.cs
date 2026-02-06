using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.BatchInquiryCompleteSettlement.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public int Size { get; set; }
        public int Offset { get; set; }
        public string TransactionId { get; set; }
    }
}
