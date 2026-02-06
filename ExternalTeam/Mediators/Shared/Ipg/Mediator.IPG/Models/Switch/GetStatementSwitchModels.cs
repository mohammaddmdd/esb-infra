using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IPG.Models.Transaction;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using Fanap.IPG.Common.Exceptions;
using IPG.Gateway.SwitchMessages;
using System.Threading.Tasks;
using Mediator.IPG.Shareds;
using System.Linq;
using System;

namespace Mediator.IPG.Models.Switch
{
    public class GetStatementSwitch : SwitchActionStrategy
    {
        public GetStatementSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) {}

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            var inputRequest = strInputRequest.JsonDeserialize<InputRequestGetStatement>();
            var apiOptions = dispatcherMessage.ApiOptions;

            (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
            if (!isSuccess)
                throw new MediatorException("InvalidTransactionId", rsCode);

            var bankName = apiOptions[SettingConst.IPGBankName];
            var ignoreCheckCardValuesByBankName = apiOptions[SettingConst.IgnoreCheckCardValuesByBankName]?.SplitString(",").ToList();

            await inputRequest.Validate(utilityManagments, bankName, ignoreCheckCardValuesByBankName);

            var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

            var outputRequest = GetStatementMessage.Create(dispatcherMessage, logger, inputRequest);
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

            var tranObject = IpgTransaction.CreateGetStatement(inputRequest, outputRequest, logger, TransactionKind.GetStatement, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);
            dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
            {
                ExtraData = TransactionKind.GetStatement.ToString()
            });

            dispatcherMessage.SetExtraValue("outputRequest", outputRequest);

            return outputRequestStr;
        }

        public override async Task<string> CreateResponse(string strResponse)
        {
            try
            {
                var outputRequest = dispatcherMessage.GetExtraValue<GetStatementMessage>("outputRequest");
                var response = GetStatementRM.FromXML(strResponse);

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultGetStatement.CreateDetail(message, outputRequest, response);

                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = result.RsCode;

                var transactionObject = (IpgTransaction)transaction.TransactionObject;

                transactionObject.UpdateGetStatement(result, response);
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
