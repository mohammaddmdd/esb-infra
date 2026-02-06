using System;
using System.Linq;
using Fanap.IPG.Common;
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

namespace Mediator.IPG.Models.Switch
{
    public class GetAccountInformationSwitch : SwitchActionStrategy
    {
        public GetAccountInformationSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            var inputRequest = strInputRequest.JsonDeserialize<InputRequestGetAccountInformation>();
            var apiOptions = dispatcherMessage.ApiOptions;

            //if (inputRequest.CardNumber.IsShetabCard(dispatcherMessage) && apiOptions[SettingConst.CheckShetabCards].ToSafeBool())
            //{
            //    if (apiOptions[SettingConst.ShetabCardAllowedForTransferToAccount].ToSafeBool())
            //    {
            //        string[] validList = apiOptions[SettingConst.IPGAccessList].ToSafeString().Split(',');
            //        if (!validList.Contains(inputRequest.Terminal.ToString()))
            //            throw new MediatorException("TransferToAccount does not allowed on this card", (int)RsCodeType.SourceCardNotAllowedTransferTrx);
            //    }
            //    else
            //        throw new MediatorException("TransferToAccount does not allowed on this card", (int)RsCodeType.SourceCardNotAllowedTransferTrx);
            //}

            if (!CommonUtility.CheckAccountNum(inputRequest.DestinationAccountNumber, apiOptions[SettingConst.AccountNumRegex]))
                throw new MediatorException("DestinationAccountNumberFormatIsWrong", (int)RsCodeType.IncorrectAccountNumber);

            var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

            var outputRequest = AccountInformationMessage.Create(dispatcherMessage, logger, inputRequest);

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

            outputRequest.TransactionId = getTransactionId.TransactionId;
            var outputRequestStr = outputRequest.ToXML(true);

            var tranObject = IpgTransaction.CreateGetAccountInformation(inputRequest, outputRequest, logger, TransactionKind.AccountInformation, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);
            dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
            {
                ExtraData = TransactionKind.AccountInformation.ToString()
            });

            dispatcherMessage.SetExtraValue("outputRequest", outputRequest);

            return outputRequestStr;
        }

        public override async Task<string> CreateResponse(string strResponse)
        {
            try
            {
                var outputRequest = dispatcherMessage.GetExtraValue<AccountInformationMessage>("outputRequest");
                var response = AccountInformationRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultGetAccountInformation.CreateDetail(message, outputRequest, response);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;

                transactionObject.UpdateGetAccountInformation(result, response);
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
