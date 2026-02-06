using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Hoda.GetData.Shared;
using Mediator.Ex.Hoda.GetData.Models;
using Mediator.Ex.Hoda.GetData.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Hoda.GetData.Helpers.HeaderHelper;


namespace Mediator.Ex.Hoda.GetData
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(requestManager, dispatcherMessage);

                var hashData = string.Concat(
                    dispatcherMessage.ApiOptions[HodaGetDataConst.HodaSpPassword],
                    inputRequest.RefID,
                    inputRequest.SpReqId)
                    .ToHashSha3512(logger);

                dispatcherMessage.MultipartContents = OutputRequest.Create(inputRequest, hashData);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "multipart/form-data";

                if (dispatcherMessage.ApiOptions["HodaUseGsb"].ToSafeBool())
                {
                    var authHeader = $"{dispatcherMessage.ApiOptions["GsbServiceAuthUserName"]}:{dispatcherMessage.ApiOptions["GsbServiceAuthPassword"]}";
                    HeaderHelper.AddAuthHeader(dispatcherMessage, authHeader);
                }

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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("HodaResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                var message = await requestManager.GetThirdPartyResultMessages(HodaGetDataConst.SourceName, response.Status);
                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = HodaGetDataConst.JsonContentType;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
