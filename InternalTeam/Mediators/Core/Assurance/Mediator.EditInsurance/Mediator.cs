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

namespace Mediator.EditInsurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<EditInsuranceRequest>();
                ValidateModel(requestItem.InsuranceNumber);
                dispatcherMessage.SetExtraValue("SystemMetaData", requestItem.SystemMetaData);
                #region Cobol
                requestItem.CustomerAccount = requestItem.CustomerAccount.Trim();
                requestItem.InsurerAccount = requestItem.InsurerAccount.Trim();
                requestItem.BankAccount = requestItem.BankAccount.Trim();
                requestItem.Serial = requestItem.Serial.Trim();
                requestItem.InsuranceDate = requestItem.InsuranceDate.Trim();
                requestItem.InsuranceDeadLine = requestItem.InsuranceDeadLine.Trim();
                requestItem.InsuranceCompany = requestItem.InsuranceCompany.Trim();
                dispatcherMessage.BodyBytes = requestItem.ToJson().ConvertToBytes();
                #endregion

                if (requestItem.BankShare + requestItem.InsurerShare != requestItem.DifferenceInsuranceAmount)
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

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                     <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                     <usecase name=""edit-insurance"" transactionId=""{getTran.RequestTransactionId}"">
                                     <parameter key=""serial"" value=""{requestItem.Serial}""/>
                                     <parameter key=""insuranceDate"" value=""{requestItem.InsuranceDate}""/>
                                     <parameter key=""insuranceNumber"" value=""{requestItem.InsuranceNumber}""/>
                                     <parameter key=""insuranceCompany"" value=""{requestItem.InsuranceCompany}""/>
                                     <parameter key=""differenceInsuranceAmount"" value=""{requestItem.DifferenceInsuranceAmount}""/>
                                     <parameter key=""insuranceDeadlineDate"" value=""{requestItem.InsuranceDeadLine}""/>
                                     </usecase>
                                     </usecases>
                                    </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var transactionObject = new AssuranceEditTransaction
                {
                    TransactionId = getTran.TransactionId,
                    DifferenceInsuranceAmount = requestItem.DifferenceInsuranceAmount,
                    InsuranceDate = requestItem.InsuranceDate,
                    InsuranceDeadLine = requestItem.InsuranceDeadLine,
                    InsuranceNumber = requestItem.InsuranceNumber.ToSafeString(),
                    InsuranceCompany = requestItem.InsuranceCompany,
                    Serial = requestItem.Serial.ToSafeString(),
                    BankAccount = requestItem.BankAccount,
                    BankComment = requestItem.BankComment,
                    BankShare = requestItem.BankShare.ToSafeString(),
                    CustomerAccount = requestItem.CustomerAccount,
                    CustomerComment = requestItem.CustomerComment,
                    InsurerAccount = requestItem.InsurerAccount,
                    InsurerComment = requestItem.InsurerComment,
                    InsurerShare = requestItem.InsurerShare,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };

                dispatcherMessage.Transactions.Add(new Transaction<AssuranceEditTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.AssuranceEdit));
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
                var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                var transaction = dispatcherMessage.Transactions.Last();
                var tranObject = (AssuranceEditTransaction)transaction.TransactionObject;

                string resultMessage;
                if (message.RsCode == 1)
                {
                    resultMessage = new
                    {
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        IsSuccess = true,
                        TransactionCode = result.transactionCode
                    }.ToJson();

                    if (tranObject.DifferenceInsuranceAmount > 0)
                    {
                        var systemMetaData = dispatcherMessage.GetExtraValue<List<Detail>>("SystemMetaData");
                        var issueModel = GetIssueModel(tranObject, systemMetaData);
                        dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());
                    }
                    else
                        dispatcherMessage.MediatorIndex += 2;
                    // for TempIndex in Dispatcher +2

                }
                else
                {
                    resultMessage = new
                    {
                        RsCode = message.RsCode,
                        Message = result.errorMessage,
                        IsSuccess = false
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }

                transaction.RsCode = message.RsCode;
                tranObject.IsSuccess = message.RsCode == 1;
                tranObject.TransactionCode = result.transactionCode;
                tranObject.ErrorCode = result.rsCode;
                tranObject.Message = message.RsCode == 1 ? message.FaMessage : result.errorMessage;
                dispatcherMessage.SetExtraValue("EndpointResponse", resultMessage);
                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                dispatcherMessage.FlowState = false;
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }
        }

        private IssueDocument GetIssueModel(AssuranceEditTransaction model, List<Detail> systemMetaData)
        {
            var documentTitle = "سند بیمه وثیقه";
            return new IssueDocument
            {
                TransactionId = model.TransactionId,
                SourceAccount = model.CustomerAccount,
                SourceAmount = model.DifferenceInsuranceAmount,
                TransactionKind = TransactionKind.Assurance,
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
                        Amount = model.InsurerShare,
                        Comment = string.IsNullOrWhiteSpace(model.InsurerComment) ? documentTitle : model.InsurerComment,
                        DocumentItemType = "DEPOSIT"
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = model.CustomerAccount,
                        Amount = model.DifferenceInsuranceAmount,
                        Comment = string.IsNullOrWhiteSpace(model.CustomerComment) ? documentTitle : model.CustomerComment,
                        DocumentItemType = "DEPOSIT",
                        SystemMetaData = systemMetaData
                    }
                },
                DocumentTitle = documentTitle
            };
        }

        private void ValidateModel(string insuranceNumber)
        {
            if (string.IsNullOrEmpty(insuranceNumber) || insuranceNumber.ToSafeString().Length > 18)
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "InsuranceNumber" } });
        }
    }
}
