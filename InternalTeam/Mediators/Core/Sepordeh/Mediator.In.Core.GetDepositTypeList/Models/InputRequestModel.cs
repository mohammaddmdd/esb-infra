using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetDepositTypeList.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public bool? JustActiveDepositType { get; set; }
    }
}