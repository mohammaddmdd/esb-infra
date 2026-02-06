using System;
using System.Threading.Tasks;
using Mediator.Ex.Hoda.StartAuth.Helpers;
using Mediator.Ex.Hoda.StartAuth.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Hoda.StartAuth.Helpers.HeaderHelper;


namespace Mediator.Ex.Hoda.StartAuth
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.ValidateAsync(requestManager, dispatcherMessage);

                var hashData = string.Concat(dispatcherMessage.ApiOptions["HodaSpPassword"], inputRequest.SpReqId).ToHashSha3512(logger);

                dispatcherMessage.MultipartContents = OutputRequest.Create(
                    dispatcherMessage.ApiOptions["HodaSpRestId"],
                    dispatcherMessage.ApiOptions["HodaSpPassword"],
                    inputRequest,
                    hashData);

                dispatcherMessage.ContentType = "multipart/form-data";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                if (dispatcherMessage.ApiOptions["HodaUseGsb"].ToSafeBool())
                {
                    var authHeader = $"{dispatcherMessage.ApiOptions["GsbServiceAuthUserName"]}:{dispatcherMessage.ApiOptions["GsbServiceAuthPassword"]}";
                    HeaderHelper.AddAuthHeader(dispatcherMessage, authHeader);
                }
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<HodaResponse>();
                if (response == null)
                    throw new MediatorException("HodaResponseIsNull", 0);

                var message = await requestManager.GetThirdPartyResultMessages("Hoda", response.Status);
                dispatcherMessage.EndPointResponse = Result.Create(message, dispatcherMessage.ApiOptions["HodaSpPassword"], response, logger).ToJson();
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
