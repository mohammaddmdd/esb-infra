using Mediator.In.Core.VerifyPayaAndSatnaRegister.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Start
{
    public class Meditor : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(requestModel.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTrxFormat", rsCode);

                var checkTrx = await requestManager.CheckTransactionIdExistanse(requestModel.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                if (!checkTrx.IsSuccess || !checkTrx.IsExists)
                    throw new MediatorException("Check input TrxId or BTS", checkTrx.RsCode);

                if (checkTrx.Response.State == TransactionState.Verified)
                    throw new MediatorException("TransactionVerifiedBefore", 1664);

                else if (checkTrx.IsSuccess &&
                            checkTrx.IsExists &&
                            checkTrx.Response.State != TransactionState.Verified &&
                            checkTrx.Response.State != TransactionState.VerifyPending &&
                            checkTrx.Response.State != TransactionState.Success)
                    throw new MediatorException($"Invalid state for Verify paya satna State: {checkTrx.Response.State}", 5219);

                if (checkTrx.Response.TransactionKindStep?.ToUpper() == "SATNA")
                {


                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.VERIFYPAYAANDSATNAREGISTER", ExtraValueModel.Create(requestModel.TransactionId,
                         checkTrx.Response.TransactionKindStep,
                        requestModel.IsAsync
                        ));
                }
                else
                {
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.VERIFYPAYAANDSATNAREGISTER", ExtraValueModel.Create(requestModel.TransactionId, checkTrx.Response.TransactionKindStep,
                          requestModel.IsAsync));

                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }


    }
}
