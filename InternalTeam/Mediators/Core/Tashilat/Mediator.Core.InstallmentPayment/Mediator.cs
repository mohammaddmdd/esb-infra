using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Core.InstallmentPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (IsBadRequest(requestItem))
                    throw new MediatorException("Bad Req Check input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Type" } });

                var getTran = await dispatcherMessage.GetTransactionIdVer02();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId", getTran.RsCode);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                 <list version=""2"">
                                                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                        <usecase name=""receive-installment"" transactionId=""{getTran.RequestTransactionId}"">
                                                                            <parameter key=""glEntity"" value=""{requestItem.AccountNumber}""/>
                                                                            <parameter key=""type"" value=""{requestItem.Type}""/>
                                                                            <parameter key=""amount"" value=""{requestItem.Amount}""/>
                                                                            <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
                                                                            <parameter key=""effectiveDate"" value=""{requestItem.EffectiveDate}""/>
                                                                            <parameter key=""transferMoneyBillNumber"" value=""{requestItem.TransferMoneyBillNumber}""/>
                                                                            <parameter key=""location"" value=""{requestItem.Location}""/>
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

                var installmentPaymentDetail = new InstallmentPaymentTransaction
                {
                    TransactionId = requestItem.TransactionId,
                    Amount = requestItem.Amount,
                    SourceAccount = requestItem.AccountNumber,
                    Type = requestItem.Type,
                    FileNumber = requestItem.FileNumber,
                    EffectiveDate = requestItem.EffectiveDate,
                    Location = requestItem.Location,
                    MetaData = new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };

                dispatcherMessage.Transactions.Add(new Transaction<InstallmentPaymentTransaction>(
                    requestItem.TransactionId, dispatcherMessage.ClientId, installmentPaymentDetail,
                    TransactionKind.InstallmentPayment));
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private bool IsBadRequest(RequestModel requestItem)
        {
            return !string.IsNullOrEmpty(requestItem.Type) && !Enum.IsDefined(typeof(Type), requestItem.Type);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic deserializedResult = null;
            Message message;
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;

            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                message = await requestManager.GetResultMessageByRsCode(1075);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
                message = await requestManager.GetResultMessageByRsCode(804);
                transactionObject.ErrorCode = message.RsCode.ToString();
                transactionObject.Message = message.FaMessage;
                dispatcherMessage.FlowState = false;
            }
            else
            {
                await Policy<dynamic>
           .Handle<InvalidOperationException>()
           .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
           .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                string endpointResponse = "";
                if (deserializedResult is List)
                {
                    var result = deserializedResult as List;
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.SearchLoanFileVO.FirstOrDefault().RsCode);

                    if (result.SearchLoanFileVO.Any(x => x.RsCode.ToLower() == "lo_01"))
                    {
                        var installmentVOs = result.SearchLoanFileVO.FirstOrDefault().InstallmentVOs.InstallmentVO;

                        for (int i = installmentVOs.Count() - 1; i >= 0; i--)
                        {
                            var lastInstallmentVO = installmentVOs[i];
                            if (lastInstallmentVO.InstallmentPaymentVOs.InstallmentPaymentVO == null || !lastInstallmentVO.InstallmentPaymentVOs.InstallmentPaymentVO.Any())
                            {
                                continue;
                            }
                            else
                            {
                                var transactionCode = lastInstallmentVO.InstallmentPaymentVOs.InstallmentPaymentVO.LastOrDefault().TransactionCode;
                                endpointResponse = new
                                {
                                    IsSuccess = true,
                                    message.RsCode,
                                    Message = message.FaMessage,
                                    TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss"),
                                    TransactionCode = transactionCode
                                }.ToJson();
                                transactionObject.Message = message.FaMessage;
                                transactionObject.TransactionCode = transactionCode;
                                break;
                            }
                        }

                    }
                    else if (result.SearchLoanFileVO.Any(x => x.RsCode.ToLower() == "lo_98") && string.IsNullOrEmpty(result.SearchLoanFileVO.FirstOrDefault().ErrorMessage))
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode(1038);
                        endpointResponse = new
                        {
                            IsSuccess = false,
                            errorMessage.RsCode,
                            Message = errorMessage.FaMessage
                        }.ToJson();
                    }
                    else
                    {
                        endpointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = result.SearchLoanFileVO.FirstOrDefault().ErrorMessage
                        }.ToJson();
                    }
                    transactionObject.ErrorCode = result.SearchLoanFileVO?.Select(x => x.RsCode).FirstOrDefault();
                    transactionObject.Message = result.SearchLoanFileVO.FirstOrDefault().ErrorMessage;
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = result.errorMessage
                    }.ToJson();
                    transactionObject.ErrorCode = result.rsCode;
                    transactionObject.Message = result.errorMessage;
                }


                dispatcherMessage.EndPointResponse = endpointResponse;
            }
            transaction.RsCode = message.RsCode;
            transactionObject.IsSuccess = message.RsCode == 1;
            dispatcherMessage.ContentType = "application/json";

        }
    }
    enum Type
    {
        DEPOSIT,
        ACCOUNT
    }
}
