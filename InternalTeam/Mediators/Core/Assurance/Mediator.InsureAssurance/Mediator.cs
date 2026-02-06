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

namespace Mediator.InsureAssurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InsureAssuranceRequest>();
                ValidateModel(requestItem.InsuranceNumber);
                var needPayment = !string.IsNullOrWhiteSpace(requestItem.CustomerAccount) && requestItem.CustomerAccount.ToSafeLong() != 0;
                dispatcherMessage.SetExtraValue("NeedPayment", needPayment);
                logger.MediatorInFlowData($"needPayment:{needPayment}");

                dispatcherMessage.SetExtraValue("SystemMetaData", requestItem.SystemMetaData);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                #region Cobol
                requestItem.InsuranceDate = requestItem.InsuranceDate.Trim();
                requestItem.InsuranceDeadLine = requestItem.InsuranceDeadLine.Trim();
                requestItem.Serial = requestItem.Serial.Trim();
                requestItem.CustomerAccount = requestItem.CustomerAccount?.Trim()?.TrimStart('0');
                requestItem.InsurerAccount = requestItem.InsurerAccount?.Trim()?.TrimStart('0');
                requestItem.BankAccount = requestItem.BankAccount?.Trim()?.TrimStart('0');
                requestItem.TransactionId = requestItem.TransactionId?.Trim();
                dispatcherMessage.BodyBytes = requestItem.ToJson().ConvertToBytes();
                #endregion

                if (needPayment && (requestItem.BankShare + requestItem.InsurerShare) != requestItem.InsuranceAmount)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1684);
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        Message = message.FaMessage,
                        IsSuccess = false
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                string accessToken = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                 <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""insure-assurance"" transactionId=""{getTran.RequestTransactionId}"">
                                    <parameter key=""insuranceAmount"" value=""{requestItem.InsuranceAmount}""/>
                                    <parameter key=""insuranceDate"" value=""{requestItem.InsuranceDate}""/>
                                    <parameter key=""insuranceDeadlineDate"" value=""{requestItem.InsuranceDeadLine}""/>
                                    <parameter key=""insuranceNumber"" value=""{requestItem.InsuranceNumber}""/>
                                    <parameter key=""requestedInsurance"" value=""{requestItem.RequestedInsurance}""/>
                                    <parameter key=""insuranceCompany"" value=""{requestItem.InsuranceCompany}""/>
                                    <parameter key=""serial"" value=""{requestItem.Serial}""/>
                                    </usecase>
                                 </usecases>
                                </list>";



                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var transactionObject = new AssuranceTransaction
                {
                    TransactionId = getTran.TransactionId,
                    InsuranceAmount = requestItem.InsuranceAmount,
                    InsuranceDate = requestItem.InsuranceDate,
                    InsuranceDeadLine = requestItem.InsuranceDeadLine,
                    InsuranceNumber = requestItem.InsuranceNumber.ToString(),
                    RequestedInsurance = requestItem.RequestedInsurance,
                    InsuranceCompany = requestItem.InsuranceCompany,
                    Serial = requestItem.Serial,
                    CustomerAccount = requestItem.CustomerAccount,
                    CustomerComment = requestItem.CustomerComment,
                    InsurerShare = requestItem.InsurerShare.HasValue ? requestItem.InsurerShare.ToString() : "0",
                    InsurerComment = requestItem.InsurerComment,
                    BankShare = requestItem.BankShare.HasValue ? requestItem.BankShare.Value.ToSafeString() : "0",
                    BankComment = requestItem.BankComment,
                    InsurerAccount = requestItem.InsurerAccount,
                    BankAccount = requestItem.BankAccount,
                    TransferBillNumber = requestItem.TransferBillNumber,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };

                dispatcherMessage.Transactions.Add(new Transaction<AssuranceTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.Assurance));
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

        private void ValidateModel(string insuranceNumber)
        {
            if (string.IsNullOrEmpty(insuranceNumber))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "InsuranceNumber" } });

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var needPayment = dispatcherMessage.GetExtraValue<bool>("NeedPayment");

            try
            {
                var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                var transaction = dispatcherMessage.Transactions.Last();
                var tranObject = (AssuranceTransaction)transaction.TransactionObject;

                string resultMessage;
                if (message.RsCode == 1)
                {
                    resultMessage = new
                    {
                        message.RsCode,
                        Message = message.FaMessage,
                        IsSuccess = true,
                        ResultData = new
                        {
                            TransactionCode = result.transactionCode
                        }
                    }.ToJson();

                    if (needPayment)
                    {
                        var systemMetaData = dispatcherMessage.GetExtraValue<List<Detail>>("SystemMetaData");
                        var issueModel = GetIssueModel(tranObject, systemMetaData);
                        dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());
                    }
                    else
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count;
                }
                else
                {
                    resultMessage = new
                    {
                        message.RsCode,
                        Message = result.errorMessage,
                        IsSuccess = false
                    }.ToJson();
                }
                dispatcherMessage.FlowState = message.RsCode == 1;
                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("EndpointResponse", resultMessage);

                transaction.RsCode = message.RsCode;
                tranObject.IsSuccess = message.RsCode == 1;
                tranObject.ErrorCode = result.rsCode;
                tranObject.Message = result.errorMessage;
                tranObject.TransactionCode = result.transactionCode;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private IssueDocument GetIssueModel(AssuranceTransaction model, List<Detail> systemMetaData)
        {
            var documentTitle = "سند بیمه وثیقه";
            return new IssueDocument
            {
                TransactionId = model.TransactionId,
                SourceAccount = model.CustomerAccount,
                SourceAmount = model.InsuranceAmount,
                TransactionKind = TransactionKind.Assurance,
                SourceComment = model.CustomerComment,
                TransferBillNumber = model.TransferBillNumber,
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = model.BankAccount,
                        Amount = model.BankShare.ToSafeLong(),
                        Comment = string.IsNullOrWhiteSpace(model.BankComment) ? documentTitle : model.BankComment,
                        DocumentItemType = "DEPOSIT"
                    },
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = model.InsurerAccount,
                        Amount = model.InsurerShare.ToSafeLong(),
                        Comment = string.IsNullOrWhiteSpace(model.InsurerComment) ? documentTitle : model.InsurerComment,
                        DocumentItemType = "DEPOSIT"
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = model.CustomerAccount,
                        Amount = model.InsuranceAmount,
                        Comment = string.IsNullOrWhiteSpace(model.CustomerComment) ? documentTitle : model.CustomerComment,
                        DocumentItemType = "DEPOSIT",
                        SystemMetaData = systemMetaData
                    }
                },
                DocumentTitle = documentTitle
            };
        }
    }
}
