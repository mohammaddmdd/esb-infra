using Mediator.In.Core.GuaranteeFileListByCustomerNumber.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                inputRequest.CustomerNumber = !string.IsNullOrEmpty(inputRequest.CustomerNumber) ? inputRequest.CustomerNumber : dispatcherMessage.GetExtraValue<string>("CustomerNumber");
               
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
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
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GuaranteeFileListByCustomerNumberExternalVO>());

                if (deserializedResult is GuaranteeFileListByCustomerNumberExternalVO guaranteeFileVo)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", guaranteeFileVo.rsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, guaranteeFileVo);
                    }
                    else
                    {
                        message.FaMessage = !string.IsNullOrEmpty(guaranteeFileVo.errorMessage) ? guaranteeFileVo.errorMessage : message.FaMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var general = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", general.rsCode);

                    message.FaMessage = !string.IsNullOrEmpty(general.errorMessage) ? general.errorMessage : message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}