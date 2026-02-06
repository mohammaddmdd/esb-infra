using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Mediator.Ard.BranchUserAuth;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ard.GetCustomerMobile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContents.JsonDeserialize<MobileRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                var endPointRequestBody =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                     <list version=""2"">
                         <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                <usecase name=""get-mainCustomer-mobilePhone-by-depositNumber"">
                                     <parameter key=""depositNumber"" value=""{requestItem.AccountNumber}"" type=""constant""/>
                                </usecase>
                         </usecases>
                     </list>";

                dispatcherMessage.X_Www_Form_Urlencoded_Content = endPointRequestBody;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () =>
                        serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<MobileResponse>());

                switch (serializedResult)
                {
                    case MobileResponse result:
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                        dispatcherMessage.EndPointResponse = new Response
                        {
                            MobileNumber = result.mobilePhone,
                            RsCode = message.RsCode,
                            IsSuccess = message.RsCode == 1,
                            Message = message.FaMessage,
                        }.ToJson();
                        break;
                    case GeneralVO generalVo:
                        var errorMessage = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                        dispatcherMessage.EndPointResponse = new Response
                        {
                            RsCode = errorMessage.RsCode,
                            IsSuccess = false,
                            Message = errorMessage.FaMessage,
                        }.ToJson();
                        break;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}