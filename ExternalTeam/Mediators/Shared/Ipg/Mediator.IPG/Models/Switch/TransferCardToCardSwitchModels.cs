using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.Shareds;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using Fanap.IPG.Common;
using IPG.Gateway;
using Fanap.IPG.Common.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.IPG.Models.Transaction;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Helper;
using System.Text.Json;
using Mediator.IPG.Models.SubModels;
using Newtonsoft.Json.Linq;

namespace Mediator.IPG.Models.Switch
{
    public class TransferCardToCardSwitch : SwitchActionStrategy
    {
        public TransferCardToCardSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) { }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestTransferCardToCard>();
                await inputRequest.Validate(utilityManagments);

                var invalidCharsInDesc = dispatcherMessage.ApiOptions[SettingConst.InvalidCharsInDesc];
                inputRequest.TransferFromDesc = inputRequest.TransferFromDesc.ReplaceInvalidCharsInDescWithWhiteSpace(invalidCharsInDesc);
                inputRequest.TransferToDesc = inputRequest.TransferToDesc.ReplaceInvalidCharsInDescWithWhiteSpace(invalidCharsInDesc);

                if (inputRequest.SourceCardNumber.IsShetabCard(dispatcherMessage))
                {
                    //if (dispatcherMessage.ApiOptions[SettingConst.AllowThirdPartyTransfer].ToSafeBool())
                    //    return ThirdPartyTransferToCard(cardnumber, pin2, cvv2, expireMonth, expireYear, desCardNumer, amount, clientIP, terminal, authorizeRefrenceNum, transactionId);
                    //
                    //throw new LocalException("Service not allowed on card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, UiLanguages.Fa), MessageResult.ServiceNotAllowedOnCard, "srcCardNumber", cardnumber.ToCardNumDisplayFormat());
                }

                var outputRequest = PayOrderMessage.Create(dispatcherMessage, logger, inputRequest);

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

                var ipgReferenceNumber = dispatcherMessage.GetExtraValue<string>("IPGReferenceNumber");
                if (!string.IsNullOrWhiteSpace(ipgReferenceNumber))
                {
                    outputRequest.ReferenceNumber = ipgReferenceNumber;
                }
                else
                {
                    if (inputRequest.AuthorizeRefNumber != "0")
                        outputRequest.ReferenceNumber = inputRequest.AuthorizeRefNumber;
                }

                var useQueue = Config.Set();
                dispatcherMessage.UserClaim = useQueue.ToSafeJson();

                var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

                outputRequest.TransactionId = getTransactionId.TransactionId;

                var outputRequestStr = outputRequest.ToXML(true);

                var tranObject = IpgTransaction.CreateCardTransfer(outputRequest, inputRequest, logger, TransactionKind.PayOrder, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                {
                    ExtraData = TransactionKind.PayOrder.ToString()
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
                var outputRequest = dispatcherMessage.GetExtraValue<PayOrderMessage>("outputRequest");
                var response = PayOrderRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);

                if (message.RsCode == (int)RsCodeType.Success)
                    await GetFromRedis(outputRequest, response as PayOrderRM);

                var result = ResultTransferCard.Create(message, outputRequest, response as PayOrderRM);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;
                transactionObject.UpdateTransferCard(result);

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

        private async Task GetFromRedis(PayOrderMessage outputRequest, PayOrderRM response)
        {
            var redisKeyName = $"IpgCardInfo:{response.UnqReferenceNumber}";
            var redisDataObj = await cacheService.GetKey<string>(redisKeyName);

            if (!string.IsNullOrWhiteSpace(redisDataObj))
            {
                var redisData = redisDataObj.JsonDeserialize<RedisData>();
                outputRequest.TransactionDate = redisData.TransDate;
            }
        }

        public class Config
        {
            public static Dictionary<string, string> Set()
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
