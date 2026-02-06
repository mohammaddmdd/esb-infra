using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.GetDepositCustomerRelations
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                   $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""get-deposit-customer-relations"">
                                        <parameter key=""depositNumberOrIban"" value=""{requestItem.DepositNumberOrIban}"" type=""constant""/>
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
            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositRelationsVO>());

            string endpointResponse;

            if (deserializedResult is DepositRelationsVO result)
            {
                if (result.RsCode.ToLower() == "de_01")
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
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                endpointResponse = SetUnsuccessfulResult(generalModel.errorMessage, message.RsCode);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessfulResult(string message, int rsCode, DepositRelationsVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new
                {
                    IsShared = item?.RelationList?.DepositRelationVO?.Count > 1
                }
            }.ToJson();
        }
        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}
