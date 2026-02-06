using Mediator.Proxy.SabteAhval.DeathInquiryUpload.Shared;
using Mediator.Proxy.SabteAhval.DeathInquiryUpload.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
//ESBEX-3462
namespace Mediator.Proxy.SabteAhval.DeathInquiryUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase)                    
                   )
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);
                    Result result;
                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse || response.RsCode == (int)RsCodeType.WrongInputParameters)
                    {
                        response.RsCode = (int)RsCodeType.UnknownError;
                        var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                        response.Message = message.FaMessage;
                        result = Result.Set(message);
                    }
                    else
                        result = Result.Set(response);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}