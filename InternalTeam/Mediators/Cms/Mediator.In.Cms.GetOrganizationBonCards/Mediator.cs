using Mediator.In.Cms.GetOrganizationBonCards.Models;
using Mediator.In.Cms.GetOrganizationBonCards.Validaitor;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Cms.GetOrganizationBonCards
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (!string.IsNullOrEmpty(request.CardNumber))
                    CardNumberValidator.CheckBankNameAndSendRequest(dispatcherMessage, request.CardNumber);

                var username = dispatcherMessage.ApiOptions[Consts.Username];
                var password = dispatcherMessage.ApiOptions[Consts.Password];

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(request, username, password);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (MediatorException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnHandeledMediatorExc", ex);
                throw new MediatorException("UnHandeledMediatorExc", 0);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(response.rsCode, response.inputData);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.CreateSuccess(response, message);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.CreateFailed(message, response.message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutflowExc", ex);
                throw new MediatorException("OutflowExc", 0);
            }
        }
    }
}
