using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MediatorResults;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CoreIng.TransferMoney
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestType requestItem = null;
            try
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestType>();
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
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    var body = getTran.Response.Body.JsonDeserialize<SuccessResultModel>();
                    var endResult = new EsbOldResultModel<SuccessResultModel> { IsSuccess = true, Message = message.FaMessage, RsCode = message.RsCode, OldResultData = body };
                    dispatcherMessage.EndPointResponse = endResult.ToJson();
                }
                else
                {
                    requestItem.UID = getTran.RequestTransactionId;

                    var transferMoneyBillNumber = await requestManager.GetBillSerialNumber(requestItem.DestinationDepositNumber, requestItem.TransferMoneyBillNumber, requestItem.Amount);

                    if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
                    {
                        logger.MediatorInFlowData("Invalid transferMoneyBillNumber");
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                    }
                    else
                    {
                        var comment = $"انتقال وجه به مبلغ {requestItem.Amount} از {requestItem.SourceDepositNumber.GetDocumentType().faName} {requestItem.SourceDepositNumber} به {requestItem.DestinationDepositNumber.GetDocumentType().faName} {requestItem.DestinationDepositNumber}";

                        var itemComment = $"{comment}#{comment}";
                        if (!string.IsNullOrWhiteSpace(requestItem.ItemComment))
                            itemComment = $"{comment}#{comment}-{requestItem.ItemComment}";

                        var mediatorOptions = dispatcherMessage.ApiOptions;
                        var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                        var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                        var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                        var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                        dispatcherMessage.X_Www_Form_Urlencoded_Content =
                            $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{getTran.RequestTransactionId}"">
                            <request no=""1"">
                                <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>                                
                                <parameter key=""comment"" value=""سند انتقال وجه - ادغام"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{(string.IsNullOrWhiteSpace(requestItem.BranchCode) ? currentBranch : requestItem.BranchCode)}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""{transferMoneyBillNumber.billSerialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{requestItem.SourceDepositNumber.GetDocumentType().docType},{requestItem.SourceDepositNumber},true,{requestItem.Amount}#{requestItem.DestinationDepositNumber.GetDocumentType().docType},{requestItem.DestinationDepositNumber},false,{requestItem.Amount}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{itemComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(transferMoneyBillNumber.secondaryBillSerialNumber)}"" type=""constant""/>                                
                            </request>
                        </usecase>
                    </usecases>
                    </list>";
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                        var issueTransaction = new IssueTransaction
                        {
                            Amount = requestItem.Amount,
                            IsSuccess = false,
                            SrcAccNo = requestItem.SourceDepositNumber,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            TransactionId = getTran.TransactionId,
                            ClientId = dispatcherMessage.ClientId,
                            BillSerialNumber = transferMoneyBillNumber.billSerialNumber,
                            DestAccList = new List<object> {
                                new {
                                DestinationAccount = requestItem.DestinationDepositNumber,
                                DestinationAmount = requestItem.Amount
                                     }
                            }.ToJson()
                        };

                        dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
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
                stringBuilderResult.AppendFormat("<Response>");
                stringBuilderResult.AppendFormat(dispatcherMessage.EndPointResponse);
                stringBuilderResult.AppendFormat("</Response>");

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
                    var response = castModel?.list?.FirstOrDefault();

                    rsCode = await requestManager.MapRSCodeCoreToEdgham(response?.rsCode);
                    response.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : response.errorMessage;
                    dispatcherMessage.EndPointResponse = SuccessResultModel.Set(rsCode, transaction.TransactionId, response).ToJson();

                    transactionObject.DocNumber = response?.otherValues.GetValue("documentNumber");
                    transactionObject.Message = response.errorMessage;
                    transactionObject.ErrorCode = response.rsCode;
                    transactionObject.ErrorCode = response.rsCode;
                    transactionObject.TransactionCode = response.transactionCode;
                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    rsCode = await requestManager.MapRSCodeCoreToEdgham(generalModel?.rsCode);
                    generalModel.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : generalModel.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(rsCode, transaction.TransactionId, generalModel).ToJson();

                    transactionObject.Message = generalModel.errorMessage;
                    transactionObject.ErrorCode = generalModel.rsCode;
                    transactionObject.TransactionCode = generalModel.transactionCode;
                }
                transaction.RsCode = rsCode;
                transactionObject.IsSuccess = rsCode == 1;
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
        public string DocumentItemExtraInfo(string secondaryBillSerialNumber)
        {
            if (string.IsNullOrEmpty(secondaryBillSerialNumber))
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";

            var documentItemExtraInfo = new StringBuilder();

            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{secondaryBillSerialNumber}',");
            systemMetaData.Append("'gateType':'Esb'");

            documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}#{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}");
            return documentItemExtraInfo.ToString();
        }
    }
}
