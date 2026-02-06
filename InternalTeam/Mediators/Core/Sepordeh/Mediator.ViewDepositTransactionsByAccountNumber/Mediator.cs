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
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.ViewDepositTransactionsByAccountNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var statementRequest = dispatcherMessage.GetExtraValue<string>("StatementInquiryRequest");
                var (requestItem, isShaparakRequest) = !string.IsNullOrEmpty(statementRequest) ?
                                  (statementRequest.JsonDeserialize<ViewDepositTransactionsByAccountNumberRequest>(), true) :
                                  (dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<ViewDepositTransactionsByAccountNumberRequest>(), false);

                dispatcherMessage.SetExtraValue("IsShaparakRequest", isShaparakRequest);
                if (!isShaparakRequest)
                {
                    var validAccounts = dispatcherMessage.ValidAccounts.Split(',');
                    if (string.IsNullOrWhiteSpace(requestItem.AccountNumber) || string.IsNullOrWhiteSpace(requestItem.FromDate) ||
                        string.IsNullOrWhiteSpace(requestItem.ToDate))
                        throw new MediatorException("Invalid Input", 1038);
                    if (!validAccounts.Contains(requestItem.AccountNumber))
                        throw new MediatorException("Invalid Accounts", 1038);
                }


                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""view-deposit-transactions-by-account-number"">
                                <parameter key=""UID"" value=""{requestItem?.UID}"" type=""constant""/>
                                <parameter key=""accountNumber"" value=""{requestItem?.AccountNumber}"" type=""constant""/>
                                <parameter key=""fromDate"" value=""{requestItem?.FromDate?.AddSlashToDateString()}"" type=""constant""/>
                                <parameter key=""toDate"" value=""{requestItem?.ToDate?.AddSlashToDateString()}"" type=""constant""/>
                                <parameter key=""fromTime"" value=""{requestItem?.FromTime?.AddColonToTimeString()}"" type=""constant""/>
                                <parameter key=""toTime"" value=""{requestItem?.ToTime?.AddColonToTimeString()}"" type=""constant""/>
                                <parameter key=""resultCount"" value="""" type=""constant""/>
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

            var resultResponse = string.Empty;
            Message resultMessage;
            switch (serializedResult)
            {
                case ResponseModel result:
                    var rsCode = result.ViewDepositTransactionsInfoVO?.FirstOrDefault()?.RsCode;
                    if (rsCode != "DE_01" || result.ViewDepositTransactionsInfoVO.Count == 1 && result.ViewDepositTransactionsInfoVO[0].AccountNumber == null)
                        result.ViewDepositTransactionsInfoVO.Clear();

                    resultMessage = await requestManager.GetThirdPartyResultMessages("Core", rsCode);
                    resultResponse = TemplateResult(resultMessage, result);
                    break;
                case GeneralVO result:
                    resultMessage = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    resultResponse = new
                    {
                        IsSuccess = resultMessage.RsCode == 1,
                        Message = resultMessage.FaMessage,
                        resultMessage.RsCode,
                        ResultData = result
                    }.ToJson();
                    break;
            }

            dispatcherMessage.EndPointResponse = resultResponse;
            dispatcherMessage.ContentType = "application/json";

            if (dispatcherMessage.GetExtraValue<bool>("IsShaparakRequest"))
            {
                dispatcherMessage.SetExtraValue("StatementInquiryResponse", dispatcherMessage.EndPointResponse);
                dispatcherMessage.FlowState = true;
            }
        }

        private string TemplateResult(Message message, ResponseModel model = null)
        {
            List<IResultModel> obj = null;
            if (model != null)
                obj = model.ViewDepositTransactionsInfoVO
                    .Select(SuccessResultModel.Set)
                    .ToList<IResultModel>();

            return ResultModel.Set(message, obj).ToJson();
        }

    }
}
