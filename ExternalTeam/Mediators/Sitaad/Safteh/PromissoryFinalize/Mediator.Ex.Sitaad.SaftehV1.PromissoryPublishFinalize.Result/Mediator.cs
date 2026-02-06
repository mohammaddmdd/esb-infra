using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Models;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Helpers;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Shared;

//ESBEX-3795
namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehInputRequestStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.PromissoryPublishFinalize}");

                if (string.IsNullOrWhiteSpace(saftehInputRequestStr))
                    throw new MediatorException("PromissoryPublishFinalizeResponseIsEmpty", (int)RsCodeType.UnknownError);

                var promissoryPublishFinalizeInputRequest = saftehInputRequestStr.JsonDeserialize<PromissoryPublishFinalizeInputRequest>();

                if (promissoryPublishFinalizeInputRequest is null)
                    throw new MediatorException("PromissoryPublishFinalizeResponseIsNull", (int)RsCodeType.UnknownError);

                var rsCodePairs = dispatcherMessage.ApiOptions[MediatorConst.RetryRsCodes].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);

                if (retryStatusCodePair is null)
                {
                    //if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                    //    if (promissoryPublishFinalizeInputRequest.RsCode == (int)RsCodeType.SuccessResult && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && !isInquiry.ToSafeBool())
                    //        dispatcherMessage.AllowUpdateTranactionState = false;

                    if (!promissoryPublishFinalizeInputRequest.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = saftehInputRequestStr;
                        dispatcherMessage.ReverseActivation = true;
                        dispatcherMessage.FlowState = false;
                    }
                    else
                    {
                        var trxResult = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransactionInputRequest>();
                        var satnaTransactionId = dispatcherMessage.GetExtraValue<string>("Ex-Safteh-SatnaTransactionId");
                        trxResult.TransactionId = !string.IsNullOrWhiteSpace(satnaTransactionId) ? satnaTransactionId : trxResult.SatnaTransactionId;
                        var isAsyncSatna = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.IsAsyncSatna, "false");
                        var verifySatnaRequest = OutputRequest.Set(trxResult, isAsyncSatna);
                        dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.VerifySatna}", verifySatnaRequest.ToSafeJson());
                        dispatcherMessage.SetExtraValue($"{MediatorConst.VerifySatnaSkipChecking}", true);
                        dispatcherMessage.IsPreMediationStep = true;

                        dispatcherMessage.SecondaryBodyBytes = verifySatnaRequest.ToSafeJson().ConvertToBytes();
                    }
                }
                else
                {
                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                    {
                        dispatcherMessage.EndPointResponse = saftehInputRequestStr;
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.ReverseActivation = false;
                        dispatcherMessage.AllowUpdateTranactionState = false;

                        if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && !isInquiry.ToSafeBool())
                            CreateNotification(dispatcherMessage);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = saftehInputRequestStr;
                        dispatcherMessage.FlowState = false;
                    }
                }

                dispatcherMessage.ContentType = MediatorConst.JosonContentType;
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

        #region PrivateMethods       

        private static void CreateNotification(DispatcherMessage dispatcherMessage)
        {
            var saftehRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalize}");
            var transactionId = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadSaftehV1TransactionId);

            var notifObj = new NotifTransaction
            {
                Id = transactionId,
                Body = saftehRequest,
                NotifKind = NotificationKind.HovitaPromissoryFinalizeV3,
                RetryCount = 0
            };

            var notif = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(notif);
        }

        #endregion
    }
}