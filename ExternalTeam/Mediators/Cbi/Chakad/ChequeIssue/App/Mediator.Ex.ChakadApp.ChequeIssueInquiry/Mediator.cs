using System;
using Apache.NMS;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models;
using Mediator.Ex.ChakadApp.ChequeIssueInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: "ChakadActiveMq",
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest.ToSafeJson(),
                writeQueue: dispatcherMessage.ApiOptions[MediatorConst.EsbReqInqToChakad],
                readQueue: dispatcherMessage.ApiOptions[MediatorConst.EsbResInqFromChakad],
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: false,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions[MediatorConst.QueueUsername],
                password: dispatcherMessage.ApiOptions[MediatorConst.QueuePassword]
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                Result result;
                if (response != null && response.Any() && response.Count > 0)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                    var sayadIds = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>().SayadIds;
                    var difference = sayadIds.Except(response.Select(x => x.SayadId));
                    response.AddRange(difference.Select(x => new Response() { SayadId = x }));
                    var groupResponse = response.GroupBy(s => s.SayadId).ToList();

                    result = Result.Set(message, groupResponse);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                    result = Result.Set(message);
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            catch (MediatorException)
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