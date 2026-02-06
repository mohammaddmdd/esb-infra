using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Xml.Linq;

namespace Mediator.Pol.CbiPacs002
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                inputRequest.ValidateRequest();

                if (inputRequest.OverrideTime)
                {
                    var diffTime = dispatcherMessage.GetExtraValue<TimeSpan>("PolDiffTime") + TimeSpan.FromMilliseconds(dispatcherMessage.ApiOptions["PolAddExteraValueToTimeDiff"].ToSafeLong());

                    logger.MediatorInFlowData($"PolTimeDiff:{diffTime}");

                    inputRequest.RecalculateRequest(diffTime);
                }

                dispatcherMessage.SetExtraValue("AcceptanceDateTime", inputRequest.AcceptanceDateTime);
                
                if (!dispatcherMessage.RequestHeaders.ContainsKey("x-message-type"))
                    dispatcherMessage.RequestHeaders.Add("x-message-type", new[] { $"pacs.002" });
                else
                    dispatcherMessage.RequestHeaders["x-message-type"] = new[] { $"pacs.002" };

                var paymentXmlRequest = inputRequest.GenerateXML();
                var outputRequest = $@"<?xml version=""1.0"" encoding=""UTF-8""?>{XElement.Parse(paymentXmlRequest).ToString(SaveOptions.DisableFormatting)}";
                 
                dispatcherMessage.SetExtraValue("PaymentXmlRequest", outputRequest);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
