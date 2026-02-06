using Mediator.In.Core.InquiryPayaWithTransactionId.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                if (isNewPayaSystem)
                {
                    var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                    if (string.IsNullOrEmpty(requestItem.TransactionCode) && string.IsNullOrEmpty(requestItem.TransactionId) && string.IsNullOrEmpty(requestItem.EndToEndId))
                        throw new MediatorException("Invalid Input Data", 1038);
                    if (!string.IsNullOrEmpty(requestItem.EndToEndId))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.InquiryPayaWithTransactionId.Order");
                    }
                    else
                    {
                        // getInfoFromEsbDb
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetPayaTransactionInformation");
                    }

                }
                else
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.InquirayPayawithTransactionId");

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        
    }
}
