using Mediator.In.CCA.InquiryRequestStatus.Helpers;
using Mediator.In.CCA.InquiryRequestStatus.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.CCA.InquiryRequestStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var validateResult = CommonHelper.ValidateInputRequest(inputRequestModel);
                if (validateResult.Any())
                    throw new MediatorException("IdentificationDocsNotValid", 1038, validateResult);

                OutputRequestModel.CreateRequest(dispatcherMessage, inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
               await CommonHelper.SignDataAndAddToHeader(dispatcherMessage, inputRequestModel, requestManager);

                dispatcherMessage.ContentType = "application/json";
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                var message = await requestManager.GetThirdPartyResultMessages("CCA", responseModel?.RsCode);
                if (message.RsCode != 1)
                    message.FaMessage = !string.IsNullOrEmpty(responseModel?.Message) ? responseModel?.Message : message.FaMessage;
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}