using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public long? ThresholdAmount { get; set; }
    }
}
