using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.In.Cms.GetOrganizationBonCardState.Models;
using Mediator.In.Cms.GetOrganizationBonCardState.Shared;

namespace Mediator.In.Cms.GetOrganizationBonCardState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(
                inputRequest,
                dispatcherMessage.ApiOptions[Consts.Username],
                dispatcherMessage.ApiOptions[Consts.Password]
                );

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.ContentType;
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


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                if (message.RsCode == (int)RsCodeType.SuccessResult)
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message,responseModel);
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.Message))
                        message.FaMessage = responseModel.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = Consts.appJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
        
    }
}
