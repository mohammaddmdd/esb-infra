using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.SsoToken.TaxPayer.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ESBResult = Mediator.Ex.SsoToken.TaxPayer.Result.Models.Result;

//EX-2390
namespace Mediator.Ex.SsoToken.TaxPayer.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var rsCode = 1000;
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.OAUTH.GETTOKEN")?.JsonDeserialize<InputRequest>();

                if (inputRequest is null)
                    throw new MediatorException("OauthGetTokenIsNull", rsCode);
                else
                {
                    ESBResult result;
                    Message message;
                    if (inputRequest.IsSuccess)
                    {
                        if (inputRequest.ResultData is null || string.IsNullOrWhiteSpace(inputRequest.ResultData.AccessToken) || inputRequest.ResultData.ExpiresIn == 0)
                        {
                            rsCode = 1004;
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("ExTaxPayer", rsCode.ToString(), 4638);
                            result = ESBResult.CreateUnsuccess(rsCode,message.FaMessage);
                        }
                        else
                        {
                            var isConvert = double.TryParse(inputRequest.ResultData.ExpiresIn.ToString(), out double expireTime);

                            if (!isConvert)
                                throw new MediatorException("CannotConvertExpireTimeToDouble", rsCode);
                            var expToHour = expireTime / 3600;
                            result = ESBResult.CreateSuccess(inputRequest.ResultData.AccessToken, expToHour);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("ExTaxPayer", rsCode.ToString(), 2948);
                        result = ESBResult.CreateUnsuccess(rsCode, message.FaMessage);
                    }
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();

                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, rsCode);
            }
        }
    }
}