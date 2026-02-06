using Apache.NMS;
using Mediator.Ex.Samat.NotSendingFacilityRepayment.Helpers;
using Mediator.Ex.Samat.NotSendingFacilityRepayment.Models;
using Mediator.Ex.Samat.NotSendingFacilityRepayment.Models.SubModels;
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
using System.Net;

namespace Mediator.Ex.Samat.NotSendingFacilityRepayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var requestType = 1;
                var body = Body.Create(inputRequest, requestType);
                var outputRequest = OutputRequest.Create(body.ToSafeJson(), "installmentpaysuspendrequest");

                logger.LogInformation($"UseSimulator:{dispatcherMessage.UseSimulator().ToSafeString()}");

                if (dispatcherMessage.RequestHeaders.Any(x=>x.Key.ToLower()== "useapp"))
                {
                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-ConnectionName"),
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest.ToSafeJson(),
                writeQueue: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-WriteQueue"),
                readQueue: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-ReadQueue"),
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-QueueUsername"),
                password: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-QueuePassword")
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                    {
                        new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                        new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReadQueue", CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-ReadQueue"))
                    };
                }
                else
                {
                    dispatcherMessage.EndPointModel.EndPointUri = "http://10.100.8.22:12111/NotSendingFacilityRepayments";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                }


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
                var statusCode = (int)dispatcherMessage.StatusCode;
                var successStatusCode = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Samat-NotSendingRepayment-SuccessStatusCodes").SplitString(",").ToList();

                if (successStatusCode.Any(x => x == statusCode.ToString()))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    var result = Result.Create(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", 4129);
                else
                {
                    var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()) ?? throw new MediatorException("SamatResponseIsNull", 4129);
                }


                dispatcherMessage.ContentType = "application/json";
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
