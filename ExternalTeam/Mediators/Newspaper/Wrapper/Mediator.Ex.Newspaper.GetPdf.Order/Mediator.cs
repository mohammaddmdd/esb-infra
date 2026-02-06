
using Mediator.Ex.Newspaper.GetPdf.Order.Models;
using Mediator.Ex.Newspaper.GetPdf.Order.Models.SubModels;
using Mediator.Ex.Newspaper.GetPdf.Order.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3771
namespace Mediator.Ex.Newspaper.GetPdf.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                if (!dispatcherMessage.RequestHeaders.TryGetValue("NewspaperServiceName", out var newspaperServiceValue) || newspaperServiceValue is null)
                    throw new MediatorException("NewspaperServiceInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(NewspaperService), newspaperServiceValue.First(), out var newspaperService))
                    throw new MediatorException($"NewspaperServiceNotValid {newspaperServiceValue.First()}", (int)RsCodeType.WrongInputParameters);

                var clientData = ClientData.Create(dispatcherMessage.ClientId, dispatcherMessage.RequestZone.QueueName);
                var ipAddress = dispatcherMessage.RequestResponse.RequestSenderIp;

                var segments = dispatcherMessage.RequestResponse?.RequestUri?.Segments;

                var nationalId = segments[4]?.Replace("/", string.Empty);
                InputRequest.Validate(nationalId, "NationalId");

                var code = segments[6]?.Replace("/", string.Empty);
                InputRequest.Validate(code, "Code");

                var outputRequest = OutputRequest.Create(clientData, nationalId,code, dispatcherMessage.RequestResponse?.RequestId, newspaperService.ToString(), ipAddress);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.NEWSPAPER", outputRequest.ToSafeJson());
                logger.LogInformation($"ExNewspaper inputRequest:{outputRequest.ToSafeJson()}");
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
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

