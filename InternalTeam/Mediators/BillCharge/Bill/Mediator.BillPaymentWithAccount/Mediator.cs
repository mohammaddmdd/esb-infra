using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.BillPaymentWithAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                var requestContent = dispatcherMessage.GetExtraValue<string>("BillPaymentModel");
                requestContent = string.IsNullOrEmpty(requestContent) ? dispatcherMessage.BodyBytes.ConvertToString() : requestContent;

                var request = requestContent.JsonDeserialize<RequestModel>();

                var enteredAmount = dispatcherMessage.GetExtraValue<string>("EnteredAmount");
                var actualAmount = dispatcherMessage.GetExtraValue<string>("ActualAmount");

                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() && enteredAmount != null)
                {
                    if (enteredAmount != actualAmount)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1685);
                        dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                }
                else
                {
                    if (long.Parse(actualAmount) != request.Amount)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1685);
                        dispatcherMessage.EndPointResponse = new
                        {
                            Message = message.FaMessage,
                            message.RsCode,
                            IsSuccess = false
                        }.ToJson();
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.ContentType = "application/json";
                        return;
                    }
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                        dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);
                }
                if (string.IsNullOrEmpty(request.DepositNumber))
                    request.DepositNumber = dispatcherMessage.GetExtraValue<string>("AccountNumber");

                request.PAN = request.DepositNumber;
                request.BranchIndex = mediatorOptions["BillChargeBranchIndex"];
                request.RegionIndex = mediatorOptions["BillChargeRegionIndex"];


                request.TransactionId = getTran.RequestTransactionId;

                string sender;
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    sender = await requestManager.GetMediatorServiceOption("CifSender");
                else
                {
                    if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
                    {
                        logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                        sender = dispatcherMessage.Client.CIFNickname;
                    }
                    else
                        sender = dispatcherMessage.StaticValues["BillChargeSender"];
                }

                //var sender = dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() ?
                //             await requestManager.GetMediatorServiceOption("CifSender") :
                //             dispatcherMessage.StaticValues["BillChargeSender"];
                //dispatcherMessage.Client.CIFNickname;

                var mappings = dispatcherMessage.ApiOptions["Sender-BillPaymentAccountMapping"]
                    .SplitString(",")
                    .Select(map => map.SplitString(":"))
                    .ToDictionary(d => d[0].ToLower(), d => d[1] + ":" + d[2]);

                if (!mappings.TryGetValue(sender.ToLower(), out var desAccountDetail))
                {
                    if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                    else
                        throw new MediatorException($"BillPaymentAccountConfig:{sender}", 0);
                }

                var refNumber = (await requestManager.GetRefNumber()).ToString();
                var refNumber6Digit = refNumber.Substring(refNumber.Length - 6, 6);

                request.TraceNo = string.IsNullOrWhiteSpace(request.TraceNo) ? refNumber6Digit : request.TraceNo;
                dispatcherMessage.SetExtraValue("TraceNo", request.TraceNo);

                var issueModel = GetIssueModel(request, desAccountDetail, request.TraceNo, dispatcherMessage);
                dispatcherMessage.SetExtraValue("IssueModel", issueModel);
                dispatcherMessage.SetExtraValue("MEDIATOR.BILLCHARGE.PURCHASE", request.ToJson());

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase usePattern=""true"" pattern=""get-customer-deposits-info-by-deposit-number.txt"" subsystem=""deposit"" name=""get-customer-deposits-info-by-deposit-number"">
                                <request no=""1"">
                                    <parameter key=""depositNumber"" value=""{issueModel.SourceAccount}"" type=""constant""/>
                                </request>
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
              .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

            var result = string.Empty;
            var message = new Message();
            switch (serializedResult)
            {
                case ResponseModel model:
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", model.RsCode);
                        if (message.RsCode == 1)
                        {
                            var issueModel = dispatcherMessage.GetExtraValue<IssueDocument>("IssueModel");
                            var accountInfo = model.DepositInfoVOs.DepositInfoLightVO.FirstOrDefault(a => a.DepositNumber == issueModel.SourceAccount);
                            if (accountInfo != null)
                            {
                                if (dispatcherMessage.ApiOptions.ContainsKey("In-BillCharge-CardBranchCode"))
                                {
                                    var BillChargeBranchCode = dispatcherMessage.ApiOptions["In-BillCharge-CardBranchCode"];
                                    issueModel.DocumentItem.Where(x => x.IsDebtor == false).First().BranchCode = BillChargeBranchCode;
                                    issueModel.CurrentBranch = BillChargeBranchCode;
                                }
                                else
                                {
                                    logger.LogWarning("CardBranchCodeNotSetForApi.UseUserBranchCode!");
                                    issueModel.CurrentBranch = accountInfo.BranchCode;
                                    issueModel.DocumentItem.Where(x => x.IsDebtor == false).First().BranchCode = accountInfo.BranchCode;
                                }

                                issueModel.DocumentItemType = DocumentType.Deposit.ToString();
                                //issueModel.Creditors.First().DocumentItemType = DocumentType.Topic.ToString();
                                dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());
                            }
                            else
                            {
                                logger.LogWarning($"Cannot find branchCode for account number. AccountNumber: {issueModel}");
                                var msg = await requestManager.GetResultMessageByRsCode(1187);
                                result = new
                                {
                                    Message = msg.FaMessage,
                                    msg.RsCode,
                                    IsSuccess = false,
                                }.ToJson();
                                dispatcherMessage.FlowState = false;
                            }
                        }
                        else
                        {
                            message.FaMessage = model.ErrorMessage;
                            result = new
                            {
                                Message = string.IsNullOrEmpty(model.ErrorMessage) ? message.FaMessage : model.ErrorMessage,
                                message.RsCode,
                                IsSuccess = false
                            }.ToJson();
                            dispatcherMessage.FlowState = false;
                        }
                        break;
                    }
                case GeneralVO model:
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                        message.FaMessage = model.errorMessage;
                        result = new
                        {
                            Message = model.errorMessage,
                            message.RsCode,
                            IsSuccess = message.RsCode == 1,
                            ResultData = model
                        }.ToJson();
                        dispatcherMessage.FlowState = false;
                        break;
                    }
            }

            if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() && !dispatcherMessage.FlowState)
            {
                result = GetCIFBadResponse(message.FaMessage);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            else
                dispatcherMessage.ContentType = "application/json";

            dispatcherMessage.EndPointResponse = result;
        }

        private IssueDocument GetIssueModel(RequestModel model, string desAccountDetail, string traceNo, DispatcherMessage dispatcherMessage)
        {
            if (!string.IsNullOrEmpty(desAccountDetail))
            {
                var desAccountDetailList = desAccountDetail.Split(':');
                var desAccountNumber = desAccountDetailList[0];
                var desAccountType = desAccountDetailList[1];

                var clientIp = new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp };

                var issueDocument = new IssueDocument
                {
                    BillId = model.BillId,
                    PayId = model.PaymentId,
                    TransactionId = model.TransactionId,
                    SourceAccount = model.PAN,
                    SourceAmount = model.Amount,
                    TransactionKind = TransactionKind.ComprehensiveBillPayment,
                    DocumentTitle = "پرداخت قبض",
                    DocumentItem = new List<DocumentItem>
                    {
                        new DocumentItem
                        {
                            IsDebtor = false,
                            AccountNumber = desAccountNumber,
                            Amount = model.Amount,
                            DocumentItemType = desAccountType?.ToUpper(),
                            Comment = $@"برداشت وجه از {desAccountType.ToUpper().GetDocumentName()} {model.PAN} و واریز وجه به {desAccountType.ToUpper().GetDocumentName()} {desAccountNumber} به مبلغ {model.Amount} ريال جهت پرداخت قبض." + $" شناسه قبض: {model.BillId}, شناسه پرداخت: {model.PaymentId}, شماره پیگیری: {model.TraceNo}.",
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxDestToolId", Value = desAccountNumber } },
                            SequenceCounter = traceNo
                        },
                        new DocumentItem
                        {
                            IsDebtor = true,
                            AccountNumber = model.PAN,
                            Amount = model.Amount,
                            DocumentItemType = "DEPOSIT",
                            Comment = $@"برداشت وجه از {desAccountType.ToUpper().GetDocumentName()} {model.PAN} و واریز وجه به {desAccountType.ToUpper().GetDocumentName()} {desAccountNumber} به مبلغ {model.Amount} ريال جهت پرداخت قبض." + $" شناسه قبض: {model.BillId}, شناسه پرداخت: {model.PaymentId}, شماره پیگیری: {model.TraceNo}.",
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxSrcToolId", Value = model.PAN } },
                            SequenceCounter = traceNo,
                        }
                    }
                };

                if (model.SystemMetaData.AnyNotNull())
                {
                    issueDocument.DocumentItem.Where(item => item.IsDebtor == true).First().SystemMetaData.AddRange(model.SystemMetaData);
                }
                return issueDocument;
            }

            return null;
        }

        private string GetCIFBadResponse(string message)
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
                           </S:Body>
                        </S:Envelope>";
        }
    }
}
