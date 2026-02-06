using Apache.NMS;
using Mediator.In.Satna.TransferSatna.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MBSModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Satna.TransferSatna
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransferSatnaRequest>();
                var requestTransferSatnaValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.SATNA.TRANSFERSATNA.FINDCUSTOMERINFOS");
                var requestTransferSatna = requestTransferSatnaValue?.JsonDeserialize<ResponseModelSearchCustomerByNumber>();

                if (requestTransferSatna != null)
                {
                    var SearchCustomerByNumberResultData = requestTransferSatna.ResultData;

                    requestItem.RecieverName = string.IsNullOrEmpty(requestItem.RecieverName) ? SearchCustomerByNumberResultData?.Name : requestItem.RecieverName;
                    requestItem.RecieverLastname = string.IsNullOrEmpty(requestItem.RecieverLastname) ? SearchCustomerByNumberResultData?.LastName : requestItem.RecieverLastname;
                    requestItem.SenderNationalCode = string.IsNullOrEmpty(requestItem.SenderNationalCode) ? SearchCustomerByNumberResultData?.NationalCode : requestItem.SenderNationalCode;
                    requestItem.SenderPostalCode = string.IsNullOrEmpty(requestItem.SenderPostalCode) ? SearchCustomerByNumberResultData?.PostalCode : requestItem.SenderPostalCode;
                    requestItem.SenderShahabCode = string.IsNullOrEmpty(requestItem.SenderShahabCode) ? SearchCustomerByNumberResultData?.Shahab : requestItem.SenderShahabCode;
                }

                var outputRequestModel = OutputRequestModel.CreateRequestModel(requestItem, dispatcherMessage, logger);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.ApiOptions["ESB-Satna-QueueConnectionName"],
                    connectionUriString: dispatcherMessage.GetEndPoint(),
                    content: outputRequestModel,
                    writeQueue: "RegisterC2CIn2",
                    readQueue: "RegisterC2COut2",
                    isAsync: false,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: true,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: dispatcherMessage.ApiOptions["ESB-Satna-QueueUsername"],
                    password: dispatcherMessage.ApiOptions["ESB-Satna-QueuePassword"],
                    extraData: null,
                    sendNmsReplyTo: true,
                    priority: MsgPriority.VeryHigh);

                dispatcherMessage.QueueRequest.properties = new()
                {
                    new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<NewSatnaResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Set(responseModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}

