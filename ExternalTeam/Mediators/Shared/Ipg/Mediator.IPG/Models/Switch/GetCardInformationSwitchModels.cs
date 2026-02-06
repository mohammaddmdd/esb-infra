using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Models.Transaction;
using Microsoft.Extensions.Logging;
using Fanap.IPG.Common.Exceptions;
using IPG.Gateway.SwitchMessages;
using System.Threading.Tasks;
using Mediator.IPG.Shareds;
using Fanap.IPG.Common;
using IPG.Gateway;
using System.Linq;
using System;
using Mediator.IPG.Helper;
using Mediator.IPG.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3676
namespace Mediator.IPG.Models.Switch
{
    public class GetCardInformationSwitch : SwitchActionStrategy
    {
        public GetCardInformationSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) { }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestGetCardInfo>();

                var bankName = dispatcherMessage.ApiOptions[SettingConst.IPGBankName];
                var ignoreCheckCardValuesByBankName = dispatcherMessage.ApiOptions[SettingConst.IgnoreCheckCardValuesByBankName]?.SplitString(",").ToList();

                await inputRequest.Validate(utilityManagments, bankName, ignoreCheckCardValuesByBankName);

                if (inputRequest.Terminal == ModernTerminal.MobileGPRS || inputRequest.Terminal == ModernTerminal.MobileSMS)
                {
                    inputRequest.MerchantCode = dispatcherMessage.ApiOptions[SettingConst.MobileMerchantId];
                    inputRequest.TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MobileTerminalId];
                }

                if ((string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && string.IsNullOrWhiteSpace(inputRequest.TerminalCode)) ||
                    (inputRequest.MerchantCode == "0" && inputRequest.TerminalCode == "0")
                   )
                {
                    inputRequest.MerchantCode = dispatcherMessage.ApiOptions[SettingConst.MyMerchantID];
                    inputRequest.TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
                }

                if (!dispatcherMessage.ApiOptions[SettingConst.AllowInBankTransfer].ToSafeBool() || inputRequest.DestinationCardNumber.IsShetabCard(dispatcherMessage))
                {
                    var validList = dispatcherMessage.ApiOptions[SettingConst.PayOrderAccessList].SplitString(",");
                    if (!validList.Contains(inputRequest.Terminal.ToString()))
                    {
                        //  var thisCard = db.Cards.FirstOrDefault(card => card.HashedCardNumber == cardnumber.ToHash512());
                        // if (thisCard == null || !thisCard.AllowedPayOrder) throw new LocalException("Card does not in db", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, uiLanguage), MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
                    }
                }

                var outputRequest = CardInformationMessage.Create(dispatcherMessage, logger, inputRequest);

                if (!string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && !string.IsNullOrWhiteSpace(inputRequest.TerminalCode) &&
                    inputRequest.MerchantCode != "0" && inputRequest.TerminalCode != "0"
                   )
                {
                    outputRequest.MerchantCode = inputRequest.MerchantCode;
                    outputRequest.TerminalCode = inputRequest.TerminalCode;
                }

                var useQueue = Config.Set();                
                dispatcherMessage.UserClaim = useQueue.ToSafeJson();

                var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

                outputRequest.TransactionId = getTransactionId.TransactionId;

                var outputRequestStr = outputRequest.ToXML(true);

                var tranObject = IpgTransaction.CreateCardInfo(outputRequest, inputRequest, logger, TransactionKind.CardInformation, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                {
                    ExtraData = TransactionKind.CardInformation.ToString()
                });

                dispatcherMessage.SetExtraValue("outputRequest", outputRequest);
                return outputRequestStr;
            }
            catch (MediatorException ex)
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
                var outputRequest = dispatcherMessage.GetExtraValue<CardInformationMessage>("outputRequest");
                var response = CardInformationRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);

                if (message.RsCode == (int)RsCodeType.Success)
                    await AddToRedis(outputRequest, message, response as CardInformationRM);

                var result = ResultCardInfo.Create(message, outputRequest, response as CardInformationRM);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;
                transactionObject.UpdateCardInfo(result);

                return result.ToJson();
            }
            catch (MediatorException ex)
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

        #region Private Methods

        private async Task AddToRedis(CardInformationMessage outputRequest, Message message, CardInformationRM response)
        {
            var redisKeyName = $"IpgCardInfo:{response.UnqReferenceNumber}";
            TimeSpan? expireTimeSpan = null;
            var expireTime = CommonHelpers.GetConfig(dispatcherMessage, SettingConst.TransDateExpireTime, true).ToSafeInt();
            if (expireTime > 0)
                expireTimeSpan = TimeSpan.FromSeconds(expireTime);

            var transDate = RedisData.Set(outputRequest.TransactionDate);

            await cacheService.SetAsync(redisKeyName, transDate.ToSafeJson(), expireTimeSpan);
        }

        public class Config
        {            
            public static Dictionary<string,string> Set()
            {
                return new Dictionary<string, string>
                {
                    { "UseQueue", "true" }
                };
            }
        }

        #endregion
    }
}
