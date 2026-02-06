using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.BranchUserAuth
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContents = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContents.JsonDeserialize<BranchUserAuthRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                var endPointRequestBody =
                   $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list>
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                        <usecase name=""check-user-pass"" subsystem=""management"" pattern=""check-user-pass.txt"">
                                        <request no=""1"">
                                        <parameter key=""uid"" value=""{requestItem.Username}"" type=""constant""/>
                                        <parameter key=""password"" value=""{requestItem.Password}"" type=""constant""/>
                                        </request>
                                        </usecase>
                                    </usecases>
                                </list>";

                dispatcherMessage.X_Www_Form_Urlencoded_Content = endPointRequestBody;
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
                var coreResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                if (coreResponse.rsCode == "MA_01")
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "اعتبارسنجی کاربر شعبه با موفقیت انجام گردید."
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1015);
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = false,
                        Message = message.FaMessage
                    }.ToJson();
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
