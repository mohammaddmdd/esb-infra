using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Edgham.Tosan.PinValidation.ValidatePin.Builders
{
    public class ResponseStatusCodeBuilder
    {

        public void BuildTosanSuccessStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
        }

        public void BuildTosanFailedStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.IsSuccessStatusCode = false;
        }
    }
}
