using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Block.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Block.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());
                if (string.IsNullOrEmpty(request))
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    throw new MediatorException(message.FaMessage, 0);
                }

                var requestItem = request.JsonDeserialize<InputRequest>();
                var transactionId = await CreateTransactionId(dispatcherMessage, requestManager, requestItem);

                var outputRequest = OutputRequest.Set(requestItem, transactionId);

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.BLOCKDEPOSITAMOUNT", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }


        #region PrivateMethods

        private async Task<string> CreateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest requestItem)
        {
            var transactionId = requestItem.Organization.ToString() + "/" + requestItem.LetterNumber.ToString() + "/" + requestItem.AccountNumber;
            var getTranBySpecialNumber = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, transactionId);
            if (!getTranBySpecialNumber.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(1418);
                throw new MediatorException(message.FaMessage, 0);
            }

            var getExistsTranasctionModel = await requestManager.CheckTransactionIdExistanse(getTranBySpecialNumber.TrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
            if (!getExistsTranasctionModel.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getExistsTranasctionModel.RsCode);
                throw new MediatorException(message.FaMessage, 0);
            }

            if (getExistsTranasctionModel.IsExists)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "5");
                throw new MediatorException(message.FaMessage, 5);
            }
            else
            {
                await CheckLetterExistance(dispatcherMessage, requestManager, requestItem);
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(getTranBySpecialNumber.TrxId);
            if (!getTran.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                throw new MediatorException(message.FaMessage, 0);
            }

            return getTran.TransactionId;
        }

        private async Task CheckLetterExistance(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest model)
        {
            var searchBlockAndUnblockLetter = dispatcherMessage.GetExtraValue<string>("SearchBlockAndUnblockLetter")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();
            if (searchBlockAndUnblockLetter != null)
                if (searchBlockAndUnblockLetter.IsSuccess)
                {
                    var blockLetter = searchBlockAndUnblockLetter.ResultData?.Where(x => x.CauseCode.ToLower() == "judicialorder" && x.OperationName.Replace(" ", string.Empty) == "انسداد قسمتی از موجودی".Replace(" ", string.Empty) && x.Number == model.LetterNumber && x.Context?.ToLower().Split(new string[] { "organization" }, StringSplitOptions.None)?.LastOrDefault()?.Trim() == model.Organization.ToSafeString())?.FirstOrDefault();
                    if (blockLetter != null)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "14");
                        throw new MediatorException(message.FaMessage, 14);
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(searchBlockAndUnblockLetter.RsCode);
                    throw new MediatorException(message.FaMessage, 0);
                }
            else
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }

        #endregion
    }
}
