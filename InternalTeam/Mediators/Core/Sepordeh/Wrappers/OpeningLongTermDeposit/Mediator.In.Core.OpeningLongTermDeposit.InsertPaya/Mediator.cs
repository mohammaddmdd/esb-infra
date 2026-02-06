using Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Helpers;
using  Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models;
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

namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                dispatcherMessage.SetExtraValue("PayaTransactionId", transactionId);
                dispatcherMessage.SetExtraValue("InputTransactionId", inputRequestModel.TransactionId);
                dispatcherMessage.SetExtraValue("InputAmount", inputRequestModel.Amount);
                var openDepositwithInterestResponse = dispatcherMessage.GetExtraValue<string>("OpenIncapableDepositResponse");
                var openDepositwithInterestRequest =  openDepositwithInterestResponse?.JsonDeserialize<OpenIncapableDepositResultModel>() ;
                var newIban = openDepositwithInterestRequest.ResultData.Iban;
                OutputRequestModel.CreatePayaRequestModel(dispatcherMessage, inputRequestModel, requestManager, transactionId, newIban);
                logger.LogInformation("TransferPublic/TransferPaya called");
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<PayaResponseModel>();
                if (!responseModel.IsSuccess || responseModel.RsCode == 804)
                {
                    dispatcherMessage.FlowState = false;

                    var tranObject = new ReverseTransactionModel
                    {
                        EsbRequestZone = dispatcherMessage.RequestResponse.EsbRequestZone,
                        RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
                        ModuleId = dispatcherMessage.RequestResponse.Module.Id,
                        ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id
                    };
                    var transactionId = dispatcherMessage.GetExtraValue<string>("OpenDepositTransactionId");
                    CommonHelpers.UpdateTransaction(dispatcherMessage, responseModel);
                    var transaction = new Transaction<ReverseTransactionModel>(transactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Reverse);
                    dispatcherMessage.Transactions.Add(transaction);
                }
                    
                else if(responseModel.IsSuccess)
                {
                    var OpenIncapableDepositResponse = dispatcherMessage.GetExtraValue<string>("OpenIncapableDepositResponse");
                    var OpenIncapableDepositRequest = !string.IsNullOrEmpty(OpenIncapableDepositResponse)
                    ? OpenIncapableDepositResponse.JsonDeserialize<OpenIncapableDepositResultModel>() : null;
                    CommonHelpers.UpdateTransaction(dispatcherMessage, responseModel);
                    var transactionId = dispatcherMessage.GetExtraValue<string>("InputTransactionId");
                    var inputAmount = dispatcherMessage.GetExtraValue<long>("InputAmount");

                    dispatcherMessage.EndPointResponse = ResultModel.Create(OpenIncapableDepositRequest, responseModel, transactionId, inputAmount).ToSafeJson();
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