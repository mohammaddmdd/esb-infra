using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.RejectInquiryForDigitalCheque.Models.SSO
{
    public interface IRequestBody { }
    public class InputRequestModelSSO : IRequestBody
    {
        public string RequestId { get; set; }
        public string TrackingCode { get; set; }
    }
}
