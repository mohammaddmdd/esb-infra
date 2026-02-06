using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models
{
    public class OutputRequestModel
    {
        public string IbanNumber { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var outputs = inputRequestModel.Ibans.Select(iban => new OutputRequestModel { IbanNumber = iban }).ToList();
            dispatcherMessage.SecondaryBodyBytes = outputs.ToJson().ConvertToBytes();
        }
    }
}