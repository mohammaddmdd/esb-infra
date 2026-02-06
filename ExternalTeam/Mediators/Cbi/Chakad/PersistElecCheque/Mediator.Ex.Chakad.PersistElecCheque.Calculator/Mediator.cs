using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models;
using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Shared;
using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels;
using System.Linq;

//ESBEX-2699
//ESBEX-2853
namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.CHAKAD.CHEQUEISSUE");

                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                if (inputRequest.IsSuccess)
                {
                    var chequeIssueInput = dispatcherMessage.GetExtraValue<string>("ChequeIssueInputRequest")?.JsonDeserialize<ChequeIssueInput>();
                    var outputRequest = OutputRequest.Set(chequeIssueInput);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE", outputRequest.ToSafeJson());

                    dispatcherMessage.IsPreMediationStep = true;
                }
                else 
                {
                    var bodybyte = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyByte>();
                    
                    if (bodybyte.Cheque.NotifKind == NotifKind.CGW)
                        SetPreMediationStep(dispatcherMessage, "MEDIATOR.EX.CHAKAD.NOTIFYCALCULATOR");
                                            
                    else
                        dispatcherMessage.EndPointResponse = body;
                }


                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.RequestHeaders.Remove("Authorization");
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