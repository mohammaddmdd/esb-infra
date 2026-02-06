using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.MediatorResults;

namespace Mediator.CoreIntg.DepositIssue
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            DepositIssueRequest requestItem = null;
            try
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<DepositIssueRequest>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }

            if (requestItem != null)
            {
                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess && string.IsNullOrEmpty(getTran.Response.Body))
                {
                    logger.MediatorInFlowData("Failed to Generate TransactionId");
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    CreateFailedResponse(dispatcherMessage, message);
                }
                else if (!string.IsNullOrEmpty(getTran.Response.Body))
                {
                    try
                    {
                        var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                        var body = getTran.Response.Body.JsonDeserialize<SuccessResultModel>();
                        var endResult = new EsbOldResultModel<SuccessResultModel> { IsSuccess = true, Message = message.FaMessage, RsCode = message.RsCode, OldResultData = body };
                        dispatcherMessage.EndPointResponse = endResult.ToJson();
                    }
                    catch (Exception ex)
                    {
                        logger.MediatorInFlowCatch(ex.Message, ex);
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                        return;
                    }
                }
                else
                {
                    requestItem.UID = getTran.RequestTransactionId;

                    var transferMoneyBillNumber = await requestManager.GetBillSerialNumber(requestItem.CreditorDepositNumber, requestItem.TransferMoneyBillNumber.ToString(), requestItem.Amount);

                    if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
                    {
                        logger.MediatorInFlowData("Invalid transferMoneyBillNumber");
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                    }
                    else
                    {
                        var mediatorOptions = dispatcherMessage.ApiOptions;
                        string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                        string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                        string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                        string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                        dispatcherMessage.X_Www_Form_Urlencoded_Content =
                            $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""deposit-issue-document-with-box"" transactionId=""{getTran.RequestTransactionId}"">
                                            <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>
                                            <parameter key=""documentSerialNumber"" value=""{requestItem.DocumentSerialNumber}"" type=""constant""/>
                                            <parameter key=""nationalCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                                            <parameter key=""debtorDepositNumber"" value=""{requestItem.DebtorDepositNumber}"" type=""constant""/>
                                            <parameter key=""creditorDepositNumber"" value=""{requestItem.CreditorDepositNumber}"" type=""constant""/>
                                            <parameter key=""comment"" value=""{requestItem.Comment}"" type=""constant""/>
                                            <parameter key=""transferMoneyBillNumber"" value=""{transferMoneyBillNumber.billSerialNumber}"" type=""constant""/>
                                            <parameter key=""debtorItemComment"" value=""{requestItem.DebtorItemComment}"" type=""constant""/>
                                            <parameter key=""creditorItemComment"" value=""{requestItem.CreditorItemComment}"" type=""constant""/>
                                            <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                                            <parameter key=""secondaryBillSerialNumber"" value=""{transferMoneyBillNumber.secondaryBillSerialNumber}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                        var issueTransaction = new IssueTransaction
                        {
                            Amount = requestItem.Amount,
                            IsSuccess = false,
                            SrcAccNo = requestItem.DebtorDepositNumber,
                            TransactionId = getTran.TransactionId,
                            ClientId = dispatcherMessage.ClientId,
                            BillSerialNumber = transferMoneyBillNumber.billSerialNumber,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            DestAccList = requestItem.CreditorDepositNumber
                        };

                        dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction,TransactionKind.IssueDocument));
                    }
                }
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                var stringBuilderResult = new StringBuilder();
                stringBuilderResult.Append("<Response>");
                stringBuilderResult.Append(dispatcherMessage.EndPointResponse);
                stringBuilderResult.Append("</Response>");

                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await stringBuilderResult.ToString().XmlDeserialize<Response>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;

                int rsCode;

                if (serializedResult is Response castModel)
                {
                    rsCode = await requestManager.MapRSCodeCoreToEdgham(castModel?.TransferMoneyReturnVO?.rsCode);
                    castModel.TransferMoneyReturnVO.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : castModel.TransferMoneyReturnVO?.errorMessage;
                    dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = SuccessResultModel.Set(rsCode, transaction.TransactionId, castModel.TransferMoneyReturnVO).ToJson();

                    transactionObject.DocNumber = castModel?.TransferMoneyReturnVO?.otherValues.GetValue("documentNumber");
                    transactionObject.TransactionCode = castModel?.TransferMoneyReturnVO?.transactionCode;
                    transactionObject.ErrorCode = castModel?.TransferMoneyReturnVO?.rsCode;
                    transactionObject.Message = castModel?.TransferMoneyReturnVO?.errorMessage;

                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    rsCode = await requestManager.MapRSCodeCoreToEdgham(generalModel?.rsCode);
                    generalModel.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : generalModel.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(rsCode, transaction.TransactionId, generalModel).ToJson();

                    transactionObject.TransactionCode = generalModel?.transactionCode;
                    transactionObject.ErrorCode = generalModel?.rsCode;
                    transactionObject.Message = generalModel?.errorMessage;
                }
                transaction.RsCode = rsCode;
                transactionObject.IsSuccess = rsCode == 1;
                dispatcherMessage.FlowState = transactionObject.IsSuccess;
                dispatcherMessage.ContentType = "application/json";
            }
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
