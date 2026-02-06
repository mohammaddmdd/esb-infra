using System;
using System.Linq;
using IPG.Gateway;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using IPG.Gateway.SwitchMessages;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.Transaction;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

//ESBEX-2521
namespace Mediator.IPG.Models.Switch
{
    public class GetBalanceSwitch : SwitchActionStrategy
    {
        public GetBalanceSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) { }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            var inputRequest = strInputRequest.JsonDeserialize<InputRequestGetBalance>();

            var apiOptions = dispatcherMessage.ApiOptions;

            //if (inputRequest.CardNumber.IsShetabCard(dispatcherMessage) && apiOptions[SettingConst.CheckShetabCards].ToSafeBool())
            //{
            //    var validList = apiOptions[SettingConst.IPGAccessList].ToSafeString().Split(',');
            //    if (!validList.Contains(inputRequest.Terminal.ToString()))
            //    {
            //        throw new LocalException("GetBalance does not allowed on this card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, inputRequest.Language), MessageResult.ServiceNotAllowedOnCard, "cardNumber", inputRequest.CardNumber.ToCardNumDisplayFormat());
            //    }
            //}

            var bankName = apiOptions[SettingConst.IPGBankName];
            var ignoreCheckCardValuesByBankName = apiOptions[SettingConst.IgnoreCheckCardValuesByBankName]?.SplitString(",").ToList();
            await inputRequest.Validate(utilityManagments, bankName, ignoreCheckCardValuesByBankName);

            var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

            var outputRequest = GetBalanceMessage.Create(dispatcherMessage, logger, inputRequest);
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

            var tranObject = IpgTransaction.CreateGetbalance(inputRequest, outputRequest, logger, TransactionKind.GetBalance, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);
            dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
            {
                ExtraData = TransactionKind.GetBalance.ToString()
            });

            dispatcherMessage.SetExtraValue("outputRequest", outputRequest);

            return outputRequestStr;
        }

        public override async Task<string> CreateResponse(string strResponse)
        {
            try
            {
                var outputRequest = dispatcherMessage.GetExtraValue<GetBalanceMessage>("outputRequest");
                var response = GetBalanceRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultGetBalance.CreateDetail(message, outputRequest, response);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;

                transactionObject.UpdateGetBalance(result, response);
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
