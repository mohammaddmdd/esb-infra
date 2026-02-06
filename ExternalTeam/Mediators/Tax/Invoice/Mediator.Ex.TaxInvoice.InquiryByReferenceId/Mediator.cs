using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.TaxInvoice.InquiryByReferenceId.Shares;
using Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage?.EndPointResponse))
                    throw new MediatorException("TaxInvoiceResponseEmpty", (int)RsCodeType.InvalidServerResponse);

                dynamic response = null;
                Policy<dynamic>
                     .Handle<Exception>()
                     .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                     .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>());

                Message message;
                Result result;
                if (dispatcherMessage.IsSuccessStatusCode && response is List<Response> successResponse)
                {
                    var rsCode = successResponse != null && successResponse.Any() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.RecordNotFoundGeneral;
                    message = await requestManager.GetResultMessageByRsCode(rsCode);
                    result = Result.Create(message, successResponse);
                }
                else if (response is FailedResponse failedResponse && !string.IsNullOrEmpty(failedResponse.Error))
                {
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, failedResponse.Error, (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);
                    result = Result.Create(message);
                }
                else
                    throw new MediatorException("TaxInvoiceResponseInvalid", (int)RsCodeType.InvalidServerResponse);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
