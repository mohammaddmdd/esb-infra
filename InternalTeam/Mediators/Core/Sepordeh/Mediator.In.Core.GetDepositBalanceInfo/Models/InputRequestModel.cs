using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetDepositBalanceInfo.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string Iban { get; set; }

        public string NationalCode { get; set; }

    }
}