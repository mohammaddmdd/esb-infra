using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.ChequeIssue.App.Callback.Models;
using Mediator.Ex.Chakad.ChequeIssue.App.Callback.Helpers;
using static Mediator.Ex.Chakad.ChequeIssue.App.Callback.Models.BodyOutputRequest;

//ESBEX-3098
namespace Mediator.Ex.Chakad.ChequeIssue.App.Callback
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var queryString = dispatcherMessage.RequestResponse?.RequestUri?.Query?.Trim('?');

                if (string.IsNullOrWhiteSpace(queryString))
                    throw new MediatorException("QueryStringIsNull", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<DigitalSignatureInputRequest>();
                inputRequest.Validate();

                var splittedQueryString = queryString.SplitString("&");
                var trackingCode = splittedQueryString[0];
                var idCode = splittedQueryString[1];
                var sindate = !string.IsNullOrWhiteSpace(inputRequest.Sign_Date) ? inputRequest.Sign_Date : dispatcherMessage.RequestResponse.RequestDateTime.ToSafeString().ToPersianDateWithFormat("yyyyMMddHHmmss");
                var content = OutputRequest.Create(trackingCode, idCode, inputRequest.Signature, sindate);

                var output = ChakadOutputRequest.Create(content, "SsoSignature");

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-ConnectionName"),
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: output.ToSafeJson(),
                writeQueue: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-WriteQueue"),
                readQueue: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-ReadQueue"),
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-QueueUsername"),
                password: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-QueuePassword")
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReplyQueueName", CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssueCallbackApp-ReadQueue"))
                };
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    throw new MediatorException("EndPointResponse is null", 0);
                }
                var endpoint = dispatcherMessage.EndPointResponse.ToSafeString();
            }
            catch (MediatorException)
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