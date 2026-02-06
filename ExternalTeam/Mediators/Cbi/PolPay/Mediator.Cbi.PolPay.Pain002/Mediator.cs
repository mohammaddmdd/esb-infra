using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Cbi.PolPay.Pain002.Shared;
using Mediator.Cbi.PolPay.Pain002.Models;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Xml.Linq;
using System;

//ESBEX-3356
namespace Mediator.Cbi.PolPay.Pain002
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                
                dispatcherMessage.SetExtraValue("AcceptanceDateTime", inputRequest.OriginalPolPacs?.OriginalAcceptanceDateTime);
                
                if (!dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.MessageType))
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.MessageType, new[] { MediatorConst.Pain002 });
                else
                    dispatcherMessage.RequestHeaders[MediatorConst.MessageType] = new[] { MediatorConst.Pain002 };

                dispatcherMessage.RequestHeaders.Add(MediatorConst.MessageId, new[] { inputRequest.MessageIdentification });

                var xmlRequest = OutputRequest.Create(inputRequest);
                var outputRequest = $@"<?xml version=""1.0"" encoding=""UTF-8""?>{XElement.Parse(xmlRequest).ToString(SaveOptions.DisableFormatting)}";

                dispatcherMessage.SetExtraValue(MediatorConst.PaymentXmlRequest, outputRequest);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}