using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Polly;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;

namespace Mediator.CustomerDepositsAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<CustomerDepositsAmountRequest>();

                var validAccounts = dispatcherMessage.ValidAccounts?.Split(',');
                if (validAccounts == null || !validAccounts.Contains(requestItem.AccountNumber))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "CustomerNumber" } });


                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                    
                        <list>
                        <usecases username=""{userName}"" password=""{passWord}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns"" addressmode=""relative"">
                        <usecase pattern=""view-deposit-amount.txt"" subsystem=""deposit"" name=""VIEW_DEPOSIT_AMOUNT"">
                        <request no=""1""/>
                        <request no=""2""/>
                        <request no=""3"">
                        	<parameter type=""constant"" value=""{requestItem.AccountNumber}"" key=""depositNumber""/>
                        	<parameter type=""query"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR' "" key=""currencies""/>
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
              .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

            var resultResponse = string.Empty;
            Message resultMessage;
            switch (serializedResult)
            {
                case List result:
                    var rsCode = result.TransferMoneyReturnVO?.RsCode;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("Core", rsCode);
                    if (rsCode.ToLower() == "de_01")
                    {
                        resultResponse = new
                        {
                            Message = resultMessage.FaMessage,
                            resultMessage.RsCode,
                            IsSuccess = resultMessage.RsCode == 1,
                            ResultData = new
                            {
                                result.TransferMoneyReturnVO.CurrentAmount,
                                result.TransferMoneyReturnVO.CurrentWithdrawableAmount
                            }
                        }.ToJson();
                    }
                    else
                    {
                        resultResponse = new
                        {
                            Message = resultMessage.FaMessage,
                            resultMessage.RsCode,
                            IsSuccess = resultMessage.RsCode == 1
                        }.ToJson();
                    }
                    break;
                case GeneralVO result:
                    resultMessage = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    resultResponse = new
                    {
                        Message = resultMessage.FaMessage,
                        resultMessage.RsCode,
                        IsSuccess = resultMessage.RsCode == 1
                    }.ToJson();
                    break;
            }
            dispatcherMessage.EndPointResponse = resultResponse;
            dispatcherMessage.ContentType = "application/json";
        }

    }
}
