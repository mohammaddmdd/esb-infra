using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models;
using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models.ResultModels.HandShakeResultModels;
using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Shared;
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
using AuthorizeWithSignResult = Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models.ResultModels.Result;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order
{
    /// <summary>
    /// ESBDGT-712
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var handShakeResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.HandShakeMediator.ToUpper()}")?.JsonDeserialize<HandShakeResult>();
                if (handShakeResult != null && handShakeResult.IsSuccess)
                {
                    var responseType = dispatcherMessage.StaticValues["AuthorizeWithSignResponseType"];

                    var input = AuthorizeWithSignInput.Create(responseType);

                    dispatcherMessage.SetExtraValue($"REQUEST-{ConstVariables.AuthorizeWithSignMediator.ToUpper()}", input.ToSafeJson());
                    dispatcherMessage.SetExtraValue($"{ConstVariables.DotinToken}", inputRequest.Token);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.HandShakeKeyId}", handShakeResult.ResultData?.KeyId);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = AuthorizeWithSignResult.Create(handShakeResult).ToSafeJson();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}