using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start.Helpers;


namespace Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string orderId, confirmPassword, sourceAccType, sourceAccNum, destAccType, destAccNum, actDate, actTime, specialNumber;
                long amount;

                CommonHelper.GetXmlArgs(dispatcherMessage, out orderId, out confirmPassword, out sourceAccType, out sourceAccNum, out destAccType, out destAccNum, out actDate, out actTime, out specialNumber, out amount);
                await CommonHelper.ValidateInput(requestManager, orderId, confirmPassword, sourceAccType, sourceAccNum, destAccType, destAccNum, actDate, actTime, amount);

                var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, orderId);
                if (!tidResponse.IsSuccess)
                    throw new MediatorException("Error in GenerateTidByOrderid", 0);
                var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Error in GetTid", getTran.RsCode);

                await CommonHelper.SetIssueModle(dispatcherMessage, requestManager, getTran, sourceAccType, sourceAccNum, destAccNum, amount);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException mex)
            {
                logger.LogWarning(mex, "Mediator.CIF.TransferInternalSepahAccountsWithDubbing failed.", mex);
                var message = await requestManager.GetResultMessageByRsCode(mex.RsCode);
                dispatcherMessage.EndPointResponse = CommonHelper.GetBadResponseString(message.FaMessage, mex.RsCode == 1056 || mex.RsCode == 1735 ? "DUPLICATE_ORDER_ID_ERROR" : "UNSUCCESSFUL");
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.CIF.TransferInternalSepahAccountsWithDubbing failed.", ex);
                dispatcherMessage.EndPointResponse = CommonHelper.GetBadResponseString((ex is MediatorException) ? ((MediatorException)ex).Message : ex.Message, "UNSUCCESSFUL");
                dispatcherMessage.FlowState = false;
            }
        }
    }
}