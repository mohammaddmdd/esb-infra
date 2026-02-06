using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Models;
using Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Shared;

namespace Mediator.Shaparak.TransferConfirmationAsyncAcquirer
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                inputRequest.Validate();                  

                var checkTrx = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (!checkTrx.IsSuccess || !checkTrx.IsExists)
                    throw new MediatorException("Check BTM/Tid", checkTrx.RsCode);

                var isPayOrderTrx = checkTrx.Response.TransactionKindStep?.ToLower().Contains("payorder") ?? false;

                Message message;
                if (checkTrx.Response.State == TransactionState.Success && isPayOrderTrx)
                {
                    var esbRes = checkTrx.Response.Body.JsonDeserialize<Response>();
                    if (esbRes.ResultData?.ShaparakTID == inputRequest.ShaparakTID)
                    {
                        var notifObj = new NotifTransaction
                        {
                            Id = inputRequest.TransactionId,
                            Body = body,
                            NotifKind = NotificationKind.HubTransferVerifyAcquirer
                        };
                        var notif = new Transaction<NotifTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
                        dispatcherMessage.Transactions.Add(notif);
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    }
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorTransactionInvalid);
                }
                else
                    message = isPayOrderTrx ? await requestManager.GetResultMessageByRsCode(checkTrx.RsCode) : await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidTransactionType);

                var result = Result.Set(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = ShaparakConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
