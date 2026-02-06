using Newtonsoft.Json;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Models
{
    public class InputRequest
    {
        public string TransactionId { get; set; }
        public bool? IsAsync { get; set; }
        public string TransactionKind { get; set; }
    }
}