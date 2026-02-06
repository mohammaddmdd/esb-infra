using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Models
{
    public class OutputRequest
    {
        public string NationalId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            return new OutputRequest
            {
                NationalId = inputRequest.NationalId
            };
        }
    }
}
