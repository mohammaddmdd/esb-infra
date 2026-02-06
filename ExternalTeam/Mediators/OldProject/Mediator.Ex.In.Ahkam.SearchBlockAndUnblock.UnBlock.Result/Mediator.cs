using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Models;
using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Helpers;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());
                if (string.IsNullOrEmpty(request))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);

                var requestItem = request.JsonDeserialize<InputRequest>();

                var searchBlockAndUnblockLetter = dispatcherMessage.GetExtraValue<string>("SearchBlockAndUnblockLetter")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();

                var blockedAmount = await GetBlockedAmount(dispatcherMessage, requestManager, requestItem, searchBlockAndUnblockLetter);
                var transactionId = await CreateTransactionId(dispatcherMessage, requestManager, requestItem, searchBlockAndUnblockLetter);

                var outputRequest = OutputRequest.Create(requestItem, transactionId, blockedAmount);

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.UNBLOCKDEPOSITAMOUNT", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }

        #region Private Method

        private async Task<decimal> GetBlockedAmount(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest requestItem, SearchBlockAndUnblockLetterResponse searchBlockAndUnblockLetter)
        {
            var blockTransactionId = requestItem.Organization.ToString() + "/" + requestItem.BlockLetterNumber.ToString() + "/" + requestItem.AccountNumber;
            var (isSuccessBlock, blockTrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, blockTransactionId);
            if (!isSuccessBlock)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);

            var transactionData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            decimal blockedAmount = 0;

            if (transactionData.IsSuccess)
            {
                if (!transactionData.IsExists || (transactionData.IsExists && transactionData.RsCode != 1735))
                {
                    var amount = await CheckLetterExistance(searchBlockAndUnblockLetter, dispatcherMessage, requestManager, requestItem.BlockLetterNumber, AhkamOperation.BlockOperation, requestItem.Organization);
                    blockedAmount = !string.IsNullOrEmpty(amount) ? decimal.Parse(amount) : 0;
                }
                else
                {
                    var reqBody = transactionData.Response.ReqBody.Split("***<");
                    blockedAmount = reqBody.FirstOrDefault().JsonDeserialize<DepositStateChangesTransaction>().BlockAmount;
                }
            }
            else
            {
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
            return blockedAmount;
        }
        private async Task<string> CreateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest requestItem, SearchBlockAndUnblockLetterResponse searchBlockAndUnblockLetter)
        {

            var unblockTransactionId = requestItem.Organization.ToString() + "/" + requestItem.AccountNumber + "/" + requestItem.BlockLetterNumber + "/Unblock";
            var (isSuccess, trxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, unblockTransactionId);
            if (!isSuccess)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 1418, 0);

            var getExistsUnblockTranasctionModel = await requestManager.CheckTransactionIdExistanse(trxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (getExistsUnblockTranasctionModel.IsSuccess && getExistsUnblockTranasctionModel.IsExists)
            {
                if (getExistsUnblockTranasctionModel.RsCode == 1735)
                {
                    var reqBody = getExistsUnblockTranasctionModel.Response.ReqBody.Split("***<");

                    var property = JObject.Parse(reqBody.FirstOrDefault()).Properties().FirstOrDefault(x => x.Name == "LetterNumber");
                    if (property != null)
                    {
                        var letterNumber = property.Value.ToString();
                        if (letterNumber.Trim() == requestItem.LetterNumber.Trim())
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                        else
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 17);
                    }
                }
            }
            if (!getExistsUnblockTranasctionModel.IsSuccess)
            {
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, getExistsUnblockTranasctionModel.RsCode);
            }
            else if (!getExistsUnblockTranasctionModel.IsExists)
            {
                await CheckLetterExistance(searchBlockAndUnblockLetter, dispatcherMessage, requestManager, requestItem.LetterNumber, AhkamOperation.UnblockOperation, requestItem.Organization);
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(trxId);

            if (!getTran.IsSuccess)
            {
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, getTran.RsCode);
            }

            return getTran.TransactionId;
        }

        private async Task<string> CheckLetterExistance(SearchBlockAndUnblockLetterResponse searchBlockAndUnblockLetter, DispatcherMessage dispatcherMessage, IRequestManager requestManager, string letterNumber, string operationName, int? organization)
        {
            if (searchBlockAndUnblockLetter != null)
                if (searchBlockAndUnblockLetter.IsSuccess)
                {
                    var letter = searchBlockAndUnblockLetter.ResultData?.Where(x => x.CauseCode.ToLower() == "judicialorder" && x.OperationName.Replace(" ", string.Empty) == operationName && x.Number == letterNumber && x.Context?.ToLower().Split(new string[] { "organization" }, StringSplitOptions.None)?.LastOrDefault().Trim() == organization.ToSafeString())?.FirstOrDefault();
                    if (operationName == AhkamOperation.BlockOperation)
                    {
                        if (letter == null)
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                        else
                            return letter.Amount;
                    }
                    else if (operationName == AhkamOperation.UnblockOperation && letter != null)
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);
                }
                else
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, searchBlockAndUnblockLetter.RsCode);
            else
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            return "";
        }

        #endregion
    }
}
