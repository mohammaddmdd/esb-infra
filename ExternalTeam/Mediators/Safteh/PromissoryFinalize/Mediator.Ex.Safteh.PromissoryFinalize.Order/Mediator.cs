using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Safteh.PromissoryFinalize.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.PromissoryFinalize.Order.Models;

//ESBEX-2753
namespace Mediator.Ex.Safteh.PromissoryFinalize.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(requestManager, dispatcherMessage);

                if (string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.DisplayData, out var ssoDisplayData) && !string.IsNullOrWhiteSpace(ssoDisplayData))
                    inputRequest.DataToBeDisplayed = ssoDisplayData;

                var destionationDepNum = dispatcherMessage.ApiOptions[MediatorConst.SaftehShebaNumber];
                var recieverName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverName];
                var recieverlastName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverLastName];

                var satnaOutputRequest = SatnaOutputRequest.Create(inputRequest, destionationDepNum, recieverName, recieverlastName);
                var ssoOutputRequest = SsoOutputRequest.Create(inputRequest);

                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.TransferSatnaRequest}", satnaOutputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSign}", ssoOutputRequest.ToSafeJson()); 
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
    }
}