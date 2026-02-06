using Mediator.In.Core.AddAutoReceiveInstallment.Models;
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
using Mediator.In.Core.AddAutoReceiveInstallment.Helpers;
using System.Threading.Tasks;

namespace Mediator.In.Core.AddAutoReceiveInstallment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
               Validation.ValidateRequest(requestModel.DepositNumbers);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.GenerateCoreXmlRequest(dispatcherMessage, requestModel,logger);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                 .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
               
                if (deserializedResult is ResponseModel respondeModel)
                {
                   
                    var message = await requestManager.GetThirdPartyResultMessages("Core", respondeModel?.RsCode);
                    message.FaMessage = string.IsNullOrEmpty(respondeModel?.ErrorMessage) ? message.FaMessage : respondeModel?.ErrorMessage;
                     
                       dispatcherMessage.EndPointResponse = ResultModel.Set(message, respondeModel);
                    
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalModel?.errorMessage) ? message.FaMessage : generalModel.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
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