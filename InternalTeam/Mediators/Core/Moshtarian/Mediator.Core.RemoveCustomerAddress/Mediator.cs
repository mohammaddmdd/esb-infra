using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.RemoveCustomerAddress
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var options = dispatcherMessage.ApiOptions;
                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var currentBranch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases  username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                        <usecase pattern=""delete-customer-addresses-for-service.txt"" subsystem=""customer"" name=""delete-customer-addresses-for-service"">
                            <request no=""1"">
                                <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                                <parameter key=""postalCode"" value=""{requestModel.PostalCode}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
            dynamic deserializationResult = null;

            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<EsbCustomerAddressVO>());

            string endpointResponse;

            if (deserializationResult is EsbCustomerAddressVO response)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);

                endpointResponse = message.RsCode == 1 ?
                    SetSuccessMessage(message, response) :
                    SetUnsuccessMessage(message, response.ErrorMessage);
            }
            else
            {
                var model = deserializationResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                endpointResponse = SetUnsuccessMessage(message, model.errorMessage);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        private string SetSuccessMessage(Message message, EsbCustomerAddressVO esbCustomerAddressVO)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                TransactionDate = esbCustomerAddressVO.ResponseDateTime
            }.ToJson();
        }

        private string SetUnsuccessMessage(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode,
            }.ToJson();
        }

    }
}
