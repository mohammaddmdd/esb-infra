using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using AuthorizeWithSignResult = Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Models.AuthorizeWithSignResults.AuthorizeWithSignResult;
using ResultModel = Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Models.Result;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result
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

                var authorizeWithSignResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AuthorizeWithSignMediator}")?.JsonDeserialize<AuthorizeWithSignResult>();
                if (authorizeWithSignResult != null && authorizeWithSignResult.IsSuccess)
                {
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PodToken}", authorizeWithSignResult.ResultData?.AccessToken);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(authorizeWithSignResult).ToSafeJson();
                    dispatcherMessage.FlowState = false;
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