using Mediator.In.CCA.CorrectRequestBatchLoanFile.Helper;
using Mediator.In.CCA.CorrectRequestBatchLoanFile.Models;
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
using System.Threading.Tasks;
namespace Mediator.In.CCA.CorrectRequestBatchLoanFile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                inputRequestModel.ValidateRequest();
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateRequest(inputRequestModel);
                await CommonHelper.SignDataAndAddToHeader(dispatcherMessage, inputRequestModel, requestManager);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                var message = await requestManager.GetThirdPartyResultMessages("CCA", responseModel?.RsCode);
                if (message.RsCode != 1)
                    message.FaMessage = !string.IsNullOrEmpty(responseModel?.Message) ? responseModel?.Message : message.FaMessage;
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
