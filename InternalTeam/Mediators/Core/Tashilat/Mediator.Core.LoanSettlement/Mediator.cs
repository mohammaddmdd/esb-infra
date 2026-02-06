using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Globalization;
using System.Collections.Generic;

namespace Mediator.Core.LoanSettlement
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                await ValidateRequest(requestItem);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId", getTran.RsCode);


                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""settle-loan-esb-1"" transactionId =""{getTran.RequestTransactionId}"">
                    <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
                    <parameter key=""type"" value=""{requestItem.Type}""/>
                    <parameter key=""amount"" value=""{requestItem.Amount}""/>
                    <parameter key=""glEntity"" value=""{requestItem.GlEntity}""/>
                    <parameter key=""effectiveDate"" value=""{requestItem.EffectiveDate}""/>
                    <parameter key=""location"" value=""{requestItem.Location}""/>
                    <parameter key=""interestGlEntity"" value=""{requestItem.InterestGlEntity}""/>
                            </usecase>
                        </usecases>
                    </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                string accessToken = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }

                var amount = Convert.ToInt64(requestItem.Amount);
                var installmentPaymentDetail = new InstallmentPaymentTransaction
                {
                    TransactionId = getTran.TransactionId,
                    Amount = amount,
                    SourceAccount = requestItem.GlEntity,
                    Type = requestItem.Type,
                    FileNumber = requestItem.FileNumber,
                    EffectiveDate = requestItem.EffectiveDate,
                    Location = requestItem.Location,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };
                dispatcherMessage.Transactions.Add(new Transaction<InstallmentPaymentTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, installmentPaymentDetail, TransactionKind.LoanSettlement));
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
                Message message;

                await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;

                string endpointResponse;
                if (deserializedResult is List result)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.SearchLoanFileVO.rsCode);

                    if (result.SearchLoanFileVO.rsCode.ToLower() == "lo_01")
                    {
                        var transactionDate = ConvertToString(PersianDateTimeHelper.Now, "yyyy/MM/dd HH:mm:ss");

                        var transactionCode = result.SearchLoanFileVO.transactionCode;
                        endpointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                TransactionCode = transactionCode,
                                TransactionDate = transactionDate
                            }
                        }.ToJson();
                        transactionObject.Message = message.FaMessage;
                        transactionObject.TransactionCode = transactionCode;
                    }
                    else
                    {
                        endpointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = result.SearchLoanFileVO.errorMessage
                        }.ToJson();
                    }
                    transactionObject.ErrorCode = result.SearchLoanFileVO.rsCode;
                    transactionObject.Message = result.SearchLoanFileVO.errorMessage;
                }
                else
                {
                    var generalResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalResult.rsCode);
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = generalResult.errorMessage
                    }.ToJson();
                    transactionObject.ErrorCode = generalResult.rsCode;
                    transactionObject.Message = generalResult.errorMessage;
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                transaction.RsCode = message.RsCode;
                transactionObject.IsSuccess = message.RsCode == 1;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private async Task ValidateRequest(RequestModel requestItem)
        {
            if (string.IsNullOrEmpty(requestItem.EffectiveDate))
            {
                requestItem.EffectiveDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString();
            }

            var errorItems = new List<ErrorItem>();

            if (!requestItem.EffectiveDate.IsPersianDateValid())
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "EffectiveDate" });
            }

            if (string.IsNullOrEmpty(requestItem.Amount))
            {
                errorItems.Add(new ErrorItem { Code = 2941, ParamName = "Amount" });
            }

            if (requestItem.Amount.Any(char.IsLetter))
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "Amount" });
            }

            if (errorItems.Any())
            {
                throw new MediatorException("", 1038, errorItems);
            }
        }

        public string ConvertToString(PersianDateTimeHelper persianDate, string format)
        {
            var dateTimeString = format.Trim();
            dateTimeString = dateTimeString.Replace("yyyy", persianDate.Year.ToString(CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("MM", persianDate.Month.ToString("00", CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("dd", persianDate.Day.ToString("00", CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("HH", persianDate.Hour.ToString("00", CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("mm", persianDate.Minute.ToString("00", CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("ss", persianDate.Second.ToString("00", CultureInfo.InvariantCulture));
            dateTimeString = dateTimeString.Replace("fff", persianDate.Millisecond.ToString("000", CultureInfo.InvariantCulture));

            return dateTimeString;
        }
    }
}
