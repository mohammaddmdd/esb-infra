using Mediator.In.Cms.IssueOrExtendCreditCard.Models;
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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Cms.IssueOrExtendCreditCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(requestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/plain";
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
                dynamic deserializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<IssueOrExtendCreditCardResponseModel>());

                if (deserializedResult is IssueOrExtendCreditCardResponseModel issueOrExtendCreditCardResponseModel)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(issueOrExtendCreditCardResponseModel.RsCode, issueOrExtendCreditCardResponseModel.InputData);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                        ResultModel.Set(true, message.FaMessage, message.RsCode, issueOrExtendCreditCardResponseModel.CardAccountState) :
                        ResultModel.Set(false, issueOrExtendCreditCardResponseModel.Message, message.RsCode);
                }
                else
                {
                    var responseModel = deserializedResult as ResponseModel;
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Metohds 
        private Dictionary<string, string> GenerateQueryStringRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            return new Dictionary<string, string>
             {
                   { "serviceName","issueOrExtendCreditCard"},
                   { "userName", username},
                   { "password",password},
                   { "cardPAN", requestModel.CardPAN },
                   { "nationalId", requestModel.NationalId },
                   { "fileNumber", requestModel.FileNumber },
                   { "branchCode", requestModel.BranchCode },
                   { "oldCardPAN", requestModel.OldCard },
                   { "requestType", requestModel.RequestType },
                   { "issueDate", requestModel.IssueDate },
                   { "issueTime", requestModel.IssueTime },
                   { "expireDate", requestModel.ExpireDate },
                   { "requestCause", requestModel.RequestCause },
             };
        }
        #endregion
    }
}
