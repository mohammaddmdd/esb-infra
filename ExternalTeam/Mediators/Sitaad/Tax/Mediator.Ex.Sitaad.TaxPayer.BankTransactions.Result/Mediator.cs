using System;
using Apache.NMS;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Shared;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.SITAAD.TAXPAYER.BANKTRANSACTIONS")?.JsonDeserialize<EsbResponse>();
                inputRequest.ResultData.Claim = dispatcherMessage.GetExtraValue<string>("TaxPayerClaim")?.JsonDeserialize<TaxRequestClaim>();

                var message = await requestManager.GetResultMessageByRsCode(1);
                var endPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = new List<EsbResponse> { inputRequest }
                };

                var esbProgressTime = (DateTime.Now - dispatcherMessage.RequestResponse.RequestDateTime).TotalMilliseconds;

                var queueResponse = QueueResponseMessageModel.Create(dispatcherMessage, endPointResponse, esbProgressTime);


                var delayTime = dispatcherMessage.ApiOptions["Ex-SitaadTax-DelayTime"].ToSafeInt();
                if (delayTime > 0)
                    await Task.Delay(delayTime);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: "TmsActiveMq",
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: queueResponse.ToJsonWithSafeTime(),
                writeQueue: dispatcherMessage.ApiOptions[MediatorConst.EsbResToTms],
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
    }
}