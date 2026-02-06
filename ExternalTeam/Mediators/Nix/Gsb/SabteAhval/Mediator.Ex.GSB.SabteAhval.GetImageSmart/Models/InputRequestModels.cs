using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models
{
    public class InputRequest
    {
        public string NationalId { get; set; }

        public string CardSerial { get; set; }
    }
}
