using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.RequestFinalize.Result.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Safteh.RequestFinalize.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Safteh.RequestFinalize.Result.Models.SubModels;

//ESBEX-2753
namespace Mediator.Ex.Safteh.RequestFinalize.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehInputRequestStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.RequestFinalize}");
                var saftehInputRequest = saftehInputRequestStr?.JsonDeserialize<SaftehInputRequest>();

                var rsCodePairs = dispatcherMessage.ApiOptions[MediatorConst.RetryRsCodes].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                if (retryStatusCodePair is null)
                {
                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                        if (saftehInputRequest.RsCode == (int)RsCodeType.SuccessResult && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && !isInquiry.ToSafeBool())
                            dispatcherMessage.AllowUpdateTranactionState = false;

                    if (!saftehInputRequest.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = saftehInputRequestStr;
                        dispatcherMessage.FlowState = false;
                    }
                    else
                    {
                        var trxResult = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransactionModel>();
                        var verifySatnaRequest = OutputRequest.Set(trxResult);
                        dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.VerifySatna}", verifySatnaRequest.ToSafeJson());
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                else
                {
                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                    {
                        dispatcherMessage.ReverseActivation = false;
                        dispatcherMessage.AllowUpdateTranactionState = false;

                        if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && !isInquiry.ToSafeBool())
                            CreateNotification(dispatcherMessage);
                    }

                    dispatcherMessage.EndPointResponse = saftehInputRequestStr;
                    dispatcherMessage.FlowState = false;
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
            var saftehRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.RequestFinalize}");
            var transactionId = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTransactionId);

            var notifObj = new NotifTransaction
            {
                Id = transactionId,
                Body = saftehRequest,
                NotifKind = NotificationKind.PromissoryFinalizeV3,
                RetryCount = 0
            };

            var notif = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(notif);
        }

        #endregion
    }
}