using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryBatchPod.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<string> TransactionIdList { get; set; }
    }
}
