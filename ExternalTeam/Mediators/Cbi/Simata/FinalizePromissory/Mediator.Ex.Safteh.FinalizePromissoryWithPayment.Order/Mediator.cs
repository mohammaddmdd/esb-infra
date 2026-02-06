using Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Order
{
    //ESBEX-2572
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(requestManager, dispatcherMessage);

                if (string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue("Ex-SsoBankSign-DisplayData", out var ssoDisplayData))
                    inputRequest.DataToBeDisplayed = ssoDisplayData;

                var destionationDepNum = dispatcherMessage.ApiOptions["Ex-FinalizePromissoryWithPayment-SaftehShebaNumber"];
                var recieverName = dispatcherMessage.ApiOptions["Ex-FinalizePromissoryWithPayment-SaftehRecieverName"];
                var recieverlastName = dispatcherMessage.ApiOptions["Ex-FinalizePromissoryWithPayment-SaftehRecieverLastName"];

                var satnaOutputRequest = SatnaOutputRequest.Set(inputRequest, destionationDepNum, recieverName, recieverlastName);
                var ssoOutputRequest = SsoOutputRequest.Create(inputRequest);
                //dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.TRANSFERSATNAREQUEST", satnaOutputRequest.ToJson());
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PROXY.SELFCALL", satnaOutputRequest.ToJson());
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SSO.BANKSIGN", ssoOutputRequest.ToJson());

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}