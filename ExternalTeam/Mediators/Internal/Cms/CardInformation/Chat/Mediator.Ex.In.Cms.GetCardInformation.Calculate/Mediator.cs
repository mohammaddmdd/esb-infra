using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Cms.GetCardInformation.Calculate.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.In.Cms.GetCardInformation.Calculate.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.In.Cms.GetCardInformation.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cardInformationResult = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.CardInformation}");

                if (string.IsNullOrWhiteSpace(cardInformationResult))
                    throw new MediatorException("GetCardInfoIsNull", (int)RsCodeType.InvalidServerResponse);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var cardInformationInputRequest = cardInformationResult.JsonDeserialize<CardInformationInputRequest>();

                if (cardInformationInputRequest.IsSuccess && cardInformationInputRequest.RsCode == (int)RsCodeType.SuccessResult)
                {
                    if (cardInformationInputRequest.ResultData is null)
                        throw new MediatorException("GetCardInfoResultIsNull", (int)RsCodeType.InvalidServerResponse);

                    if (string.IsNullOrWhiteSpace(cardInformationInputRequest.ResultData.Mobile))
                        throw new MediatorException("GetCardInfoMobileIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    if (cardInformationInputRequest.ResultData.Mobile == inputRequest.MobileNumber)
                        dispatcherMessage.IsPreMediationStep = true;
                    else
                        await GenerateEndpointResponse(dispatcherMessage, requestManager, (int)RsCodeType.MobileNumberNotMatchWithCardholderMobileRegistered);
                }
                else
                    await GenerateEndpointResponse(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError);

                dispatcherMessage.ContentType = $"{MediatorConst.JsonContentType}";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        #region PRIVATE METHODS
        private async Task GenerateEndpointResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var result = Result.Create(message);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
        }
        #endregion
    }
}
