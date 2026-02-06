using Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Helpers;
using Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                //inputRequestModel.ValidateListCount();

                dispatcherMessage.SetExtraValue("OpenDepositTransactionId", inputRequestModel.TransactionId);
                var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02();
                if (!getTransactionModel.IsSuccess)
                {
                    throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
                }

                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateOpenDepositwithInterestRequestModel(dispatcherMessage, inputRequestModel, getTransactionModel.RequestTransactionId).ToSafeJson().ConvertToBytes();
                logger.LogInformation("CoreDeposit/OpenIncapableDeposit called");
                await CommonHelpers.AddTransaction(dispatcherMessage, inputRequestModel);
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<OpenIncapableDepositResultModel>();

                if (responseModel.RsCode == 804 || responseModel.RsCode == 805)
                {
                    dispatcherMessage.FlowState = false;
                    CommonHelpers.UpdateTransaction(dispatcherMessage, responseModel, responseModel.RsCode, responseModel.Message);


                    var tranObject = new ReverseTransactionModel
                    {
                        EsbRequestZone = dispatcherMessage.RequestResponse.EsbRequestZone,
                        RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
                        ModuleId = dispatcherMessage.RequestResponse.Module.Id,
                        ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id
                    };
                    var transactionId = dispatcherMessage.GetExtraValue<string>("OpenDepositTransactionId");
                    var transaction = new Transaction<ReverseTransactionModel>(transactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Reverse);
                    dispatcherMessage.Transactions.Add(transaction);
                }

                else if (responseModel.IsSuccess)
                {
                    dispatcherMessage.SetExtraValue("OpenIncapableDepositResponse", dispatcherMessage.EndPointResponse);
                    var payaTransactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                    CommonHelpers.UpdateTransaction(dispatcherMessage, responseModel, responseModel.RsCode, responseModel.Message, payaTransactionId);
                    CommonHelpers.AddNotificationTransaction(dispatcherMessage, responseModel);
                }
                else if (!responseModel.IsSuccess)
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = ResultModel.CreateFailedResult(responseModel).ToSafeJson();
                    CommonHelpers.UpdateTransaction(dispatcherMessage, responseModel, responseModel.RsCode, responseModel.Message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}