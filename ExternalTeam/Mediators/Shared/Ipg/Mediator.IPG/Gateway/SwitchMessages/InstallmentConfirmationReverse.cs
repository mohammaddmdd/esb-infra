using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentConfirmationReverse : ReverseMessage
    {
        public InstallmentConfirmationReverse(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToXML(bool isForSend)
        {
            throw new NotImplementedException();
        }
    }
}