using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.RemoveSignatureFromCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                    <usecase pattern=""pattern/customer/remove-selected-signature-from-customer.txt"" subsystem=""customer"" name=""remove-selected-signature-from-customer"">
                    <request no=""1"">
                    <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}"" type=""constant""/>
                    <parameter key=""signature"" type=""constant"" value =""{requestItem.Signature}"" />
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

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SignatureVO>());


                string endpointResponse;
                if (deserializedResult is SignatureVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel);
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
    }
}
