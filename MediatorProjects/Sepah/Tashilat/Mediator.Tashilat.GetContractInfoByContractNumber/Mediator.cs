using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;
using System.Xml.Linq;

namespace Mediator.Tashilat.GetContractInfoByContractNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestObject = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InstallmentPaymentRequestObject>();

                if (IsBadRequest(requestObject))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    var result = new
                    {
                        Issuccess = false,
                        Rscode = message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    dispatcherMessage.EndPointResponse = result;
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var getTran = await dispatcherMessage.GetTransactionId();
                    if (!getTran.IsSuccess)
                        throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                    var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                    var sepahUsername = mediatorOptions["SepahUsername"];
                    var sepahPassword = mediatorOptions["SepahPassword"];
                    var gateIndex = mediatorOptions["SepahGateIndex"];
                    var gateType = mediatorOptions["SepahGateType"];
                    var sendingXml =
                    $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <ws:getInfoContractByContractNo>
                         <!--Optional:-->
                         <clientInfo>
                            <gateIndex>{gateIndex}</gateIndex>
                            <!--Optional:-->
                            <gateType>{gateType}</gateType>
                            <sequence>{(await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0')}</sequence>
                            <!--Optional:-->
                            <userCredentials>
                               <!--Optional:-->
                               <userName>{sepahUsername}</userName>
                               <!--Optional:-->
                               <userPassword>{sepahPassword}</userPassword>
                            </userCredentials>
                         </clientInfo>
                         <branchCode>{requestObject.BranchCode}</branchCode>
                         <contractNum>{requestObject.ContractNumber}</contractNum>
                         <numberOfInstallmentPaid>0</numberOfInstallmentPaid>
                         <totalAmountPaid>0</totalAmountPaid>
                      </ws:getInfoContractByContractNo>
                   </soapenv:Body>
                </soapenv:Envelope>";

                    var installmentPaymentTransaction = new InstallmentPaymentTransaction
                    {
                        SourceAccount = requestObject.SourceDepositNumber,
                        Amount = long.Parse(requestObject.Amount),
                        TransactionId = getTran.TransactionId
                    };
                    dispatcherMessage.SetExtraValue("InstallmentPaymentTransaction", installmentPaymentTransaction);

                    //Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard's input
                    dispatcherMessage.SetExtraValue("MEDIATOR.TASHILAT.WITHDRAWMONEYINSTALLMENTPAYMENTCARD", requestObject.ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                    dispatcherMessage.EndPointModel.MethodName = "";
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestObject = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InstallmentPaymentRequestObject>();

                var endPointResponse = dispatcherMessage.EndPointResponse;
                string result;
                if (string.IsNullOrWhiteSpace(endPointResponse))
                {
                    result = ReturnUnsuccessfulMessage(dispatcherMessage);
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var doc = XDocument.Parse(endPointResponse);
                    XNamespace ns = "http://ws/";
                    try
                    {
                        var response = doc.Descendants(ns + "getInfoContractByContractNoResponse").FirstOrDefault();
                        if (response != null)
                        {
                            var returnNode = response.FirstNode;
                            var xElement = XElement.Parse(returnNode.ToString());
                            var contractAccountNumber = xElement.Element("contractAccountNumber").Value;
                            var contractNumber = xElement.Element("contractNumber").Value;
                            result = new
                            {
                                Issuccess = "True",
                                Rscode = "1",
                                Message = "عملیات با موفقیت انجام شد",
                                contractAccountNumber
                            }.ToJson();

                            var installmentPaymentTransaction = dispatcherMessage.GetExtraValue<InstallmentPaymentTransaction>("InstallmentPaymentTransaction");

                            installmentPaymentTransaction.ContractAccountNumber = contractAccountNumber;
                            installmentPaymentTransaction.ContractNumber = contractNumber;
                            installmentPaymentTransaction.Type = "DEPOSIT";
                            var issueModel = GetIssueModel(installmentPaymentTransaction, requestObject);
                            dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());

                        }
                        else
                            result = ReturnUnsuccessfulMessage(dispatcherMessage);
                    }
                    catch (Exception)
                    {
                        result = ReturnUnsuccessfulMessage(dispatcherMessage);
                    }
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private string ReturnUnsuccessfulMessage(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.FlowState = false;
            return new
            {
                Issuccess = "False",
                Rscode = "0",
                Message = "خطا در پردازش تراکنش در سيستم بانکي!",
                Transactiondate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
            }.ToJson();
        }

        private IssueDocument GetIssueModel(InstallmentPaymentTransaction model, InstallmentPaymentRequestObject request)
        {
            return new IssueDocument
            {
                TransactionId = model.TransactionId,
                SourceAccount = model.SourceAccount,
                SourceAmount = model.Amount,
                MoreDetail = new InstallmentPaymentDetail { ContractNumber = model.ContractNumber },
                TransactionKind = TransactionKind.InstallmentPaymentByContractNumber,
                DocumentTitle = "پرداخت تسهیلات",
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = model.ContractAccountNumber,
                        Amount = model.Amount,
                        Comment = "پرداخت تسهیلات",
                        DocumentItemType =  "DEPOSIT",
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = model.SourceAccount,
                        Amount = model.Amount,
                        Comment = "پرداخت تسهیلات",
                        DocumentItemType = model.Type,
                        SystemMetaData = request.SystemMetaData
                    }
                }
            };
        }

        private bool IsBadRequest(InstallmentPaymentRequestObject model)
        {
            return string.IsNullOrWhiteSpace(model.Amount) ||
                   string.IsNullOrWhiteSpace(model.BranchCode) ||
                   string.IsNullOrWhiteSpace(model.ContractNumber) ||
                    string.IsNullOrWhiteSpace(model.InstallmentCount) ||
                     string.IsNullOrWhiteSpace(model.SourceDepositNumber) ||
                      string.IsNullOrWhiteSpace(model.InstallmentNumber);
        }
    }
}
