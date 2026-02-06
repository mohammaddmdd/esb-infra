using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result.Shared;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result.Models;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.PromissoryPublishTemporary}")?.JsonDeserialize<InputRequest>();

                if (!inputRequest.IsSuccess || inputRequest.ResultData is null)
                    throw new MediatorException("InvalidPromissoryPublishTemporaryResponse", (int)RsCodeType.UnknownError);

                var dataToBeDisplayed = string.Empty;
                if (string.IsNullOrWhiteSpace(dispatcherMessage.GetExtraValue<string>(MediatorConst.DataToBeDisplayed)) && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.DisplayData, out var ssoDisplayData) && !string.IsNullOrWhiteSpace(ssoDisplayData))
                    dataToBeDisplayed = ssoDisplayData;

                var outputRequest = SsoOutputRequest.Create(inputRequest, dataToBeDisplayed);
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSign}", outputRequest.ToSafeJson());

                dispatcherMessage.SetExtraValue(MediatorConst.HovitaPromissoryId, inputRequest.ResultData.PromissoryId);
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaUnSignedPdf, inputRequest.ResultData.UnSignedPdf);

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
