using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Wallet.TransferComplete.Shared;
using Mediator.Ex.Wallet.TransferComplete.Models;
using Mediator.Ex.Wallet.TransferComplete.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.TransferComplete.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;

namespace Mediator.Ex.Wallet.TransferComplete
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
                if (string.IsNullOrWhiteSpace(body))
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

                var usePureOption = dispatcherMessage.StaticValues.TryGetValue(WalletConst.IsPure, out var IsPure);

                if (usePureOption && !IsPure.ToSafeBool())
                {
                    dispatcherMessage.SetExtraValue(WalletConst.InputRequest, inputRequest);
                    await CreateTransferTransaction(dispatcherMessage, requestManager, inputRequest);
                }
                else if (!string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                {
                    dispatcherMessage.SetExtraValue(WalletConst.InputRequest, inputRequest);
                    await CreateTransferTransaction(dispatcherMessage, requestManager, inputRequest);
                }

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
                Message message;
                IResult result;

                Response response = null;

                var usePure = dispatcherMessage.StaticValues.TryGetValue(WalletConst.IsPure, out var isPure);

                var rsCodePairs = dispatcherMessage.ApiOptions[WalletConst.RetryRsCodes].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);

                if (retryStatusCodePair != null)
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? 0;
                    message = await requestManager.GetResultMessageByRsCode(retryRsCode);
                    result = Result.Create(message);

                    UpdateTransaction(dispatcherMessage, message);
                    if (usePure && !isPure.ToSafeBool())
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                        CreateNotification(dispatcherMessage, inputRequest);
                    }
                    dispatcherMessage.AllowUpdateTranactionState = false;


                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("WalletResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response?.Message?.Result is null)
                        throw new MediatorException("WalletResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(WalletConst.SourceName, response.Message.Result.ErrorCode.ToString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);

                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response.Message.Result.ErrorDesc))
                        message.FaMessage = response.Message.Result.ErrorDesc;

                    if (usePure && !isPure.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message);
                    else
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                        if (!string.IsNullOrWhiteSpace(inputRequest?.TransactionId))
                            UpdateTransaction(dispatcherMessage, message);
                    }
                }

                result = Result.Create(message);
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


        private void CreateNotification(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var transactionObj = TransferWalletNotifTransaction.Create(dispatcherMessage.TransactionId, inputRequest.ToSafeJson());

            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private async Task CreateTransferTransaction(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest inputRequest)
        {
            var transferInputRequest = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{WalletConst.TransferOrderMediatorName}")?.JsonDeserialize<TransferInputRequest>();

            WalletTransaction transactionObject;

            if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
            {
                var authenticateTrustInputRequest = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{WalletConst.AuthTrustMediatorName}")?.JsonDeserialize<AuthenticateTrustInputRequest>();
                inputRequest.Set(authenticateTrustInputRequest, transferInputRequest);

                var getTransaction = await dispatcherMessage.GetTransactionIdVer02();

                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeType.WrongInputParameters);
                else
                    inputRequest.TransactionId = getTransaction.TransactionId;

                transactionObject = WalletTransaction.Create(inputRequest, transferInputRequest);
            }
            else
            {
                dispatcherMessage.TransactionId = inputRequest.TransactionId;
                transactionObject = WalletTransaction.Create(inputRequest);
            }


            var transaction = new Transaction<WalletTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.TransferWallet);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (WalletTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = response?.Message?.Result?.ErrorCode.ToString();
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
        }
        #endregion
    }
}
