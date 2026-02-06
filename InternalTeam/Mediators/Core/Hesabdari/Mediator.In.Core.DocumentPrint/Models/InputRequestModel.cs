using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.DocumentPrint.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionNumber { get; set; }
        
        public string DocumentNumber { get; set; }
        
        public string TransactionId { get; set; }
    }
}
