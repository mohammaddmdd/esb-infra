using Fanap.IPG.Common;
using Fanap.IPG.Common.Exceptions;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.DbLayer.Services;
using Mediator.IPG.Helper;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Models.Transaction;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.IPG.Models.Switch
{
    public class ReverseSwitch : SwitchActionStrategy
    {
        private readonly TerminalServices terminalService;
        private readonly IpgTransactionServices ipgTransactionService;

        public ReverseSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
            terminalService = new TerminalServices(dispatcherMessage, logger, requestManager, cacheService);
            ipgTransactionService = new IpgTransactionServices(dispatcherMessage, logger, requestManager, cacheService);
        }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestReverse>();

                var sendDestCommandIDToSW = dispatcherMessage.ApiOptions[SettingConst.SendDestCommandIDToSW].ToSafeBool();
                inputRequest.Validate(sendDestCommandIDToSW);

                if (sendDestCommandIDToSW && inputRequest.DestCommandID.ToSafeInt() != 0)
                    inputRequest.DestCommandID = inputRequest.DestCommandID.ToSafeInt() + 1000;

                var outputRequest = new SwitchReverseStrategyFactory(dispatcherMessage, logger, requestManager, cacheService).Create(inputRequest.TransKind.GetValueOrDefault());

                if (outputRequest is null)
                    throw new MediatorException("TransKindInvalid", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { CommonHelpers.GetErrorItem((int)RsCodeType.SignSentParameterIsWrong, nameof(inputRequest.TransKind), inputRequest.TransKind) });

                if (!string.IsNullOrEmpty(inputRequest.TransactionId) && !inputRequest.FromJob)
                {                   
                    var checkTrx = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (!checkTrx.IsExists)
                        throw new MediatorException("InputTrxIdNotFound", checkTrx.RsCode);
                    
                    if (checkTrx.IsSuccess && checkTrx.Response.State == TransactionState.Reversed)
                        throw new MediatorException("InputTrxIdSuccessBefore", checkTrx.RsCode);

                    inputRequest = await GetDataByTrxId(inputRequest);
                }
                             
                outputRequest = GenerateReverseMessage(outputRequest, inputRequest, dispatcherMessage.ApiOptions[SettingConst.TDESKey]);
                var outputRequestStr = outputRequest.ToXML(true);

                dispatcherMessage.SetExtraValue("outputRequest", outputRequest);

                var tranObject = IpgTransaction.CreateReverse(inputRequest, outputRequest, logger, inputRequest.TransKind.GetValueOrDefault(), dispatcherMessage.ApiOptions[SettingConst.TDESKey]);

                dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.IpgReverse)
                {
                    ExtraData = inputRequest.TransKind.ToString()
                });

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
            var outputRequest = dispatcherMessage.GetExtraValue<ReverseMessage>("outputRequest");
            var response = ReturnMessage.FromXML(strResponse);

            if (response is null)
                throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);

            var result = ResultReverse.Create(message, outputRequest, response);

            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = result.RsCode;

            var transactionObject = (IpgTransaction)transaction.TransactionObject;
            transactionObject.UpdateReverse(result);

            return result.ToJson();
        }

        #region PrivateMethods

        private async Task<InputRequestReverse> GetDataByTrxId(InputRequestReverse input)
        {
            var ipgTrx = (await ipgTransactionService.GetByTrxId(input.TransactionId)).FirstOrDefault();

            if (ipgTrx is null)
                throw new MediatorException("TrxNotFoundIPGTrx", (int)RsCodeType.ErrorTransactionInvalid);

            input.ReferenceNumber = ipgTrx.ReferenceNumber;
            input.TransactionDate = ipgTrx.TransactionDate;
            input.SeqCounter = ipgTrx.SeqCounter;
            input.CardNumber = ipgTrx.EncryptCardNumber;
            input.TerminalCode = ipgTrx.TermId;
            input.MerchantCode = ipgTrx.MerchantCode;
            input.ModernTerminalType = (ModernTerminal)ipgTrx.MTerminalType;
            input.Amount = ipgTrx.Amount;
            input.TransKind = ipgTrx.TransactionType;
            return input;
        }

        private ReverseMessage GenerateReverseMessage(ReverseMessage reverseMessage, InputRequestReverse input, string TDESKey)
        {
            reverseMessage.ReferenceNumber = input.ReferenceNumber;
            reverseMessage.OMTransactionDate = UtilityManagments.ToFormatedString(input.TransactionDate.GetValueOrDefault());
            reverseMessage.OMReferenceNumber = input.ReferenceNumber;
            reverseMessage.OMSeqCounter = input.SeqCounter.GetValueOrDefault();
            reverseMessage.CardNumber = UtilityManagments.ToClearCardNumber(input.CardNumber, TDESKey);
            reverseMessage.TerminalCode = input.TerminalCode ?? dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
            reverseMessage.MerchantCode = input.MerchantCode;                       
            reverseMessage.ModernTerminalType = (ModernTerminal)input.ModernTerminalType;
            reverseMessage.AppName = input.AppName;                                    
            return reverseMessage;
        }

        #endregion
    }
}

