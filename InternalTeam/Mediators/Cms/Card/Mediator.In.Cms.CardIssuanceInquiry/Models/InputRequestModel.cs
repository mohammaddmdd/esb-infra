using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.CardIssuanceInquiry.Models
{
    public interface IRequestBody { }
    public class InputRequestModel: IRequestBody
    {
        public string CardNumber { get; set; }
        public string TransactionId { get; set; }
    }
}

