using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Wallet.PurchaseComplete.Shared;
using Mediator.Ex.Wallet.PurchaseComplete.Models;
using Mediator.Ex.Wallet.PurchaseComplete.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.PurchaseComplete.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;

namespace Mediator.Ex.Wallet.PurchaseComplete
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var tokenWallet = dispatcherMessage.GetExtraValue<string>(WalletConst.TokenWallet);
                if (string.IsNullOrWhiteSpace(tokenWallet))
                    throw new MediatorException("TokenWalletIsNull", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions[WalletConst.HostKeyOption];
                inputRequest.Validate(walletHostKey);

                var outputRequest = OutputRequest.Create(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions[WalletConst.HostSignatureOption];
                var acceptVersion = dispatcherMessage.ApiOptions[WalletConst.AcceptVersionOption];

                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                var hasPureOption = dispatcherMessage.StaticValues.TryGetValue(WalletConst.IsPure, out var isPure);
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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                Result result;
                var rsCodePairs = dispatcherMessage.ApiOptions[WalletConst.RetryRsCodes].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                var hasPureOption = dispatcherMessage.StaticValues.TryGetValue(WalletConst.IsPure, out var isPure);

                if (retryStatusCodePair != null)
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? 0;
                    var message = await requestManager.GetResultMessageByRsCode(retryRsCode);
                    result = Result.Set(message);

                    UpdateTransaction(dispatcherMessage, message);
                    if (hasPureOption && !isPure.ToSafeBool())
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>(WalletConst.InputRequest);
                        CreateNotification(dispatcherMessage, inputRequest);
                    }
                    dispatcherMessage.AllowUpdateTranactionState = false;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("WalletResponseEmpty", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response?.Message?.Result == null)
                        throw new MediatorException("WalletResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(WalletConst.SourceName, response.Message.Result.ErrorCode.ToString());

                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response.Message.Result.ErrorDesc))
                        message.FaMessage = response.Message.Result.ErrorDesc;

                    if (hasPureOption && !isPure.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message);
                    else
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>(WalletConst.InputRequest);
                        if (!string.IsNullOrWhiteSpace(inputRequest?.TransactionId))
                            UpdateTransaction(dispatcherMessage, message);
                    }

                    result = Result.Set(message);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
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

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string tokenWallet, string hostKey, string hostSignature, string acceptVersion)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { WalletConst.ContentType, WalletConst.JsonContentType },
                { WalletConst.AcceptVersion, acceptVersion },
                { WalletConst.HostKey, hostKey },
                { WalletConst.Authorization, tokenWallet },
                { WalletConst.HostSignature, hostSignature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private async Task CreateTransaction(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            dispatcherMessage.SetExtraValue(WalletConst.InputRequest, inputRequest);
            PurchaseWalletTransaction transactionObject;
            if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
            {
                #region FillData

                var personalWalletAccountNo = dispatcherMessage.GetExtraValue<string>(WalletConst.WalletAccountNumber);
                var amount = dispatcherMessage.GetExtraValue<string>(WalletConst.Amount);
                var description = dispatcherMessage.GetExtraValue<string>(WalletConst.Description);
                var inquiryInputRequest = dispatcherMessage.GetExtraValue<string>(WalletConst.WalletAuthenticateTrust)?.JsonDeserialize<InquiryInputRequest>();

                inputRequest.Amount = amount;
                inputRequest.Description = description;
                inputRequest.MobileNo = inquiryInputRequest?.MobileNo;
                inputRequest.NationalCode = inquiryInputRequest?.NationalCode;
                inputRequest.PersonalWalletAccountNo = personalWalletAccountNo.Trim();

                #endregion

                var getTransaction = await dispatcherMessage.GetTransactionIdVer02();
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeType.WrongInputParameters);
                inputRequest.TransactionId = getTransaction.TransactionId;
                transactionObject = PurchaseWalletTransaction.Create(inputRequest, personalWalletAccountNo, amount, description);
            }
            else
            {
                dispatcherMessage.TransactionId = inputRequest.TransactionId;
                transactionObject = PurchaseWalletTransaction.Create(inputRequest);
            }

            var transaction = new Transaction<PurchaseWalletTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PurchaseWallet);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void CreateNotification(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest.ToSafeJson(),
                NotifKind = NotificationKind.PurchaseWallet,
                RetryCount = 0
            };

            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (PurchaseWalletTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = message.RsCode.ToString();
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
        }

        #endregion
    }
}
