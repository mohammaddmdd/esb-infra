using System;
using System.Linq;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using IPG.Gateway.SwitchMessages;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Models.Transaction;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.IPG.Helper;

namespace Mediator.IPG.Models.Switch
{
    internal class TransferFromCardToAccountSwitch : SwitchActionStrategy
    {
        public TransferFromCardToAccountSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestTransferFromCardToAccount>();
                                
                var apiOptions = dispatcherMessage.ApiOptions;
                var accountNumRegex = apiOptions[SettingConst.AccountNumRegex];
                var invalidCharsInDesc = apiOptions[SettingConst.InvalidCharsInDesc];
                
                await inputRequest.Validate(utilityManagments, accountNumRegex);

                (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTransactionId", rsCode);

                inputRequest.TransferFromDesc = inputRequest.TransferFromDesc.ReplaceInvalidCharsInDescWithWhiteSpace(invalidCharsInDesc);
                inputRequest.TransferToDesc = inputRequest.TransferToDesc.ReplaceInvalidCharsInDescWithWhiteSpace(invalidCharsInDesc);

                var outputRequest = TransferToAccountMessage.Create(dispatcherMessage, logger, inputRequest);

                if (!string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && !string.IsNullOrWhiteSpace(inputRequest.TerminalCode) &&
                    inputRequest.MerchantCode != "0" && inputRequest.TerminalCode != "0"
                   )
                {
                    outputRequest.MerchantCode = inputRequest.MerchantCode;
                    outputRequest.TerminalCode = inputRequest.TerminalCode;
                }
                else
                {
                    outputRequest.MerchantCode = dispatcherMessage.ApiOptions[SettingConst.MyMerchantID];
                    outputRequest.TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
                }

                var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

                var outputRequestStr = outputRequest.ToXML(true);

                var tdesKey = apiOptions[SettingConst.TDESKey];
                var tranObject = IpgTransaction.Create(outputRequest, inputRequest, logger, TransactionKind.TransferToAccount, tdesKey);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                {
                    ExtraData = TransactionKind.TransferToAccount.ToString()
                });

                dispatcherMessage.SetExtraValue("outputRequest", outputRequest);
                return outputRequestStr;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (LocalException ex)
            {
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }

        public override async Task<string> CreateResponse(string strResponse)
        {
            try
            {
                var outputRequest = dispatcherMessage.GetExtraValue<TransferToAccountMessage>("outputRequest");
                var response = TransferToAccountRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);

                var result = ResultTransferFromCardToAccount.Create(message, outputRequest, response);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;

                transactionObject.UpdateTransferFromCardToAccount(result, response);
                transactionObject.SeqCounter = outputRequest.SeqCounter;

                return result.ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (LocalException ex)
            {
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }
    }
}
