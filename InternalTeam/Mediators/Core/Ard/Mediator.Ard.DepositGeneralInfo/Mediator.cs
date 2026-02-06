using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.DepositGeneralInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContents.JsonDeserialize<RequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                if (string.IsNullOrWhiteSpace(model.depositNumber))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1187);
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.EndPointResponse = new
                    {
                        Message = message.FaMessage,
                        message.RsCode,
                        IsSuccess = false,
                        ResultData = new { }
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list version=""2"">
                        <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""view-deposit-general-info"">
                                <parameter key=""depositNumber"" value=""{model.depositNumber}"" type=""constant""/>
                            </usecase>
                        </usecases>
                        </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }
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
            var endPointResponse = dispatcherMessage.EndPointResponse;
            dynamic serializedResult = null;

            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

            var result = string.Empty;
            switch (serializedResult)
            {
                case ResponseModel model:
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", model.RsCode);
                        if (message.RsCode == 1)
                        {
                            result = new
                            {
                                Message = message.FaMessage,
                                RsCode = message.RsCode,
                                IsSuccess = true,
                                ResultData = new { depositTitle = model.DepositTitle, depositTypeNumber = model.DepositTypeNumber }
                            }.ToJson();
                        }
                        else
                        {
                            result = new
                            {
                                Message = message.FaMessage,
                                RsCode = message.RsCode,
                                IsSuccess = false,
                                ResultData = new { }
                            }.ToJson();
                        }
                        break;
                    }
                case GeneralVO model:
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                        result = new
                        {
                            Message = message.FaMessage,
                            RsCode = message.RsCode,
                            IsSuccess = message.RsCode == 1
                        }.ToJson();
                        break;
                    }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}