using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Wallet.CompleteDeCharge.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Wallet.CompleteDeCharge.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.CompleteDeCharge.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;

namespace Mediator.Ex.Wallet.CompleteDeCharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var tokenWallet = dispatcherMessage.GetExtraValue<string>("TokenWallet");
                if (string.IsNullOrWhiteSpace(tokenWallet))
                    throw new MediatorException("TokenWalletIsNull", 0);

                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions["Ex-Wallet-HostKey"];
                inputRequest.Validate(walletHostKey);

                var outputRequest = OutputRequest.Set(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions["Ex-Wallet-HostSignature"];
                var acceptVersion = dispatcherMessage.ApiOptions["Ex-Wallet-AcceptVersion"];

                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                var hasPureOption = dispatcherMessage.StaticValues.TryGetValue("Ex-Wallet-IsPure", out var isPure);
                if (hasPureOption && !isPure.ToSafeBool())
                    await CreateTransaction(dispatcherMessage, inputRequest);
                else
                    if (!string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                    await CreateTransaction(dispatcherMessage, inputRequest);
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
                Result result;
                var rsCodePairs = dispatcherMessage.ApiOptions["Ex-Wallet-RetryRsCodes"].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                var hasPureOption = dispatcherMessage.StaticValues.TryGetValue("Ex-Wallet-IsPure", out var isPure);

                if (retryStatusCodePair != null)
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? 0;
                    var message = await requestManager.GetResultMessageByRsCode(retryRsCode);
                    result = Result.Set(message);

                    UpdateTransaction(dispatcherMessage, message);
                    if (hasPureOption && !isPure.ToSafeBool())
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                        CreateNotification(dispatcherMessage, inputRequest);
                    }
                    dispatcherMessage.AllowUpdateTranactionState = false;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("WalletResponseIsNullOrEmpty", 4129);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response?.Message?.Result == null)
                        throw new MediatorException("WalletResultIsNull", 4129);

                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("Wallet", response.Message.Result.ErrorCode.ToString(), 4129, 0);

                    if (message.RsCode == 4129 && !string.IsNullOrEmpty(response.Message.Result.ErrorDesc))
                        message.FaMessage = response.Message.Result.ErrorDesc;

                    if (dispatcherMessage.StaticValues.TryGetValue("Ex-Wallet-UseWalletErrorDesc", out var UseWalletErrorDesc) && UseWalletErrorDesc.ToSafeString().SplitString(",").Any(response.Message.Result.ErrorCode.ToSafeString().Contains))
                        message.FaMessage = response.Message.Result.ErrorDesc;

                    if (hasPureOption && !isPure.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message);
                    else
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                        if (!string.IsNullOrWhiteSpace(inputRequest?.TransactionId))
                            UpdateTransaction(dispatcherMessage, message);
                    }

                    result = Result.Set(message);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string tokenWallet, string hostKey, string hostSignature, string acceptVersion)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { "Content-Type", "Application/json" },
                { "Accept-Version", acceptVersion },
                { "HostKey", hostKey },
                { "Authorization", tokenWallet },
                { "HostSignature", hostSignature }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }        

        private async Task CreateTransaction(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            DechargeWalletTransaction transactionObject;
            dispatcherMessage.SetExtraValue("InputRequest", inputRequest);
            if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
            {
                #region FillData

                var personalWalletAccountNo = dispatcherMessage.GetExtraValue<string>("Ex-Wallet-WalletAccountNumber");
                var amount = dispatcherMessage.GetExtraValue<string>("Ex-Wallet-Amount");
                var description = dispatcherMessage.GetExtraValue<string>("Ex-Wallet-Description");
                var inquiryInputRequest = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.EX.WALLET.WALLETAUTHENTICATETRUST")?.JsonDeserialize<InquiryInputRequest>();

                inputRequest.Amount = amount;
                inputRequest.Description = description;
                inputRequest.MobileNo = inquiryInputRequest?.MobileNo;
                inputRequest.NationalCode = inquiryInputRequest?.NationalCode;
                inputRequest.PersonalWalletAccountNo = personalWalletAccountNo.Trim();

                #endregion

                var getTransaction = await dispatcherMessage.GetTransactionIdVer02();
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", 1038);
                inputRequest.TransactionId = getTransaction.TransactionId;

                transactionObject = DechargeWalletTransaction.Create(inputRequest, personalWalletAccountNo, amount, description);                
            }
            else
            {
                dispatcherMessage.TransactionId = inputRequest.TransactionId;
                transactionObject = DechargeWalletTransaction.Create(inputRequest);                
            }

            var transaction = new Transaction<DechargeWalletTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.DechargeWallet);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void CreateNotification(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest.ToSafeJson(),
                NotifKind = NotificationKind.DechargeWallet,
                RetryCount = 0
            };

            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }
        
        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (DechargeWalletTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = message.RsCode.ToString();
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
        }

        #endregion
    }
}