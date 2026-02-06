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

namespace Mediator.Core.GetEconomicalSection
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;

                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];


                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-economical-section"">
                                    <parameter key=""loanTypeCode"" value=""{requestItem.LoanTypeCode}""/>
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
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<EconomicalSectionListVO>());

                string endpointResponse;

                if (deserializedResult is EconomicalSectionListVO result)
                {
                    if (result.RsCode.ToLower() == "lo_01")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                        endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    endpointResponse = SetUnsuccessfulResult(generalModel?.errorMessage ?? message.FaMessage, message.RsCode);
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

        private static string SetSuccessfulResult(string message, int rsCode, EconomicalSectionListVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = item.EconomicalSectionVOS.EconomicalSectionVO
            }.ToJson();
        }
        private static string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}
