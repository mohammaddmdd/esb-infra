using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Shared;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Models;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Helpers;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order
{
    public class Mediator : ISingleFlowMediator
    {
        private static long _trackingCode;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>(MediatorConst.InputRequest)?.JsonDeserialize<InputRequest>();
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                if (isBlock)
                {
                    var outputRequest = CreateBlockReq(dispatcherMessage, inputRequest);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.BLOCKAMOUNTFORSIAGH", outputRequest.ToSafeJson());
                }
                else
                {
                    var outputRequest = await CreateUnblockReq(dispatcherMessage, requestManager, inputRequest);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.UNBLOCKAMOUNTFORSIAGH", outputRequest.ToSafeJson());
                }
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
                throw new MediatorException(message.FaMessage, (int)RsCodeTypes.UnknownError);
            }
        }

        #region Private Methods

        private static long GetNextReferenceNumber()
        {
            if (_trackingCode == 0)
                _trackingCode = DateTime.Now.Ticks.ToString().Remove(0, 5).ToSafeLong() * new Random().Next(100, 1000);

            _trackingCode = Interlocked.Increment(ref _trackingCode);

            return ($"{SystemSettings.RequestManagerOptions.RefNumberPrefix}{_trackingCode}").ToSafeLong();
        }

        private static async Task<OutputRequestUnblock> CreateUnblockReq(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest inputRequest)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-LetterCause");
            var blockedAmount = dispatcherMessage.GetExtraValue<decimal?>("AhkamBlockedTrxAmountOrder");
            var transactionId = $"{inputRequest.Organization}/{inputRequest.AccountNumber}/{inputRequest.BlockLetterNumber}/Unblock";
            var unBlockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, transactionId)).TrxId;
            var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");
            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-LetterTitle");
            var haspassword = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-Haspassword");
            var password = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-Password");
            var swiftCode = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-SwiftCode");
            var contextImage = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-ContextImage");
            var deadlineDate = PersianDateTimeHelper.Now.AddDays(1).ToString("yyyy/MM/dd");
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
            var trackingCode = GetNextReferenceNumber();

            var outputRequest = OutputRequestUnblock.Create(
                inputRequest: inputRequest,
                transactionId: unBlockTrxId,
                canceledBlockAmounts: blockedAmount,
                letterReceiptDate: dateNow,
                letterTitle: letterTitle.ToSafeString(),
                letterContext: $"Organization {inputRequest.Organization}",
                letterDate: dateNow,
                deadlineDate: deadlineDate,
                letterCause: letterCause.ToSafeString(),
                contextImage: contextImage.ToSafeString(),
                swiftCode: swiftCode.ToSafeString(),
                hasPassword: haspassword.ToSafeBool(),
                password: password.ToSafeString(),
                trackingCode: trackingCode,
                inprogressKey: redisKey
                );

            return outputRequest;
        }

        private static OutputRequestBlock CreateBlockReq(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterCause");
            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterTitle");
            var haspassword = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Haspassword");
            var password = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Password");
            var swiftCode = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-SwiftCode");
            var letterContext = inputRequest.Description + $"Organization {inputRequest.Organization}";
            var deadlineDate = inputRequest.DueDate;
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
            var trackingCode = GetNextReferenceNumber();

            var outputRequest = OutputRequestBlock.Create(
                 inputRequest: inputRequest,
                 transactionId: dispatcherMessage.GetExtraValue<string>("AhkamBlockTrxIdOrder"),
                 letterReceiptDate: dateNow,
                 letterTitle: letterTitle.ToSafeString(),
                 letterContext: letterContext.ToSafeString(),
                 letterDate: dateNow,
                 deadlineDate: deadlineDate,
                 letterCause: letterCause.ToSafeString(),
                 swiftCode: swiftCode.ToSafeString(),
                 hasPassword: haspassword.ToSafeBool(),
                 password: password.ToSafeString(),
                 trackingCode: trackingCode);

            return outputRequest;
        }

        #endregion
    }
}