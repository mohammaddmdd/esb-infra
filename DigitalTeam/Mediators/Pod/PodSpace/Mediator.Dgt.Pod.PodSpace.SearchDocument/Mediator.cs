using Mediator.Dgt.Pod.PodSpace.SearchDocument.Helpers;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                if (string.IsNullOrWhiteSpace(inputRequest.Token))
                    inputRequest.Token = dispatcherMessage.ApiOptions["Dgt-PodSpaceSearchDocument-Authorization"];

                inputRequest.ValidateToken();
                inputRequest.SetSizeDefaultValue(dispatcherMessage.ApiOptions["Dgt-PodSpaceSearchDocument-Size"].ToSafeInt());
                inputRequest.SetStartDefaultValue(dispatcherMessage.ApiOptions["Dgt-PodSpaceSearchDocument-Start"].ToSafeInt());

                var header = new Dictionary<string, string>
                {
                    { "Authorization", $"Bearer {inputRequest.Token}"}
                };
                CommonHelper.AddOnNotNull(header, "Branch-Id", inputRequest.BranchId);

                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.SecondaryBodyBytes = inputRequest.MetaQuery.ToSafeJson().ConvertToBytes();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SearchDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message;
                bool isSuccess = response.Status.ToSafeInt() == (int)HttpStatusCode.OK;
                if (isSuccess)
                {
                    if (response.Result?.List == null || !response.Result.List.Any())
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodSpaceSource", response.Status.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues["SearchDocumentDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.Status.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, isSuccess, response, logger).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}