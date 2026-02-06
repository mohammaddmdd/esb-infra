using System;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace Mediator.In.Core.CanWithdrawDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                await ValidateRequest(requestItem);

                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                              basedir=""/resources/service_patterns"">
                            <usecase usePattern=""true"" pattern=""can-these-withdraw.txt"" subsystem=""deposit""
                                      name=""can-these-withdraw"">
                                <request no=""1"">
                                <parameter key=""customerNumber"" value=""{string.Join("#", requestItem.CustomerNumbers)}"" type=""constant""/>
                                <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}"" type=""constant""/>
                                <parameter key=""date"" value=""{requestItem.Date}"" type=""constant""/>
                                <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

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
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<WithdrawRightVO>());

                string endpointResponse;
                if (deserializedResult is WithdrawRightVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.RsCode);
                    if (message.RsCode == 1)
                    {
                        endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode);
                    }
                    else
                    {
                        endpointResponse = ResultModel.Set(false, responseModel.ErrorMessage, message.RsCode);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                    endpointResponse = ResultModel.Set(false, string.IsNullOrWhiteSpace(result.errorMessage) ? message.FaMessage : result.errorMessage, message.RsCode);
                }


                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

        }

        private async Task ValidateRequest(RequestModel request)
        {
            if (!request.CustomerNumbers.Any() || request.CustomerNumbers.Any(string.IsNullOrEmpty))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem>
                { new ErrorItem { Code = 2941, Desc = "", ParamName = "CustomerNumbers" } });
            }

            if (request.CustomerNumbers.Any(x => !x.All(char.IsDigit)))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem>
                { new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNumbers" } });
            }
        }
    }
}
