using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Core.CreateForeignLegalCustomer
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


                dispatcherMessage.X_Www_Form_Urlencoded_Content =
$@"<list>
    <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
        <usecase pattern=""create-foreign-legal-customer-for-service.txt"" subsystem=""customer"" name=""create-foreign-legal-customer-for-service"">
            <request no=""1"">
                <parameter key=""nationalCode"" value=""{requestModel.NationalCode}"" type=""constant""/>
                <parameter key=""nationality"" value=""select id from Country as C where isoCode='{requestModel.Nationality}'"" type=""query""/>
                <parameter key=""cellPhoneNumber"" value=""{requestModel.CellPhoneNumber}"" type=""constant""/>
                <parameter key=""postalCode"" value=""{requestModel.PostalCode}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
              throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                Message message;

                await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchCustomerVO>());

                if (deserializedResult is SearchCustomerVO result)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = SetSuccessResponse(message, result.CustomerNumber);
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(result.ErrorMessage) ? message.FaMessage : result.ErrorMessage;
                        dispatcherMessage.EndPointResponse = SetFailedResponse(message);
                    }
                }
                else
                {
                    var generalResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalResult.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalResult.errorMessage) ? message.FaMessage : generalResult.errorMessage;
                    dispatcherMessage.EndPointResponse = SetFailedResponse(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetFailedResponse(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }

        private string SetSuccessResponse(Message message, string customerNumber)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                CustomerNumber = customerNumber
            }.ToJson();
        }
    }
}
