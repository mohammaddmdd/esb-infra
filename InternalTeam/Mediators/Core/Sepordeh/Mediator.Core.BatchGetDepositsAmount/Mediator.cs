using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.BatchGetDepositsAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var options = dispatcherMessage.ApiOptions;
                var maxDepositsLength = Convert.ToInt32(options["MaxDepositsCount"]);

                ValidateRequest(requestItem, maxDepositsLength);

                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];


                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                            <usecase name=""get-deposits-total-and-detail-amount"">
                                                <parameter key=""depositList"" value=""{string.Join(",", requestItem.DepositList) }"" type=""constant""/>
                                                <parameter key=""swiftCode"" value=""{requestItem.SwiftCode}"" type=""constant""/>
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
            dynamic serializeResult = null;
            await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                 .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositTotalAmountVO>());
            string endpointResponse;
            try
            {
                if (serializeResult is DepositTotalAmountVO depositeVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", depositeVO.RsCode);
                    if (message.RsCode == 1)
                        endpointResponse = SetSuccessResult(message, depositeVO);
                    else
                        endpointResponse = SetUnsuccessResult(depositeVO.ErrorMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = SetUnsuccessResult(model.errorMessage, message.RsCode);
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        private void ValidateRequest(RequestModel requestItem, int maxDepositsLength)
        {
            if (!requestItem.DepositList.Any() || requestItem.DepositList.Any(string.IsNullOrEmpty))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "DepositList" } });

            if (requestItem.DepositList.Count > maxDepositsLength)
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1817, Desc = "", ParamName = "DepositList" } });
        }

        private static string SetUnsuccessResult(string errorMessage, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                RsCode = rsCode
            }.ToJson();
        }

        private string SetSuccessResult(Message message, DepositTotalAmountVO model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = new
                {
                    DepositDetailAmountList = model.DepositDetailAmountList.DepositDetailAmountVO,
                    model.TotalCurrentAmount,
                    model.TotalCurrentWithdrawAmount
                }
            }.ToJson();
        }
    }
}
