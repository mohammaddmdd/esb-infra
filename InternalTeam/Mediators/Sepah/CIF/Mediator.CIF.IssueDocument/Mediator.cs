using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.IO;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using static Mediator.CIF.IssueDocument.IssueDocument;

namespace Mediator.CIF.IssueDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var issueDoc = GetIssueModelFromBodyByte(dispatcherMessage);

                if (issueDoc == null)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }
                
                issueDoc.FillDocumentType();
                issueDoc.CreateCommentWithTransKind();

                (string billSerialNumber, string secondaryBillSerialNumber) transferMoneyBillNumber = await requestManager.GetBillSerialNumber(issueDoc.SourceAccount, issueDoc.BillSerialNumber, issueDoc.SourceAmount);
                transferMoneyBillNumber.secondaryBillSerialNumber = (string.IsNullOrWhiteSpace(issueDoc.BillSerialNumber) ? transferMoneyBillNumber.secondaryBillSerialNumber : issueDoc.BillSerialNumber);

                if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
                {
                    var message = await requestManager.GetResultMessageByRsCode(33);
                    dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                issueDoc.TransactionId = getTran.RequestTransactionId;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = GetIssueDocumentXmlMessage(issueDoc, transferMoneyBillNumber, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var issueTransaction = new IssueTransaction
                {
                    Amount = issueDoc.SourceAmount,
                    IsSuccess = false,
                    SrcAccNo = issueDoc.SourceAccount,
                    TransactionId = getTran.TransactionId,
                    ClientId = dispatcherMessage.ClientId,
                    BillSerialNumber = issueDoc.BillSerialNumber,
                    SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                    DestAccList = issueDoc.Creditors.ToJson(),
                };

                dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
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
                var input = stringBuilderResult.ToString();
                dynamic deserializedResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await input.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await input.XmlDeserialize<Result>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;

                if (deserializedResult is Result endpointResult)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", endpointResult.list.First().rsCode);

                    if (endpointResult.list.All(e => e.rsCode.ToLower() == "de_01"))
                    {
                        var transferAccToCardResult = new
                        {
                            ActualAmount = endpointResult.list.FirstOrDefault()?.currentAmount,
                            AvailableAmount = endpointResult.list.FirstOrDefault()?.currentWithdrawableAmount,
                            ResponseDateTime = endpointResult.list.FirstOrDefault()?.responseDateTime,
                        };
                        dispatcherMessage.SetExtraValue("TransferAccToCardResult", transferAccToCardResult.ToJson());
                        var documentNumber = endpointResult.list.FirstOrDefault()?.otherValues.GetValue("documentNumber");
                        dispatcherMessage.SetExtraValue("DocumentNumber", documentNumber.ToJson());
                        transactionObject.DocNumber = documentNumber;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = FillFailedResponse(endpointResult.list.First().errorMessage);
                        dispatcherMessage.FlowState = false;
                    }
                    transactionObject.TransactionCode = endpointResult.list.First().transactionCode;
                    transactionObject.IsSuccess = message.RsCode == 1;
                    transactionObject.ErrorCode = endpointResult.list.First().rsCode;
                    transactionObject.Message = endpointResult.list.First().errorMessage;
                    transaction.RsCode = message.RsCode;
                }
                else
                {
                    var unsuccessResult = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", unsuccessResult.rsCode);
                    dispatcherMessage.EndPointResponse = FillFailedResponse(unsuccessResult.errorMessage);
                    dispatcherMessage.FlowState = false;
                    transactionObject.IsSuccess = false;
                    transactionObject.TransactionCode = unsuccessResult.transactionCode;
                    transactionObject.ErrorCode = unsuccessResult.rsCode;
                    transactionObject.Message = unsuccessResult.errorMessage;
                    transaction.RsCode = message.RsCode;
                }
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.EnMessage);
                dispatcherMessage.FlowState = false;
            }
        }
        private string GetIssueDocumentXmlMessage(IssueDocument document, ValueTuple<string, string> transferMoneyBillNumber, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var xmlToCore = $@"
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{document.TransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""{(string.IsNullOrWhiteSpace(document.TitleComment) ? "سند انتقال وجه " : document.TitleComment)}"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{document.BillSerialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{document.DebtorCommand}#{document.CreditorCommand}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{document.SourceComment}#{document.CreditorComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(document, dispatcherMessage, transferMoneyBillNumber.Item2)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            return xmlToCore;
        }

        private string FillFailedResponse(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                     <S:Header>
                                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                     </S:Header>
                                     <S:Body>
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                           <faultcode>ns0:Server</faultcode>
                                           <faultstring>com.sepah.entities.model.GateException</faultstring>
                                           <detail>
                                              <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                                 <description>{message}</description>
                                                 <errorCode>UNSUCCESSFUL</errorCode>
                                              </ns0:GateException>
                                           </detail>
                                        </ns0:Fault>
                                     </S:Body>";
        }

        private static int IsBadResquest(IssueDocument requestObject)
        {
            var res = 0;
            if (requestObject.Creditors.Sum(e => e.DestinationAmount) != requestObject.SourceAmount || requestObject.Creditors.Sum(e => e.DestinationAmount) == 0 || requestObject.SourceAmount == 0)
                res = 45;
            if (string.IsNullOrWhiteSpace(requestObject.SourceComment))
                res = 1183;
            if (requestObject.Creditors.Any(e => string.IsNullOrWhiteSpace(e.DestinationComment)))
                res = 1183;
            return res;
        }

        private IssueDocument GetIssueModelFromBodyByte(DispatcherMessage dispatcherMessage)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            TransactionAccToCardModel model;
            string billSerialNumber;
            string sourceComment;
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.CIF.TransferAccToCardWithDubbing"))
            {
                billSerialNumber = xmlElement.GetXmlPropValue("arg10");
                sourceComment = xmlElement.GetXmlPropValue("arg9");
                model = new TransactionAccToCardModel
                {
                    SourceAccount = xmlElement.GetXmlPropValue("arg4"),
                    DestinationCard = xmlElement.GetXmlPropValue("arg5"),
                    Amount = xmlElement.GetXmlPropValue("arg8")
                };
            }

            else
            {
                billSerialNumber = xmlElement.GetXmlPropValue("arg9");
                sourceComment = xmlElement.GetXmlPropValue("arg8");
                model = new TransactionAccToCardModel
                {
                    SourceAccount = xmlElement.GetXmlPropValue("arg3"),
                    DestinationCard = xmlElement.GetXmlPropValue("arg4"),
                    Amount = xmlElement.GetXmlPropValue("arg7"),
                };
            }

            var destinationAccountNumber = dispatcherMessage.GetExtraValue<string>("AccountNumber");
            return new IssueDocument
            {
                SourceComment = sourceComment,
                BillSerialNumber = billSerialNumber,
                SourceAccount = model.SourceAccount,
                SourceAmount = long.Parse(model.Amount),
                TransactionKind = TransactionKind.TransferAccountToCard,
                Creditors = new List<Creditor> {
                    new Creditor {
                        DestinationAccount = destinationAccountNumber,
                        DestinationAmount = long.Parse(model.Amount),
                        DestinationCardNumber=model.DestinationCard
                        } 
                    }
            };
        }

        private string DocumentItemExtraInfo(IssueDocument issueDocument, DispatcherMessage dispatcherMessage,string transferBillNumber)
        {
            //var type = dispatcherMessage.ApiOptions["Type_DocumentItemExtraInfo"];
            //var scope = dispatcherMessage.ApiOptions["Scope_DocumentItemExtraInfo"];

            if (issueDocument.Creditors == null || !issueDocument.Creditors.Any())
            {
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";
            }

            var documentItemExtraInfo = new StringBuilder();

            foreach (var item in issueDocument.Creditors)
            {
                var systemMetaData = new StringBuilder();

                    systemMetaData.Append($"'secondaryBillSerialNumber':'{transferBillNumber}',");

                systemMetaData.Append("'gateType':'Esb'");
 
                documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}#");
            }

            return documentItemExtraInfo.ToString().TrimEnd('#');
        }
    }
}
