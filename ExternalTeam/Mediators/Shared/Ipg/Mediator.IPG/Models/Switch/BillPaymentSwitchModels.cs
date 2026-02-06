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
    internal class BillPaymentSwitch : SwitchActionStrategy
    {
        public BillPaymentSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestBillPayment>();

                var apiOptions = dispatcherMessage.ApiOptions;
                var billIdMaxLength = apiOptions[SettingConst.BillIdMaxLength].ToSafeInt();
                var payIdMaxLength = apiOptions[SettingConst.PayIdMaxLength].ToSafeInt();
                var billPaymentAccessList = apiOptions[SettingConst.BillPaymentAccessList];
                var bankName = apiOptions[SettingConst.IPGBankName];
                var ignoreCheckCardValuesByBankName = apiOptions[SettingConst.IgnoreCheckCardValuesByBankName]?.SplitString(",").ToList();
                await inputRequest.Validate(dispatcherMessage, utilityManagments, bankName, ignoreCheckCardValuesByBankName, billIdMaxLength, payIdMaxLength, billPaymentAccessList);

                (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTransactionId", rsCode);

                inputRequest.Language.Set();

                if (!inputRequest.IsUndefinedBill && long.TryParse(string.Concat(inputRequest.PaymentIdentification.AsSpan(0, inputRequest.PaymentIdentification.Length - 5), "000"), out var amount))
                    inputRequest.Amount = amount;

                var outputRequest = BillPaymentMessage.Create(dispatcherMessage, logger, inputRequest, dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder]);

                if (inputRequest.IsUndefinedBill ||
                    (!string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && !string.IsNullOrWhiteSpace(inputRequest.TerminalCode) &&
                    inputRequest.MerchantCode != "0" && inputRequest.TerminalCode != "0"
                    )
                   )
                {
                    outputRequest.MerchantCode = inputRequest.MerchantCode;
                    outputRequest.TerminalCode = inputRequest.TerminalCode;
                }

                if (
                    (string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && string.IsNullOrWhiteSpace(inputRequest.TerminalCode)) ||
                    (inputRequest.MerchantCode == "0" && inputRequest.TerminalCode == "0")
                   )
                {
                    outputRequest.MerchantCode = apiOptions[SettingConst.MyMerchantID];
                    outputRequest.TerminalCode = apiOptions[SettingConst.MyTerminalID];
                }

                var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

                var outputRequestStr = outputRequest.ToXML(true);

                var tdesKey = apiOptions[SettingConst.TDESKey];
                var tranObject = IpgTransaction.Create(outputRequest, inputRequest, logger, TransactionKind.BillPayment, tdesKey);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                {
                    ExtraData = TransactionKind.BillPayment.ToString()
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
                var outputRequest = dispatcherMessage.GetExtraValue<BillPaymentMessage>("outputRequest");
                var response = BillPaymentRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultBillPayment.Create(message, outputRequest, response);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;

                transactionObject.UpdateBillPayment(result, response);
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
