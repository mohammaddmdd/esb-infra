using System;
using IPG.Gateway;
using System.Linq;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using IPG.Gateway.SwitchMessages;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Models.Transaction;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.IPG.Models.Switch
{
    public class ChargeCardSwitch : SwitchActionStrategy
    {
        public ChargeCardSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestChargeCard>();

                var bankName = dispatcherMessage.ApiOptions[SettingConst.MobileMerchantId];
                var ignoreCheckCardValuesByBankName = dispatcherMessage.ApiOptions[SettingConst.IgnoreCheckCardValuesByBankName]?.SplitString(",").ToList();

                await inputRequest.Validate(utilityManagments, bankName, ignoreCheckCardValuesByBankName);

                inputRequest.VoucherType = utilityManagments.GetVoucherType(inputRequest.VoucherType, inputRequest.Amount);
                inputRequest.Language.Set();
                if (inputRequest.Terminal == ModernTerminal.MobileGPRS || inputRequest.Terminal == ModernTerminal.MobileSMS)
                {
                    inputRequest.MerchantCode = dispatcherMessage.ApiOptions[SettingConst.MobileMerchantId];
                    inputRequest.TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MobileTerminalId];
                }
                //if (inputRequest.CardNumber.IsShetabCard(dispatcherMessage))
                //{
                //    var validList = dispatcherMessage.ApiOptions[SettingConst.GetVoucherAccessList]?.SplitString(",");
                //    if (!validList.Contains(inputRequest.Terminal.ToString()))
                //        throw new LocalException("GetVoucherDoesNotAllowedOnThisCard", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, inputRequest.Language), MessageResult.ServiceNotAllowedOnCard, nameof(inputRequest.CardNumber), inputRequest.CardNumber.ToCardNumDisplayFormat());
                //}

                if (inputRequest.Count > dispatcherMessage.ApiOptions[SettingConst.MaxChargeCount].ToSafeInt()) 
                    throw new LocalException("CountOfVouchersInvalid", MessageText.GetMessageText(MessageText.NOT_ALLOWED_CHARG_CARD_COUNT_CODE, inputRequest.Language), MessageResult.ErrorTransactionInvalid, nameof(inputRequest.Count), inputRequest.Count);
               
                var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);
                
                var outputRequest = ChargeCardMessage.Create(dispatcherMessage, logger, inputRequest);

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

                var tranObject = IpgTransaction.CreateChargeCard(outputRequest, inputRequest, logger, TransactionKind.ChargeCard, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                {
                    ExtraData = TransactionKind.ChargeCard.ToString()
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
            var outputRequest = dispatcherMessage.GetExtraValue<ChargeCardMessage>("outputRequest");
            var response = ChargeCardRM.FromXML(strResponse);
            var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);

            var result = ResultChargeCard.CreateDetail(message, outputRequest, response);

            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = result.RsCode;

            var transactionObject = (IpgTransaction)transaction.TransactionObject;

            transactionObject.UpdateChargeCard(result, response);
            transactionObject.SeqCounter = outputRequest.SeqCounter;

            return result.ToJson();
        }          
    }
}
