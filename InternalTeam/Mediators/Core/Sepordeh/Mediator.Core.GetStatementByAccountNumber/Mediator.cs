using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Core.GetStatementByAccountNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
             
                var mainAccountNumber = dispatcherMessage.GetExtraValue<string>("MainAccountNumber");
                ValidateAccount(requestModel.AccountNumber, mainAccountNumber);
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var accountNumber = string.IsNullOrEmpty(mainAccountNumber) ? requestModel.AccountNumber : mainAccountNumber;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">       
                                <usecase name=""view-deposit-transactions-by-account-number"">        
                                    <parameter key=""UID"" value=""{requestModel.UID}"" type=""constant""/>             
                                    <parameter key=""accountNumber"" value=""{accountNumber}"" type=""constant""/>                  
                                    <parameter key=""fromDate"" value=""{requestModel.FromDate}"" type=""constant""/>                       
                                    <parameter key=""toDate"" value=""{requestModel.ToDate}"" type=""constant""/>                            
                                    <parameter key=""fromTime"" value=""{requestModel.FromTime}"" type=""constant""/>                                 
                                    <parameter key=""toTime"" value=""{requestModel.ToTime}"" type=""constant""/>                                      
                                    <parameter key=""resultCount"" value=""{requestModel.ResultCount}"" type=""constant""/>                                           
                                    <parameter key=""firstResult"" value=""{requestModel.FirstResult}"" type=""constant""/>                                                
                                </usecase>
                            </usecases>
                       </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch("MediatorInflowExc", ex);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void ValidateAccount(string accountNumber,string mainAccountNumber)
        {
            if(string.IsNullOrEmpty(accountNumber) && string.IsNullOrEmpty(mainAccountNumber))
            throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccountNumber" , ParamPath= "AccountNumber" } });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var firstRecord = responseModel?.ViewDepositTransactionsInfoVOList?.FirstOrDefault();
                var message = await requestManager.GetThirdPartyResultMessages("core", firstRecord?.RsCode ?? "0");
                if (firstRecord == null || responseModel?.ViewDepositTransactionsInfoVOList?.Count == 1 && firstRecord?.RsCode.ToLower() != "de_01")
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = firstRecord?.ErrorMessage ?? message.FaMessage
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = responseModel.ViewDepositTransactionsInfoVOList.Select(a => new
                        {
                            a.AccountNumber,
                            a.BalanceAmount,
                            Bed = string.IsNullOrWhiteSpace(a.Bed) ? "0" : a.Bed,
                            Bes = string.IsNullOrWhiteSpace(a.Bes) ? "0" : a.Bes,
                            a.TransactionDate,
                            a.TransactionTime,
                            a.SideNationalCode,
                            DocNumber = a.EventTypeName,
                            a.OperatorCode,
                            a.SpecialNumber,
                            a.OptionalDescription,
                            SideImd = a.OtherValues?.GetValue("sideimd") ?? string.Empty,
                            TerminalNumber = a.OtherValues?.GetValue("terminalnumber") ?? string.Empty,
                            AcquirerImd = a.OtherValues?.GetValue("acquirerimd") ?? string.Empty,
                            SideCardNumber = a.OtherValues?.GetValue("sidecardnumber") ?? string.Empty,
                            PursuitNumber = a.OtherValues?.GetValue("pursuitnumber") ?? string.Empty,
                            SideName = a.OtherValues?.GetValue("sidename") ?? string.Empty,
                            SideAccountNumber = a.OtherValues?.GetValue("sideaccountnumber") ?? string.Empty,
                            Rrn = a.OtherValues?.GetValue("rrn") ?? string.Empty,
                            AcquireCode = a.OtherValues?.GetValue("acquirecode") ?? string.Empty,
                            AcquireName = a.OtherValues?.GetValue("acquirename") ?? string.Empty,
                            CardNumber = a.OtherValues?.GetValue("cardnumber") ?? string.Empty,
                            SequenceCounter = a.OtherValues?.GetValue("sequenceCounter") ?? string.Empty,
                            TransferMoneyBillNumber = a.OtherValues?.GetValue("transferMoneyBillNumber") ?? string.Empty,
                            BankName = a.OtherValues?.GetValue("bankName") ?? string.Empty,
                            TransactionSideDestDepositNum = a.OtherValues?.GetValue("transactionSideDestDepositNum") ?? string.Empty,
                            TransactionSideFirstName = a.OtherValues?.GetValue("transactionSideFirstName") ?? string.Empty,
                            BankCode = a.OtherValues?.GetValue("bankCode") ?? string.Empty,
                            SrcCardNumber = a.OtherValues?.GetValue("srcCardNumber") ?? string.Empty,
                            ChequeNumbers = a.OtherValues?.GetValue("chequeNumbers") ?? string.Empty,
                            TerminalCode = a.OtherValues?.GetValue("terminalCode") ?? string.Empty,
                            TransactionChannel = a.OtherValues?.GetValue("transactionChannel") ?? string.Empty,
                            SecondaryBillSerialNumber = a.OtherValues?.GetValue("secondaryBillSerialNumber") ?? string.Empty,
                            TransactionSideLastName = a.OtherValues?.GetValue("transactionSideLastName") ?? string.Empty,
                            DestDepositNumber = a.OtherValues?.GetValue("destDepositNumber") ?? string.Empty,
                            TransactionSideSrcDepositNum = a.OtherValues?.GetValue("transactionSideSrcDepositNum") ?? string.Empty,
                            EventTypeName = a.OtherValues?.GetValue("eventTypeName") ?? string.Empty
                        })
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
