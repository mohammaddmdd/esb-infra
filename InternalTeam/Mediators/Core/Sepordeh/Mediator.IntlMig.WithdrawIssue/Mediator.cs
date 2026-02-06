using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IntlMig.WithdrawIssue
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<WithdrawIssueRequest>();

                var (billSerialNumber, secondaryBillSerialNumber) = await requestManager.GetBillSerialNumber("", "", requestItem.Amount);
                if (string.IsNullOrWhiteSpace(billSerialNumber))
                    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                requestItem.TransactionId = getTran.RequestTransactionId;

                var destDeposite = await requestItem.DestinationDepositNumber();

                var srcTopicBranchCode = "";
                var srcType = requestItem.SourceDepositNumber.GetDocumentType();
                if (srcType.docType == "TOPIC")
                    srcTopicBranchCode = requestItem.BranchCode.ToSafeString();

                var desTopicBranchCode = "";
                var desType = destDeposite.GetDocumentType();
                if (desType.docType == "TOPIC")
                    desTopicBranchCode = requestItem.BranchCode.ToSafeString();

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
                                <parameter key=""UID"" value=""{requestItem.TransactionId}"" type=""constant""/>                                        
                                <parameter key=""comment"" value=""{requestItem.Comment}"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""{billSerialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{requestItem.SourceDepositNumber.GetDocumentType().docType},{requestItem.SourceDepositNumber}{srcTopicBranchCode},true,{requestItem.Amount}#{destDeposite.GetDocumentType().docType},{destDeposite}{desTopicBranchCode},false,{requestItem.Amount}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{requestItem.ItemComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(requestItem.TransactionId)}"" type=""constant""/>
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
                    SecondaryBillSerialNumber = requestItem.TransactionId,
                    TransactionId = getTran.TransactionId,
                    ClientId = dispatcherMessage.ClientId,
                    BillSerialNumber = billSerialNumber,
                    DestAccList = new List<object>
                {
                    new {
                        DestinationAccount = destDeposite,
                        DestinationAmount = requestItem.Amount
                    }
                }.ToJson()
                };

                dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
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
                var stringBuilderResult = new StringBuilder();
                stringBuilderResult.AppendFormat("<Result>");
                stringBuilderResult.AppendFormat(dispatcherMessage.EndPointResponse);
                stringBuilderResult.AppendFormat("</Result>");

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await stringBuilderResult.ToString().XmlDeserialize<Result>());

                string result;
                Message message;
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;
                if (serializedResult is Result endpointResult)
                {
                    var response = endpointResult?.list?.FirstOrDefault();
                    message = await requestManager.GetThirdPartyResultMessages("Core", response?.rsCode);

                    if (message.RsCode == 1)
                    {
                        result = new
                        {
                            message.RsCode,
                            IsSuccess = message.RsCode == 1,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                TransactionNumber = response?.transactionCode ?? "",
                                DocNumber = response?.otherValues.GetValue("documentNumber") ?? ""
                            }
                        }.ToJson();
                        transactionObject.DocNumber = response?.otherValues.GetValue("documentNumber");
                    }
                    else
                    {
                        result = new
                        {
                            message.RsCode,
                            IsSuccess = message.RsCode == 1,
                            Message = response?.errorMessage ?? message.FaMessage
                        }.ToJson();
                    }
                    transactionObject.Message = response?.errorMessage;
                    transactionObject.ErrorCode = response?.rsCode;
                    transactionObject.TransactionCode = response?.transactionCode;
                }
                else
                {
                    var response = serializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", response?.rsCode);
                    result = new
                    {
                        message.RsCode,
                        IsSuccess = message.RsCode == 1,
                        Message = response?.errorMessage ?? message.FaMessage
                    }.ToJson();

                    transactionObject.Message = response?.errorMessage;
                    transactionObject.ErrorCode = response?.rsCode;
                    transactionObject.TransactionCode = response?.transactionCode;
                }

                transaction.RsCode = message.RsCode;
                transactionObject.IsSuccess = message.RsCode == 1;
                dispatcherMessage.FlowState = message.RsCode == 1;

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        public string DocumentItemExtraInfo(string transactionId)
        {
            if (string.IsNullOrEmpty(transactionId))
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";

            var documentItemExtraInfo = new StringBuilder();

            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{transactionId}',");
            systemMetaData.Append("'gateType':'Esb'");

            documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}");
            return documentItemExtraInfo.ToString();
        }
    }
}
