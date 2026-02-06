using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Core.UpdateAutoReceiveInstallment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                await ValidateRequest(request, requestManager);

                var options = dispatcherMessage.ApiOptions;
                var username = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var currentBranch = options["CoreHttpUsecaseRunnerCurrentBranch"];
                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""update-autoReceiveInstallment"">
            <parameter key=""depositNumber"" value=""{string.Join("#", request.DepositNumbers)}""/>
            <parameter key=""fileNumber"" value=""{request.FileNumber}""/>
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
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
            try
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = result.errorMessage
                    }.ToJson();
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

            dispatcherMessage.ContentType = "application/json";
        }

        private async Task ValidateRequest(Request request, IRequestManager requestManager)
        {
            if (!request.DepositNumbers.Any() || request.DepositNumbers.Any(string.IsNullOrEmpty))
            {
                var detailMessage = await requestManager.GetResultMessageByRsCode(2941);

                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> {
                    new ErrorItem { Code = detailMessage.RsCode, Desc = detailMessage.FaMessage, ParamName = "DepositNumbers" }
                });
            }
        }
    }
}
