using ServiceBus.ApiGateway.Core.Mediator;
using System;
using System.Collections.Generic;

namespace TestWsdl
{
    public class Mediator: AbstractInMediator
    {
        public override void MediateInFlow(MessageContext  messageContext)
        {

            if(messageContext.RequestHeaders == null)
                messageContext.RequestHeaders = new Dictionary<string, string[]>();

            messageContext.RequestHeaders.Add("sdsdddsds", new[] { "xxxxxxxxxxxxxxxxx" });

        }

        public override void MediateOutFlow(MessageContext  messageContext)
        {
            if(messageContext.RequestHeaders == null)
                messageContext.RequestHeaders = new Dictionary<string, string[]>();

            messageContext.ResponseHeaders.Add("Authorization-x", new[] { "xxxxxxxxxxxxxxxxx" });
        }
    }
}
