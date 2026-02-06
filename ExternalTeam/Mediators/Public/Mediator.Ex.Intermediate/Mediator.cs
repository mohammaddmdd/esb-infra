using Microsoft.Extensions.Logging;
using Mediator.Ex.Intermediate.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Intermediate.Helpers;
using System.Reflection.Metadata;
using Mediator.Ex.Intermediate.Shares;

namespace Mediator.Ex.Intermediate
{

    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try

            {
                var mediatorExtraInfo = dispatcherMessage.GetExtraValue<int>(MediatorConst.ExtraInfo);
                var mediatorsName = CommonHelper.GetStaticValOrApiOption(dispatcherMessage, MediatorConst.MediatorsName).SplitString(",").ToList();
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{mediatorsName[mediatorExtraInfo].ToUpper()}");

                if (string.IsNullOrWhiteSpace(inputRequest))
                    throw new MediatorException("ExtraValueIsEmpty", 0);

                var result = inputRequest.JsonDeserialize<Result>();
                var successRscode = CommonHelper.GetStaticValOrApiOption(dispatcherMessage, MediatorConst.SuccessRscodes)?.SplitString(",").ToList();

                if (successRscode.Any(x => x.ToSafeInt() == result.RsCode))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue(MediatorConst.ExtraInfo, ++mediatorExtraInfo);
                }
                else
                    dispatcherMessage.FlowState = false;

                dispatcherMessage.EndPointResponse = inputRequest;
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
