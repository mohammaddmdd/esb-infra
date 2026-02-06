using Mediator.In.Core.ViewMandateInfo.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.ViewMandateInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<MandateInfoServiceVO>());
                string endpointResponse;
                if (deserializedResult is MandateInfoServiceVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage;
                        endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, null);
                    }
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    var FaMessage = string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model?.errorMessage;
                    endpointResponse = ResultModel.Set(false, FaMessage, message.RsCode);
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods
        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""view-mandate-info"" transactionId =""144"" >
                                <parameter key=""mandateRequestId"" value=""{requestModel.MandateRequestId}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
        #endregion
    }
}