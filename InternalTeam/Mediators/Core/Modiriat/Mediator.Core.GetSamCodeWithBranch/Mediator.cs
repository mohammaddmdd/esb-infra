using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Core.GetSamCodeWithBranch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestBranchCode = dispatcherMessage.GetExtraValue<string>("BranchCode");
                var branchCode = string.IsNullOrEmpty(requestBranchCode)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>().BranchCode
                    : requestBranchCode;

                var options = dispatcherMessage.ApiOptions;
                var coreUserName = options["CoreHttpUsecaseRunnerUsername"];
                var corePassword = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"
                  <list>
                      <usecases username=""{coreUserName}"" password=""{corePassword}"" ip=""{ip}""  addressmode=""relative"" basedir=""/resources/initialization"" currentBranch=""{branch}"">
                          <usecase name=""load-branch-with-sam-code-service"" subsystem=""management"" pattern=""pattern/load-branch-with-sam-code-service.txt"">
                              <request no=""1"">
                                  <parameter key=""branchCode"" value=""{branchCode}"" type=""constant""/>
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
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<BranchSamCodeVO>());

                if (deserializedResult is BranchSamCodeVO branchSamCodeVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("core", branchSamCodeVO.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                branchSamCodeVO.BranchCode,
                                branchSamCodeVO.SamCode
                            }
                        }.ToJson();
                    else
                        dispatcherMessage.EndPointResponse = SetUnsuccessResult(message.RsCode, branchSamCodeVO.ErrorMessage);
                }
                else
                {
                    var response = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("core", response.rsCode);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResult(message.RsCode, response.errorMessage);
                }
                dispatcherMessage.SetExtraValue("GetSamCodeWithBranchResponse", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("outfowExc", ex);
                throw new MediatorException("outfowExc", 0);
            }
        }

        private string SetUnsuccessResult(int rsCode, string message)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}
