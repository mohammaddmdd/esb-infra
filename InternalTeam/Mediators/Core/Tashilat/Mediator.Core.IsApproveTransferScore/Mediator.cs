using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.IsApproveTransferScore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
<usecase name= ""approve-unApprove-transfer-score-request"">
<parameter key=""identifier"" value=""{requestModel.Identifier}""/>
<parameter key=""isApprove"" value=""{Convert.ToInt32(requestModel.IsApprove)}""/>
</usecase>
</usecases>
</list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
               throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message,exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializationResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<TransferScoreRequestVO>());

                string endpointResponse;

                if (deserializationResult is TransferScoreRequestVO result)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);

                    endpointResponse = message.RsCode == 1 ?
                        SetSuccessfulResult(message, result) :
                        SetUnsuccessfulResult(message, result);
                }
                else
                {
                    var model = deserializationResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = SetUnsuccessfulResultGeneralVo(message, model.errorMessage);
                }

                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionOutFlow", 0);
            }
        }

        private string SetSuccessfulResult(Message message, TransferScoreRequestVO result)
        {
            return new
            {
                IsSuccess = true,
                Message =  message.FaMessage,
                message.RsCode,
                ResultData = new
                {
                    result.Identifier,
                    result.StatusValue,
                    result.StatusCode
                }
            }.ToJson();
        }

        private string SetUnsuccessfulResult(Message message, TransferScoreRequestVO errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage.ErrorMessage + " " + "وضعیت :" + errorMessage.StatusValue + " " + "وضعیت کد :" + errorMessage.StatusCode,
                message.RsCode
            }.ToJson();
        }

        private string SetUnsuccessfulResultGeneralVo(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode
            }.ToJson();
        }
    }
}
