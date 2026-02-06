using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Models;
using Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Models.SubModels;

//ESBEX-3173
namespace Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.GetToken}");
                if (string.IsNullOrWhiteSpace(body))
                    throw new MediatorException("OauthTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = body.JsonDeserialize<InputRequest>();
                if (!inputRequest.IsSuccess)
                    throw new MediatorException("OauthTokenIsUnsuccess", (int)RsCodeType.UnknownError);

                var accessToken = $"{MediatorConst.Bearer} {inputRequest?.ResultData?.AccessToken}";

                if (!dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.AccessToken))
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.AccessToken, new string[] { accessToken });
                else
                    dispatcherMessage.RequestHeaders[MediatorConst.AccessToken] = new string[] { accessToken };


                var notifKind = dispatcherMessage.GetExtraValue<int>("NotifKind");
                if (notifKind == (int)NotifKind.CGW)
                    SetPreMediationStep(dispatcherMessage, MediatorConst.CGWNotifyMediator);
                else
                {
                    if (dispatcherMessage.MediatorNamespaces.Any(ns => ns.Equals(MediatorConst.CGWNotifyMediator, StringComparison.OrdinalIgnoreCase)))
                        dispatcherMessage.MediatorNamespaces.Remove(MediatorConst.CGWNotifyMediator);
                    else
                        return;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.IsPreMediationStep = true;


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
        #region PrivateMethod
        private static void SetPreMediationStep(DispatcherMessage dispatcherMessage, string namespaceName) =>

            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces
                .FindIndex(ns => ns.Equals(namespaceName, StringComparison.OrdinalIgnoreCase));

        #endregion
    }
}