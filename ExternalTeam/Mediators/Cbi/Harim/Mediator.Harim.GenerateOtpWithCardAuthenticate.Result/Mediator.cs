using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Shared;
using Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Models;
using EsbResult = Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Models.Result;

namespace Mediator.Harim.GenerateOtpWithCardAuthenticate.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var otpResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.OtpMediator}")?.JsonDeserialize<OtpResponse>();
                var ipgResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.IpgMediator}")?.JsonDeserialize<IpgResponse>();

                if (otpResponse is null)
                    throw new MediatorException("OtpResponse is null", (int)RsCodeType.UnknownError);

                if (ipgResponse is null)
                    throw new MediatorException("IpgResponse is null", (int)RsCodeType.UnknownError);

                if (otpResponse.IsSuccess)
                {                    
                    var result = EsbResult.Create(otpResponse, ipgResponse);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    var result = EsbResult.Create(otpResponse);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
