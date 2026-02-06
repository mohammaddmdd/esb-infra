using Mediator.Core.GetBailInfo.Helper;
using Mediator.Core.GetBailInfo.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Core.GetBailInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validators.BadRequest(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutPutRequestModel.GenerateXmlRequest(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<AuthenticityOfGuaranteeVO>());

                if (deserializedResult is AuthenticityOfGuaranteeVO result)
                {
                    if (result.rsCode.ToLower() == "gf_01")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        var bankName = dispatcherMessage.ApiOptions["BankName"];
                        var isTaavon = bankName.ToLower() == "taavon";
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, isTaavon, result);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, result.errorMessage, message.RsCode);
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, generalModel.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}