using Mediator.In.Core.DoPayment.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.DoPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.DOPAYMENT.START").JsonDeserialize<InputRequestModel>();
                inputRequestModel.TransactionId = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().TransactionId;
                dispatcherMessage.SetExtraValue("TransactionId", inputRequestModel.TransactionId);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                Message message;

                await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                var transactionId = dispatcherMessage.GetExtraValue<string>("TransactionId");
                var transaction = new Transaction()
                {
                    TransactionId = transactionId,
                    ClientId = dispatcherMessage.ClientId,
                    DataKind = (int)TransactionKind.GroupPaymentUpdateTransaction
                };

                if (deserializedResult is ResponseModel result)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);

                    if (message.RsCode == 1)
                    {
                        result.Identifier = string.IsNullOrEmpty(result.Identifier) ? transactionId: result.Identifier;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, result);

                        transaction.State = (int)TransactionState.Verified;
                        transaction.RsCode = message.RsCode;
                        transaction.TransactionObject = new GroupPaymentTransaction()
                        {
                            TransactionId = transactionId,
                            ProgressState = ProgressState.Done,
                            Message = message.FaMessage,
                            IsSuccess = message.RsCode == 1,
                            RsCode = message.RsCode

                        };
                        dispatcherMessage.Transactions.Add(transaction);
                    }
                    else if (message.RsCode == 4500)
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                  
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(result.ErrorMessage) ? message.FaMessage : result.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        transaction.State = (int)TransactionState.Failed;
                        transaction.RsCode = message.RsCode;
                        transaction.TransactionObject = new GroupPaymentTransaction()
                        {
                            TransactionId = transactionId,
                            ProgressState = ProgressState.Failed,
                            Message = message.FaMessage,
                            IsSuccess = message.RsCode == 1,
                            RsCode = message.RsCode
                        };
                        dispatcherMessage.Transactions.Add(transaction);
                    }
                }
                else
                {
                    var generalResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalResult.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalResult.errorMessage) ? message.FaMessage : generalResult.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                    transaction.RsCode = message.RsCode;
                    transaction.State = (int)TransactionState.Failed;
                    transaction.TransactionObject = new GroupPaymentTransaction()
                    {
                        TransactionId = transactionId,
                        ProgressState = ProgressState.Failed,
                        Message = message.FaMessage,
                        IsSuccess = message.RsCode == 1,
                        RsCode = message.RsCode
                    };
                    dispatcherMessage.Transactions.Add(transaction);
                }
               

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
