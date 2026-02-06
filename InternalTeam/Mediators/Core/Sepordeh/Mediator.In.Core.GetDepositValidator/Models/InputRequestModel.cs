using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetDepositValidator.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
    }
}
