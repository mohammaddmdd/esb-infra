using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.GetTransactionBySpecialNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var url = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                var requestItem = await dispatcherMessage.DeserializeBody<ViewDepositTransactionsRequest>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list>
                      <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                        <usecase name=""DEPOSIT_BILL"" subsystem=""deposit"" pattern=""view-deposit-transactions.txt"">
                        <request no=""1""/>
                        <request no=""2""/>
                        <request no=""3"">
                          <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}"" type=""constant""/>
                          <parameter key=""currencies"" value=""364"" type=""constant""/>
                          <parameter key=""fromDate"" value=""{requestItem.FromDate}"" type=""constant""/>
                          <parameter key=""toDate"" value=""{requestItem.ToDate}"" type=""constant""/>
                          <parameter key=""transactionCount"" value=""25000"" type=""constant""/>
                          <parameter key=""fromTime"" value=""00:00:00"" type=""constant""/>
                          <parameter key=""toTime"" value=""23:59:00"" type=""constant""/>                                  
                        </request>                      
                        </usecase>
                     </usecases>
                   </list>";

                logger.MediatorDispatcherMessageContent(dispatcherMessage.X_Www_Form_Urlencoded_Content);
                dispatcherMessage.EndPointModel.EndPointUri = url;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.SetExtraValue("TransferMoneyBillNumber", requestItem.TransferMoneyBillNumber);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }



        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var transferMoneyBillNumber = dispatcherMessage.GetExtraValue<string>("TransferMoneyBillNumber");
            //var stringBuilderResult = new StringBuilder();
            //stringBuilderResult.AppendFormat("<Result>");
            //stringBuilderResult.AppendFormat(dispatcherMessage.EndPointResponse);
            //stringBuilderResult.AppendFormat("</Result>");

            var input = dispatcherMessage.EndPointResponse;
            dynamic serializedResult = null;

            await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async cancellationToken => serializedResult = await input.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => serializedResult = await input.XmlDeserialize<Response>());

            switch (serializedResult)
            {
                case Response result:

                    if (result.DepositTransactionLogs.RsCode == "DE_01")
                    {
                        var logs = result.DepositTransactionLogs.Logs.DepositLogVOList
                            .Where(a => a.OtherValues.GetValue("transferMoneyBillNumber") == transferMoneyBillNumber)
                            .Select(a => new
                            {
                                CreditorAmount = long.TryParse(a.CreditorAmount, out long creditorAmount)
                                    ? creditorAmount
                                    : 0,
                                DebtorAmount = long.TryParse(a.DebtorAmount, out long debtorAmount) ? debtorAmount : 0,
                                a.BranchCode,
                                MachineIp = a.MachineIP,
                                a.DepositNumber,
                                Amount = long.TryParse(a.Amount, out long amount) ? amount : 0,
                                a.EventTypeName,
                                a.TransactionAmount,
                                a.Date,
                                a.Time,
                                a.Description,
                                a.UserCode,
                                a.CurrencyName,
                                a.TransactionCode,
                                a.ErrorMessage,
                                a.ResponseTimeMillis,
                                a.RequestId,

                                TransferMoneyBillNumber = a.OtherValues.GetValue("transferMoneyBillNumber"),
                                TransactionSideLastName = a.OtherValues.GetValue("transactionSideLastName"),
                                UniqueField = a.OtherValues.GetValue("uniqueField"),
                                InitDocumentNumber = a.OtherValues.GetValue("initDocumentNumber"),
                                TransactionSideFirstName = a.OtherValues.GetValue("transactionSideFirstName"),

                                TransactionSideDestDepositNum = a.OtherValues.GetValue("transactionSideDestDepositNum"),

                                ChequeNumbers = a.OtherValues.GetValue("chequeNumbers"),

                                TransactionSideSrcDepositNum = a.OtherValues.GetValue("transactionSideSrcDepositNum")
                            });
                        var message = await requestManager.GetThirdPartyResultMessages("Core",
                            result.DepositTransactionLogs.RsCode);

                        if (logs.FirstOrDefault() == null && message.RsCode == 1)
                            message = await requestManager.GetResultMessageByRsCode(1016);

                        dispatcherMessage.EndPointResponse = new
                        {
                            message.RsCode,
                            Message = message.FaMessage,
                            IsSuccess = message.RsCode == 1,
                            ResultData = logs.FirstOrDefault()
                        }.ToJson();
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core",
                            result.DepositTransactionLogs.RsCode);
                        dispatcherMessage.EndPointResponse = new
                        {
                            message.RsCode,
                            Message = result.DepositTransactionLogs.ErrorMessage,
                            IsSuccess = false
                        }.ToJson();
                    }

                    break;
                case GeneralVO generalVo:
                    dispatcherMessage.EndPointResponse = new
                    {
                        (await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode)).RsCode,
                        Message = generalVo.errorMessage,
                        IsSuccess = false,
                    }.ToJson();
                    break;
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
