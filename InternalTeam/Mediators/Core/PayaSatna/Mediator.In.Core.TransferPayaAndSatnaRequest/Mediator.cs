//using Mediator.TransferPayaRequest.Helpers;
using Mediator.In.Core.TransferPayaAndSatnaRequest.Helpers;
using Mediator.In.Core.TransferPayaAndSatnaRequest.Models;
//using Mediator.TransferPayaRequest.Share;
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
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferPayaAndSatnaRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                await CommonHelper.CheckTransactionId(dispatcherMessage, requestManager, inputRequestModel);
                CommonHelper.CheckDestinationIban(inputRequestModel);

                dispatcherMessage.SetExtraValue("TransactionId", inputRequestModel.TransactionId);

                var tid = inputRequestModel.TransactionId;
                var checkTransResponse = await dispatcherMessage.GetTransactionIdVer02();
                if (!checkTransResponse.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTS", checkTransResponse.RsCode);
                tid = checkTransResponse.RequestTransactionId;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, tid);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CommonHelper.AddTranaction(dispatcherMessage, inputRequestModel);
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
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHSatnaRequestReturnVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (PayaSatnaAsyncTransaction)transaction.TransactionObject;

                if (deserializeResponse is ACHSatnaRequestReturnVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage, responseModel);                     
                        transactionObject.EndToEndId = responseModel?.AchSatnaRequestResultVO?.EndToEndId;
                        CommonHelper.SetTransactionObject(true, responseModel.errorMessage, message.RsCode.ToString(), message, transaction, transactionObject);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel?.errorMessage))
                        {
                            message.FaMessage = responseModel?.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage);
                        CommonHelper.SetTransactionObject(false, responseModel.errorMessage, responseModel.rsCode, message, transaction, transactionObject);
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage);
                    CommonHelper.SetTransactionObject(false, deserializeResponse.errorMessage, deserializeResponse.rsCode, message, transaction, transactionObject);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
