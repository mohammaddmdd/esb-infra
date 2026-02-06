using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Core.BatchOpenDepositWithInterest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var OpenDepositModelList = requestContent.JsonDeserialize<List<OpenDepositModel>>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string maximumOpenDepositAllowed = mediatorOptions["MaximumOpenDepositAllowed"];
                if (OpenDepositModelList.Count > Convert.ToInt32(maximumOpenDepositAllowed))
                {
                    var message = await requestManager.GetResultMessageByRsCode(15);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                        transactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " +
                                          DateTime.Now.ToString("hh:mm:ss")
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var responseList = dispatcherMessage.GetExtraValue<List<object>>("ResponseList");
                    var index = 0;

                    if (responseList != null)
                        index = responseList.Count;
                    else
                    {
                        responseList = new List<object>();
                        dispatcherMessage.SetExtraValue("ResponseList", responseList);
                    }

                    bool IsListFinished = false;
                    if (index == OpenDepositModelList.Count - 1)
                    {
                        IsListFinished = true;
                        dispatcherMessage.SetExtraValue("IsListFinished", IsListFinished);

                    }

                    OpenDepositModel openDepositModel = OpenDepositModelList[index];

                    var isESBTransactionIdFormat =
                        await requestManager.CheckTransactionIdFormat(openDepositModel.TransactionId,
                            dispatcherMessage.Client);
                    if (!isESBTransactionIdFormat.IsSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(isESBTransactionIdFormat.rsCode);
                        responseList.Add(SetUnsuccessResult(message, openDepositModel.TransactionId, false));
                        if (IsListFinished)
                            dispatcherMessage.EndPointResponse = responseList.ToJson();
                        else
                        {
                            dispatcherMessage.RepeatMediatorStep = true;
                            dispatcherMessage.FlowState = false;
                            dispatcherMessage.IsPreMediationStep = true;
                        }
                    }
                    else
                    {

                        dispatcherMessage.SetExtraValue("TransactionId", openDepositModel.TransactionId);

                        string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                        string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                        string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                        var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                        dispatcherMessage.X_Www_Form_Urlencoded_Content =
                            $@"<list>
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{(string.IsNullOrEmpty(openDepositModel.CurrentBranchCode) ? currentBranch : openDepositModel.CurrentBranchCode)}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                    <usecase pattern=""open-simple-special-deposi-with-interest.txt"" subsystem=""deposit"" name=""open-simple-special-deposit-with-interest"">
                        <request no=""1""/>
                        <request no=""2"">
                        <parameter key=""customerNumber"" value=""{openDepositModel.CustomerNumber}"" type=""constant""/>
                        <parameter key=""depositType"" value=""{openDepositModel.DeposType}"" type=""constant""/>
                        <parameter key=""currency"" value=""select isoCode from SwiftInfo where swiftCode='{openDepositModel.Currency}'"" type=""query""/>
                        <parameter key=""sourceDeposit"" value=""{openDepositModel.SourceDeposit}"" type=""constant""/>
                        <parameter key=""destDeposit"" value=""{openDepositModel.DestDeposit}"" type=""constant""/>
                        <parameter key=""amount"" value=""{openDepositModel.Amount}"" type=""constant""/>
                        <parameter key=""transactionId"" value=""{openDepositModel.TransactionId}"" type=""constant""/>
                        </request>
                    </usecase>
                </usecases>
                </list>";
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                    }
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
            var isListFinished = dispatcherMessage.GetExtraValue<bool>("IsListFinished");
            var responseList = dispatcherMessage.GetExtraValue<List<object>>("ResponseList");

            object result;

            var transactionId = dispatcherMessage.GetExtraValue<string>("TransactionId");
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1060);
                result = SetUnsuccessResult(message, transactionId, false);

            }
            else
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;

                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<Response>());

                if (serializedResult is Response castModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.TransferMoneyReturnVO.RsCode);
                    if (message.RsCode == 1)
                        result = SetSuccessResult(message, castModel.TransferMoneyReturnVO, transactionId);
                    else
                    {
                        bool isSuccess = castModel.TransferMoneyReturnVO.RsCode.ToLower() == "ge_98";
                        message.FaMessage = castModel.TransferMoneyReturnVO.ErrorMessage;
                        result = SetUnsuccessResult(message, transactionId, isSuccess);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    message.FaMessage = generalModel.errorMessage;
                    result = SetUnsuccessResult(message, transactionId, false);
                }
            }
            responseList.Add(result);
            dispatcherMessage.EndPointResponse = null;

            if (isListFinished)
            {
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    Message = "عملیات با موفقیت انجام شد",
                    RsCode = 1,
                    ResultData = responseList
                }.ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            else
                dispatcherMessage.RepeatMediatorStep = true;
        }

        private object SetUnsuccessResult(Message message, string transactionId, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                message.RsCode,
                Message = message.FaMessage,
                TransactionId = transactionId,
                transactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss")
            };
        }

        private object SetSuccessResult(Message message, TransferMoneyReturnVO data, string transactionId)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                TransactionDate = data.ResponseDateTime.Replace("-", " ").Substring(0, 19),
                data.DepositNumber,
                data.CurrentAmount,
                data.CurrentWithdrawableAmount,
                TransactionId = transactionId
            };
        }
    }
}
