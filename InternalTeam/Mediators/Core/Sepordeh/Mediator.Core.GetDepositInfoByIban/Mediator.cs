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

namespace Mediator.Core.GetDepositInfoByIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var stringSourceIban = dispatcherMessage.GetExtraValue<string>("SourceIban");
                var isCalledFromAnotherMediator = dispatcherMessage.GetExtraValue<bool>("IsShaparakRequest");
                var sourceIban = !string.IsNullOrEmpty(stringSourceIban) ?
                                  stringSourceIban :
                                  dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>().SourceIban;
                if (isCalledFromAnotherMediator && string.IsNullOrEmpty(stringSourceIban))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var options = dispatcherMessage.ApiOptions;
                var coreUserName = options["CoreHttpUsecaseRunnerUsername"];
                var corePassword = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"
<list>
    <usecases username=""{coreUserName}"" password=""{corePassword}"" ip=""{ip}"" currentBranch=""{branch}"" addressmode=""relative""
              basedir=""/resources/service_patterns"">
        <usecase subsystem=""deposit"" pattern=""view-deposit-info-by-iban.txt"" name=""view-deposit-info-by-iban.txt"">
            <request no=""1""/>
            <request no=""2""/>
            <request no=""3"">
                <parameter key=""iban"" value=""{sourceIban}"" type=""constant""/>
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
            if (!dispatcherMessage.IsSuccessStatusCode)
                return;

            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositGeneralInfo>());

            if (deserializedResult is DepositGeneralInfo depositGeneralInfo)
            {
                var message = await requestManager.GetThirdPartyResultMessages("core", depositGeneralInfo.RsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        depositGeneralInfo.DepositNumber
                    }.ToJson();
                    dispatcherMessage.SetExtraValue("DepositNumber", depositGeneralInfo.DepositNumber);
                }
                else
                    dispatcherMessage.EndPointResponse = SetUnsuccessResult(message);
            }
            else
            {
                var response = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("core", response.rsCode);
                dispatcherMessage.EndPointResponse = SetUnsuccessResult(message);
            }
            dispatcherMessage.SetExtraValue("GetDepositInfoByIbanResponse", dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = "application/json";
        }

        private static string SetUnsuccessResult(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
            }.ToJson();
        }
    }
}
