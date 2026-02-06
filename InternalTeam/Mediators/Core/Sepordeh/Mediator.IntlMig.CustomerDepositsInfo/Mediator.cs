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
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.IntlMig.CustomerDepositsInfo
{
    class IssueDocModel
    {
        public string SourceAccount { get; set; }
    }
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountNumber = dispatcherMessage.GetExtraValue<string>("AccountForBranch");

                if (string.IsNullOrWhiteSpace(accountNumber))
                {
                    var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                    accountNumber = requestContent.JsonDeserialize<RequestModel>().DepositNumber;
                }


                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var branch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{branch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase usePattern=""true"" pattern=""get-customer-deposits-info-by-deposit-number.txt"" subsystem=""deposit"" name=""get-customer-deposits-info-by-deposit-number"">
                                <request no=""1"">
                                    <parameter key=""depositNumber"" value=""{accountNumber}"" type=""constant""/>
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
                            var accountNumber = dispatcherMessage.GetExtraValue<string>("AccountForBranch");

                            if (!string.IsNullOrWhiteSpace(accountNumber))
                            {
                                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                                accountNumber = requestContent.JsonDeserialize<RequestModel>().DepositNumber;
                                var accountInfo = model.DepositInfoVOs.DepositInfoLightVO.FirstOrDefault(a => a.DepositNumber == accountNumber);
                                if (accountInfo != null)
                                    dispatcherMessage.SetExtraValue("SourceAccountBranchCode", accountInfo.BranchCode);
                                else
                                {
                                    logger.LogWarning($"Cannot find branchCode for account number. AccountNumber: {accountNumber}");
                                    var msg = await requestManager.GetResultMessageByRsCode(1187);
                                    result = new
                                    {
                                        Message = msg.FaMessage,
                                        msg.RsCode,
                                        IsSuccess = false,
                                        ResultData = model
                                    }.ToJson();
                                    dispatcherMessage.FlowState = false;
                                    break;
                                }
                            }

                            result = new
                            {
                                Message = message.FaMessage,
                                message.RsCode,
                                IsSuccess = true,
                                ResultData = new
                                {
                                    customerNumber = model.CustomerNumber,
                                    customerTitle = model.CustomerTitle,
                                    depositInfoVOs = model.DepositInfoVOs.DepositInfoLightVO.Select(s => new
                                    {
                                        depositNumber = s.DepositNumber,
                                        mainCustomerNumber = s.MainCustomerNumber,
                                        depositTitle = s.DepositTitle,
                                        depositTypeNumber = s.DepositTypeNumber,
                                        depositTypeTitle = s.DepositTypeNumber,
                                        customerRelationWithDepositPersian = s.CustomerRelationWithDepositPersian,
                                        customerRelationWithDepositEnglish = s.CustomerRelationWithDepositEnglish,
                                        depositState = s.DepositState,
                                        currencyName = s.CurrencyName,
                                        currencySwiftCode = s.CurrencySwiftCode,
                                        withdrawRight = s.WithdrawRight
                                    }).ToList()
                                }
                            }.ToJson();
                        }
                        else
                        {
                            result = new
                            {
                                Message = model.ErrorMessage,
                                message.RsCode,
                                IsSuccess = false,
                                ResultData = new { }
                            }.ToJson();
                            dispatcherMessage.FlowState = false;
                        }
                        break;
                    }
                case GeneralVO model:
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                        result = new
                        {
                            Message = model.errorMessage,
                            message.RsCode,
                            IsSuccess = message.RsCode == 1,
                            ResultData = model
                        }.ToJson();
                        dispatcherMessage.FlowState = false;
                        break;
                    }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
