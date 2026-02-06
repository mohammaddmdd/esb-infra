using Mediator.In.Core.OpeningLongTermDeposit.Start.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.OpeningLongTermDeposit.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (inputRequestModel.NewSignatures.AnyNotNull())
                {
                    //Call CoreApi/SearchSignatureForCustomerByNumber
                    dispatcherMessage.SecondaryBodyBytes = new
                    {
                        CustomerNumber = inputRequestModel.NewSignatures.FirstOrDefault()

                    }.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
                else
                {
                    var mediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit");
                    dispatcherMessage.MediatorIndex = mediatorIndex;
                }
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}