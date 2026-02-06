using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Pod.PodPublicEntity.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Pod.PodPublicEntity.Helpers.HeaderHelper;

namespace Mediator.Ex.Pod.PodPublicEntity
{
    /// <summary>
    /// ESBDGT-622
    /// ایجاد هش یونیک
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.ValidateRequest();

                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.GetEndPoint() + OutputRequest.CreateUrl(inputRequest);
                HeaderHelper.Add(dispatcherMessage, "Authorization", $"Bearer {dispatcherMessage.ApiOptions["PodTinyLinkToken"]}");

                dispatcherMessage.SecondaryBodyBytes = new byte[0];
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 0);

                dispatcherMessage.EndPointResponse = response.Status == 200
                      ? Result.SetSuccessfulResult(await requestManager.GetResultMessageByRsCode(1), response).ToSafeJson()
                      : Result.SetFailedResult(await requestManager.GetThirdPartyResultMessages("PodTilin", response.Error), response).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
