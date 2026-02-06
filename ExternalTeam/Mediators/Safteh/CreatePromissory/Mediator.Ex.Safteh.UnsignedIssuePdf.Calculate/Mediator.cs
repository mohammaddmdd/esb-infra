using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate.Shared;
using Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate.Models;

namespace Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var createPromissoryStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.CreatePromissoryName}");
                if (string.IsNullOrWhiteSpace(createPromissoryStr))
                    throw new MediatorException("CreatePromissoryResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var inputRequest = createPromissoryStr.JsonDeserialize<InputRequest>();

                if (!inputRequest.IsSuccess)
                { 
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = createPromissoryStr;
                }
                else
                {
                    var unsignedIssuePdfInputModel = OutputRequest.Create(dispatcherMessage.GetExtraValue<string>(MediatorConst.InputClientInfo), inputRequest.ResultData.RequestId);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.UnsignedIssuePdfName}", unsignedIssuePdfInputModel.ToSafeJson());
                }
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