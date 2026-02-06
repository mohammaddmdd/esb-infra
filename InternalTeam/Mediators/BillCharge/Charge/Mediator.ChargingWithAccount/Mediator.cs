using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Mediator.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.ChargingWithAccount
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

                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var request = requestContent.JsonDeserialize<RequestModel>();
                request.PAN = request.DepositNumber;
                request.BranchIndex = mediatorOptions["BillChargeBranchIndex"];
                request.RegionIndex = mediatorOptions["BillChargeRegionIndex"];

                if (request.ChargeAmt == 0)
                {
                    throw new MediatorException("Invalid ChargeAmt", 1038);
                }

                //request.ChargeCount = request.ChargeCount == 0 ? 1 : request.ChargeCount;
                request.ChargeCount = 1;

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);
                }

                request.TransactionId = getTran.RequestTransactionId;

                var issueModel = await GetIssueModel(request, mediatorOptions, requestManager, dispatcherMessage);

                dispatcherMessage.SetExtraValue("IssueModel", issueModel);
                dispatcherMessage.SetExtraValue("DocumentItemType", DocumentType.Deposit.ToString());
                dispatcherMessage.SetExtraValue("CreditorsDocumentItemType", DocumentType.Topic.ToString());

                dispatcherMessage.SetExtraValue("MEDIATOR.CHARGING.INQUIRYTRANSACTION", request.ToJson());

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
            switch (serializedResult)
            {
                case ResponseModel model:
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", model.RsCode);
                        if (message.RsCode == 1)
                        {
                            var issueModel = dispatcherMessage.GetExtraValue<IssueDocument>("IssueModel");
                            var accountInfo = model.DepositInfoVOs.DepositInfoLightVO.FirstOrDefault(a => a.DepositNumber == issueModel.SourceAccount);
                            if (accountInfo != null)
                            {
                                if (dispatcherMessage.ApiOptions.ContainsKey("In-BillCharge-BranchCode"))
                                {
                                    var BillChargeBranchCode = dispatcherMessage.ApiOptions["In-BillCharge-BranchCode"];
                                    issueModel.CurrentBranch = BillChargeBranchCode;
                                    issueModel.BranchCode = BillChargeBranchCode;
                                    issueModel.DocumentItem.Where(x => x.IsDebtor == false).First().BranchCode = BillChargeBranchCode;
                                }
                                else
                                {
                                    logger.LogWarning("BranchCodeNotSetForApi.UseUserBranchCode!");
                                    issueModel.CurrentBranch = accountInfo.BranchCode;
                                    issueModel.BranchCode = accountInfo.BranchCode;
                                    issueModel.DocumentItem.Where(x => x.IsDebtor == false).First().BranchCode = accountInfo.BranchCode;
                                }

                                issueModel.DocumentItemType = dispatcherMessage.GetExtraValue<string>("DocumentItemType");
                                issueModel.DocumentItem.Where(x => x.IsDebtor == false).First().DocumentItemType = dispatcherMessage.GetExtraValue<string>("CreditorsDocumentItemType").ToUpper();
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
                        var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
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
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }

        private async Task<IssueDocument> GetIssueModel(RequestModel model, IDictionary<string, string> options, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var billpaymentAccount = options["BillPaymentAccount"];//209343


            if (!billpaymentAccount.Contains(',') || !billpaymentAccount.Contains(':'))
            {
                // check is single account or mapping 

                return new IssueDocument
                {
                    TransactionId = model.TransactionId,
                    SourceAccount = model.PAN,
                    SourceAmount = model.ChargeAmt * model.ChargeCount,
                    TransactionKind = ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.ComprehensiveChargePayment,
                    DocumentTitle = "خرید شارژ از حساب ",
                    DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = billpaymentAccount,
                        Amount = model.ChargeAmt * model.ChargeCount,
                        Comment = "خرید شارژ از حساب ",
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = model.PAN,
                        Amount = model.ChargeAmt * model.ChargeCount,
                        Comment = "خرید شارژ از حساب ",
                        DocumentItemType = "DEPOSIT",
                        SystemMetaData = model.SystemMetaData
                    }
                }
                };
            }

            var accountMapping = billpaymentAccount.SplitString(",")
                    .Select(map => map.SplitString(":"))
                    .ToDictionary(d => d[0].ToLower(), d => d[1] + ":" + d[2]);

            string sender = await requestManager.GetMediatorServiceOption("CifSender");

            if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
            {
                sender = dispatcherMessage.Client.CIFNickname;
            }
            else
            {
                sender = dispatcherMessage.StaticValues["BillChargeSender"];
            }

            if (!accountMapping.TryGetValue(sender.ToLower(), out var desAccountDetail))
            {
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.FlowState = false;
                    return null;
                }
                else
                {
                    throw new MediatorException($"BillPaymentAccountConfig:{sender}", 0);
                }
            }
            var destinationAccount = desAccountDetail.SplitString(":").FirstOrDefault();
            var itemType = desAccountDetail.SplitString(":").LastOrDefault();

            return new IssueDocument
            {
                TransactionId = model.TransactionId,
                SourceAccount = model.PAN,
                SourceAmount = model.ChargeAmt * model.ChargeCount,
                TransactionKind = ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.ComprehensiveChargePayment,
                DocumentTitle = "خرید شارژ از حساب ",
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = billpaymentAccount,
                        Amount = model.ChargeAmt * model.ChargeCount,
                        Comment = "خرید شارژ از حساب ",
                        SystemMetaData = model.SystemMetaData
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = model.PAN,
                        Amount = model.ChargeAmt * model.ChargeCount,
                        Comment = "خرید شارژ از حساب ",
                        DocumentItemType = "DEPOSIT",
                        SystemMetaData = model.SystemMetaData
                    }
                }
            };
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