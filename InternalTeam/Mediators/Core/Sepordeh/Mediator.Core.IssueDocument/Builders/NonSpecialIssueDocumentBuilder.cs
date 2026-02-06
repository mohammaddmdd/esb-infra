using Mediator.Core.IssueDocument.Helpers;
using Mediator.Core.IssueDocument.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.IssueDocument.Builders
{
    public class NonSpecialIssueDocumentBuilder : IBuilder
    {
        public NonSpecialIssueDocumentBuilder(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            InputRequestModel = inputRequestModel;
            DispatcherMessage = dispatcherMessage;
        }

        public InputRequestModel InputRequestModel { get; set; }
        public DispatcherMessage DispatcherMessage { get; set; }
        private string SecondaryBillSerialNumber { get; set; }

        public void ValidateRequest()
        {
            CommonHelper.ValidateSourceAccount(InputRequestModel, DispatcherMessage);
            CommonHelper.ValidateIsDebtor(InputRequestModel, DispatcherMessage);

            var isDocumentItemTypeEmpty = string.IsNullOrEmpty(InputRequestModel.DocumentItemType);

            if (!string.IsNullOrEmpty(InputRequestModel.PersonnelCode) && isDocumentItemTypeEmpty)
                throw new MediatorException("InvalidDocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentItemType" } });

            if (!isDocumentItemTypeEmpty && InputRequestModel.DocumentItemType.ToUpper() == ItemTypes.VIRTUALBOX.ToString())
            {
                if (string.IsNullOrEmpty(InputRequestModel.PersonnelCode))
                    throw new MediatorException("InvalidPersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "PersonnelCode" } });

                if (string.IsNullOrEmpty(InputRequestModel.BranchCode))
                    throw new MediatorException("InvalidBranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "BranchCode" } });

            }
            else
                if (InputRequestModel.DocumentItemType.ToUpper() != ItemTypes.BOX.ToString() && string.IsNullOrEmpty(InputRequestModel.SourceAccount))
                throw new MediatorException("InvalidSourceAccount", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "SourceAccount" } });

            if (InputRequestModel.Creditors.Any(x => string.IsNullOrEmpty(x.DocumentItemType) && !string.IsNullOrEmpty(x.PersonnelCode)))
                throw new MediatorException("InvalidDocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentItemType" } });

            for (int i = 0; i < InputRequestModel.Creditors.Count; i++)
            {
                // if (InputRequestModel.Creditors.Any(x => string.IsNullOrEmpty(x.DocumentItemType) && !string.IsNullOrEmpty(x.PersonnelCode)))
                if (string.IsNullOrEmpty(InputRequestModel.Creditors[i].DocumentItemType) && !string.IsNullOrEmpty(InputRequestModel.Creditors[i].PersonnelCode))
                    throw new MediatorException("InvalidDocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"Creditors[{i}].DocumentItemType" } });

                //if (InputRequestModel.Creditors.Any(x => !string.IsNullOrEmpty(x.DocumentItemType) && x.DocumentItemType.ToUpper() == "VIRTUALBOX"))
                //if (InputRequestModel.Creditors.Where(x => x.DocumentItemType.ToUpper() == "VIRTUALBOX").Any(x => string.IsNullOrEmpty(x.PersonnelCode)))
                if (!string.IsNullOrEmpty(InputRequestModel.Creditors[i].DocumentItemType)
                && InputRequestModel.Creditors[i].DocumentItemType.ToUpper() == ItemTypes.VIRTUALBOX.ToString() && string.IsNullOrEmpty(InputRequestModel.Creditors[i].PersonnelCode))
                    throw new MediatorException("InvalidPersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"Creditors[{i}].PersonnelCode" } });

                //if (InputRequestModel.Creditors.Any(x => !string.IsNullOrEmpty(x.DocumentItemType) && x.DocumentItemType.ToUpper() == "VIRTUALBOX"))
                //    if (InputRequestModel.Creditors.Where(x => x.DocumentItemType.ToUpper() == "VIRTUALBOX").Any(x => string.IsNullOrEmpty(x.BranchCode)))
                if (!string.IsNullOrEmpty(InputRequestModel.Creditors[i].DocumentItemType)
                && InputRequestModel.Creditors[i].DocumentItemType.ToUpper() == ItemTypes.VIRTUALBOX.ToString() && string.IsNullOrEmpty(InputRequestModel.Creditors[i].BranchCode))
                    throw new MediatorException("InvalidBranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"Creditors[{i}].BranchCode" } });

                if (!string.IsNullOrEmpty(InputRequestModel.Creditors[i].DocumentItemType) && InputRequestModel.Creditors[i].DocumentItemType.ToUpper() != ItemTypes.VIRTUALBOX.ToString())
                {
                    // if (InputRequestModel.Creditors.Where(x => x.DocumentItemType.ToUpper() != "VIRTUALBOX").Any(x => x.DocumentItemType.ToUpper() != "BOX" && string.IsNullOrEmpty(x.DestinationAccount)))
                    if (InputRequestModel.Creditors[i].DocumentItemType.ToUpper() != ItemTypes.BOX.ToString() && string.IsNullOrEmpty(InputRequestModel.Creditors[i].DestinationAccount))
                        throw new MediatorException("InvalidDestinationAccount", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"Creditors[{i}].DestinationAccount" } });

                    // if (InputRequestModel.Creditors.Where(x => x.DocumentItemType.ToUpper() != "VIRTUALBOX").Any(x => !string.IsNullOrEmpty(x.PersonnelCode)))
                    if (!string.IsNullOrEmpty(InputRequestModel.Creditors[i].PersonnelCode))
                        throw new MediatorException("The PersonnelCode field should not have a value", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"Creditors[{i}].PersonnelCode" } });

                    //if (InputRequestModel.Creditors.Where(x => x.DocumentItemType.ToUpper() != "VIRTUALBOX").Any(x => x.DocumentItemType.ToUpper() == "TOPIC" && string.IsNullOrEmpty(x.BranchCode) && !x.DestinationAccount.Contains("@")))
                    //    throw new MediatorException("Invalid input", 1038);
                    if (InputRequestModel.Creditors[i].DocumentItemType.ToUpper() == ItemTypes.TOPIC.ToString() && string.IsNullOrEmpty(InputRequestModel.Creditors[i].BranchCode) && !InputRequestModel.Creditors[i].DestinationAccount.Contains("@"))
                        throw new MediatorException("InvalidBranchCode", 1038);
                }

                //if (InputRequestModel.Creditors.Any(e => string.IsNullOrWhiteSpace(e.DestinationComment)))
                //    throw new MediatorException("Invalid input", 1183, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DestinationComment" } });
                if (string.IsNullOrWhiteSpace(InputRequestModel.Creditors[i].DestinationComment))
                    throw new MediatorException("InvalidDestinationComment", 1183, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"Creditors[{i}].DestinationComment" } });
                if (InputRequestModel.Creditors[i].DestinationAmount == 0)
                    throw new MediatorException("InvalidDestinationAmount", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"Creditors[{i}].DestinationAmount" } });

            }

            if (!isDocumentItemTypeEmpty && InputRequestModel.DocumentItemType.ToUpper() == ItemTypes.TOPIC.ToString()
                && string.IsNullOrEmpty(InputRequestModel.BranchCode))
                throw new MediatorException("InvalidBranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "BranchCode" } });

            if (InputRequestModel.SourceAmount == null)
                throw new MediatorException("InvalidSourceAmount", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "SourceAmount" } });

            if (InputRequestModel.Creditors.Sum(e => e.DestinationAmount) != InputRequestModel.SourceAmount || InputRequestModel.Creditors.Sum(e => e.DestinationAmount) == 0 || InputRequestModel.SourceAmount == 0)
                throw new MediatorException("DestinationAmounts sum not equal to SourceAmounts sum in Creditors", 45);

            if (string.IsNullOrWhiteSpace(InputRequestModel.SourceComment))
                throw new MediatorException("InvalidSourceComment", 1183, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "SourceComment" } });

            if (InputRequestModel.Creditors.Any(e => string.IsNullOrWhiteSpace(e.DestinationComment)))
                throw new MediatorException("InvalidDestinationComment", 1183, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DestinationComment" } });

            if (string.IsNullOrWhiteSpace(SecondaryBillSerialNumber))
                throw new MediatorException("InvalidTransferMoneyBillNumber", 33);
        }

        public async Task AddTransaction(ILogger logger)
        {
            var getTran = await DispatcherMessage.GetTransactionIdVer02();
            if (!getTran.IsSuccess)
                throw new MediatorException("ChecktrxIdOrBts", getTran.RsCode);

            InputRequestModel.TransactionId = getTran.RequestTransactionId;

            string accessToken = CommonHelper.CheckAndGetAccessToken(logger, DispatcherMessage);

            var hasStaticValue = DispatcherMessage.StaticValues.TryGetValue("ESB-In-IsAccessTokenSendNull", out var isAccessTokenSendNull);
            var isAccessTokenCanNull = hasStaticValue && isAccessTokenSendNull.ToSafeBool();

            var issueTransaction = new IssueTransaction
            {
                Amount = InputRequestModel.SourceAmount ?? 0,
                SrcAccNo = InputRequestModel.SourceAccount,
                TransactionId = getTran.TransactionId,
                ClientId = DispatcherMessage.ClientId,
                BillSerialNumber = InputRequestModel.TransferBillNumber,
                SecondaryBillSerialNumber = SecondaryBillSerialNumber,
                DestAccList = InputRequestModel.Creditors.ToJson(),
                Branch = InputRequestModel.CurrentBranch,
                MetaData = CommonHelper.IsTransactionWithEsbUser(InputRequestModel) ?
                   new
                   {
                       AccessToken = isAccessTokenCanNull ? null : accessToken,
                       CoreUserName = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"],
                       CorePassword = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"]

                   }.ToJson()
                 : new
                 {
                     AccessToken = isAccessTokenCanNull ? null : accessToken,
                     CoreUserName = InputRequestModel.UserName,
                     CorePassword = InputRequestModel.Password,
                     CoreClient = InputRequestModel.Client
                 }.ToJson()
            };
            DispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, DispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
        }

        public void GenerateCoreRequest()
        {
            var ip = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];

            var client = "";
            string currentBranch;
            string username;
            string password;
            if (CommonHelper.IsTransactionWithEsbUser(InputRequestModel))
            {
                username = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                password = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                currentBranch = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                if (DispatcherMessage.MediatorNamespaces.Contains("Mediator.BillPaymentWithAccount"))
                    currentBranch = InputRequestModel.CurrentBranch;

                if (DispatcherMessage.MediatorNamespaces.Contains("Mediator.ChargingWithAccount"))
                    currentBranch = InputRequestModel.CurrentBranch;
            }
            else
            {
                username = InputRequestModel.UserName;
                password = InputRequestModel.Password;
                currentBranch = InputRequestModel.CurrentBranch;
                client = "client=" + $@"""{InputRequestModel.Client}""";
            }
            InputRequestModel.CurrentBranch = currentBranch;





            var request = new StringBuilder().Append($@"<list>
                                 <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"" {client}>
                                   <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{InputRequestModel.TransactionId}"">
                                    <request no=""1"">
                                    <parameter key=""comment"" value=""{(string.IsNullOrWhiteSpace(InputRequestModel.TitleComment) ? "سند انتقال وجه " : InputRequestModel.TitleComment)}"" type=""constant""/>
                                    <parameter key=""documentExtraInfo"" value=""{DocumentExtraInfo()}"" type=""constant""/>
                                    <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                    <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                    <parameter key=""transferMoneyBillNumber"" value=""{(InputRequestModel.DeactiveBillNumStarPrefix ? "" : "*")}{InputRequestModel.TransferBillNumber}"" type=""constant""/>
                                    <parameter key=""item"" value=""{InputRequestModel.DebtorCommand}#{InputRequestModel.CreditorCommand}"" type=""constant""/>
                                    <parameter key=""itemComment"" value=""{InputRequestModel.SourceComment}#{InputRequestModel.CreditorComment}"" type=""constant""/>
                                    <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo()}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(InputRequestModel.CauseTypeCode))
            {
                request.Append($@"<parameter key=""causeTypeCode"" value=""{InputRequestModel.CauseTypeCode}"" type=""constant""/>");

            }

            request.Append($@"</request>
                             </usecase>
                            </usecases>
                        </list>");

            DispatcherMessage.X_Www_Form_Urlencoded_Content = request.ToString();
        }



        private void CreateSystemMetaDataPatternForCore(StringBuilder documentItemExtraInfo, bool isClientInfoNeeded, List<Detail> systemMetaDataList = null , List<Detail> userMetData = null)
        {
            StringBuilder systemMetaData = new();

            Dictionary<string, string> systemMetaItems = [];
            Dictionary<string, string> mainSystemMetaItems = [];

            if (isClientInfoNeeded)
            {
                mainSystemMetaItems.TryAdd("'TrxClientId'", $"'{DispatcherMessage.Client.ApiKey}'");
                mainSystemMetaItems.TryAdd("'TrxClientName'", $"'{DispatcherMessage.Client.Name}'");
            }

            if (systemMetaDataList != null)
            {
                foreach (var itemSystem in systemMetaDataList)
                {
                    var key = $"'{itemSystem.Key}'";
                    var value = $"'{itemSystem.Value}'";

                    mainSystemMetaItems.TryAdd(key, value);
                }
            }

            systemMetaItems.Add("'gateType'", "'Esb'");

            systemMetaData.Append(systemMetaItems.ToJson().Trim('{', '}').Replace("\"", ""));

            if (mainSystemMetaItems.Count != 0)
            {
                systemMetaData.Append($",'Main_Sys_Meta_Data':{mainSystemMetaItems.ToJson().Replace("\"", "")}");
            }

            var userMeta = CreateUserMetaData(userMetData);


            documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[{userMeta}],'systemMetaData':{{{systemMetaData.ToString()}}}}}#");
        }

        private string CreateUserMetaData(List<Detail> metadata)
        {
            if (metadata != null && metadata.Any())
            {
                var userMetaDataList = new Dictionary<string, string>();
                foreach (var item in metadata)
                {
                    var key = $"'{item.Key}'";
                    var value = $"'{item.Value}'";
                    userMetaDataList.Add(key, value);
                }
                return userMetaDataList.ToJson().Replace("\"", "");
            }
            return "";
        }


        private string DocumentExtraInfo()
        {
            StringBuilder documentItemExtraInfo = new();

            CreateSystemMetaDataPatternForCore(documentItemExtraInfo, false,null,InputRequestModel.UserMetaData);

            var result = documentItemExtraInfo.ToString().TrimEnd('#');
            return result;
        }

        private string DocumentItemExtraInfo()
        {
            StringBuilder documentItemExtraInfo = new();
            bool isClientInfoNeeded = !DispatcherMessage.RequestHeaders.ContainsKey("accessToken");

            CreateSystemMetaDataPatternForCore(documentItemExtraInfo, isClientInfoNeeded, InputRequestModel.SystemMetaData,InputRequestModel.SrcItemUserMetaData);

            foreach (var creditor in InputRequestModel.Creditors)
            {

                if (creditor.SystemMetaData != null && creditor.SystemMetaData.Any())
                {
                    CreateSystemMetaDataPatternForCore(documentItemExtraInfo, isClientInfoNeeded, creditor.SystemMetaData,creditor.ItemUserMetaData);
                }
            }

            var result = documentItemExtraInfo.ToString().TrimEnd('#');
            return result;
        }

        public void PrePareInputData()
        {
            var billSerialNumbers = CommonHelper.MakeBillSerialNumber();
            SecondaryBillSerialNumber = billSerialNumbers.SecondaryBillSerialNumber;
            SecondaryBillSerialNumber = string.IsNullOrWhiteSpace(InputRequestModel.TransferBillNumber)
            ? SecondaryBillSerialNumber : InputRequestModel.TransferBillNumber;

            FillDocumentType();
            var body = DispatcherMessage.GetExtraValue<string>("IssueModel");
            var isExtra = !string.IsNullOrEmpty(body);
            if (isExtra) CreateCommentWithTransKind(body);
            SetCreditorCommand();
            SetCreditorComment();
            SetDebtorCommand();
        }

        #region Private methods for filling some InputRequestModel properties
        private void FillDocumentType()
        {
            InputRequestModel.DocumentItemType = string.IsNullOrWhiteSpace(InputRequestModel.DocumentItemType) ?
                               InputRequestModel.SourceAccount.GetDocumentType().docType :
                               InputRequestModel.DocumentItemType.ToUpper();

            InputRequestModel.SourceAccount = !string.IsNullOrEmpty(InputRequestModel.SourceAccount) && !InputRequestModel.SourceAccount.Contains("@") && InputRequestModel.DocumentItemType == ItemTypes.TOPIC.ToString() ?
                            InputRequestModel.SourceAccount + "@" + InputRequestModel.BranchCode :
                              InputRequestModel.DocumentItemType == ItemTypes.VIRTUALBOX.ToString() ?
                              InputRequestModel.BranchCode + "@" + InputRequestModel.PersonnelCode :
                              InputRequestModel.SourceAccount;

            InputRequestModel.DocumentItemTypeName = InputRequestModel.DocumentItemType.GetDocumentName();

            InputRequestModel.Creditors.ForEach(e => e.DocumentItemType = string.IsNullOrWhiteSpace(e.DocumentItemType) ?
                                   e.DestinationAccount.GetDocumentType().docType :
                                   e.DocumentItemType.ToUpper());

            InputRequestModel.Creditors.ForEach(e => e.DocumentItemTypeName = e.DocumentItemType.GetDocumentName());

            InputRequestModel.Creditors.ForEach(e => e.DestinationAccount = !string.IsNullOrEmpty(e.DestinationAccount) && !e.DestinationAccount.Contains("@") && e.DocumentItemType == ItemTypes.TOPIC.ToString() ?
                                   e.DestinationAccount + "@" + e.BranchCode :
                                   e.DocumentItemType == ItemTypes.VIRTUALBOX.ToString() ?
                                   e.BranchCode + "@" + e.PersonnelCode :
                                   e.DestinationAccount);
        }

        private void CreateCommentWithTransKind(string inpuData)
        {
            var sourceAccount = string.IsNullOrEmpty(InputRequestModel.SourceAccount) && InputRequestModel.DocumentItemType == ItemTypes.VIRTUALBOX.ToString() ? InputRequestModel.PersonnelCode : InputRequestModel.SourceAccount;

            switch (InputRequestModel.TransactionKind)
            {
                case TransactionKind.BillPayment:
                    InputRequestModel.TitleComment = "پرداخت قیض ";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ريال جهت پرداخت قبض";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0}ريال جهت پرداخت قبض");
                    break;
                case TransactionKind.ChargeCard:
                    InputRequestModel.TitleComment = "خرید شارژ";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ريال جهت خرید شارژ";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0}ريال جهت خرید شارژ");
                    break;
                case TransactionKind.EPayment:
                    InputRequestModel.TitleComment = "تراکنش خرید";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {InputRequestModel.SourceAmount} جهت تراکنش خرید";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز مبلغ {e.DestinationAmount:N0}ريال به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} جهت تراکنش خرید");
                    break;
                case TransactionKind.Refund:

                    break;
                case TransactionKind.PayOrder:
                    InputRequestModel.TitleComment = "انتقال وجه";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال جهت انتقال وجه ";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} به شماره {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0}ريال جهت انتقال وجه ");
                    break;
                case TransactionKind.CardInformation:

                    break;
                case TransactionKind.GetStatement:
                    break;
                case TransactionKind.ChangePin:
                    break;
                case TransactionKind.MciTopup:
                    break;
                case TransactionKind.AccountInformation:
                    break;
                case TransactionKind.TransferToAccount:
                    break;
                case TransactionKind.OnlineBillPayment:
                    break;
                case TransactionKind.PrepareOnlineBill:
                    break;
                case TransactionKind.OnlineBillTracking:
                    break;
                case TransactionKind.ThirdPartyPayment:
                    break;
                case TransactionKind.GetSubAccount:
                    break;
                case TransactionKind.CardAuthenticate:
                    break;

                case TransactionKind.ComprehensiveBillPayment:
                    InputRequestModel.TitleComment = "پرداخت قیض";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ريال جهت پرداخت قبض." + $" شناسه قبض: {InputRequestModel.BillId}, شناسه پرداخت: {InputRequestModel.PayId}.";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} و واریز وجه به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0} ريال جهت پرداخت قبض." + $" شناسه قبض: {InputRequestModel.BillId}, شناسه پرداخت: {InputRequestModel.PayId}.");
                    break;
                case TransactionKind.ComprehensiveChargePayment:
                    InputRequestModel.TitleComment = "خرید شارژ";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ريال جهت خرید شارژ.";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0} ريال جهت خرید شارژ");
                    break;

                case TransactionKind.InstallmentPaymentByContractNumber:
                case TransactionKind.KowsarInstallmentPayment:
                    var installmentMoreDetail = inpuData.JsonDeserialize<InstallmentDetail>();

                    InputRequestModel.TitleComment = "سند برداشت قسط از حساب اقساط - اعتبارات ";
                    InputRequestModel.SourceComment = $@"برداشت قسط به شماره قرارداد  {installmentMoreDetail.MoreDetail.ContractNumber}از {InputRequestModel.DocumentItemTypeName} مشتری به شماره {InputRequestModel.SourceAccount} به مبلغ {InputRequestModel.SourceAmount}ريال";
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت قسط به شماره قرارداد  {installmentMoreDetail.MoreDetail.ContractNumber}از {InputRequestModel.DocumentItemTypeName} مشتری به شماره {InputRequestModel.DocumentItemTypeName} {InputRequestModel.SourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ریال و واریز مبلغ {e.DestinationAmount:N0}ريال به {e.DocumentItemTypeName} {e.DestinationAccount}.");
                    break;

                case TransactionKind.ArdPayment:
                    break;
                case TransactionKind.IssueDocument:

                    break;
                case TransactionKind.Assurance:
                    InputRequestModel.TitleComment = "پرداخت حق بیمه";
                    InputRequestModel.SourceComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0} ريال جهت پرداخت حق بیمه." + (!string.IsNullOrWhiteSpace(InputRequestModel.SourceComment) ? " - " + InputRequestModel.SourceComment : "");
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ {InputRequestModel.SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0} ريال جهت پرداخت حق بیمه" + (!string.IsNullOrWhiteSpace(e.DestinationComment) ? " - " + e.DestinationComment : ""));
                    break;
                default:
                    InputRequestModel.TitleComment = "انتقال وجه";
                    InputRequestModel.SourceComment = $@"انتقال وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به مبلغ  {InputRequestModel.SourceAmount:N0}ريال" + (!string.IsNullOrWhiteSpace(InputRequestModel.SourceComment) ? " - " + InputRequestModel.SourceComment : "");
                    InputRequestModel.Creditors.ForEach(e => e.DestinationComment = $@"انتقال وجه از {InputRequestModel.DocumentItemTypeName} {sourceAccount} به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0}ريال" + (!string.IsNullOrWhiteSpace(e.DestinationComment) ? " - " + e.DestinationComment : ""));
                    break;
            }
        }

        private void SetCreditorCommand()
        {
            InputRequestModel.CreditorCommand = string.Join("#", InputRequestModel.Creditors.Select(e => $"{e.DocumentItemType},{(e.DocumentItemType.ToUpper() == ItemTypes.BOX.ToString() ? "-" : e.DestinationAccount)},{e.IsDebtor},{e.DestinationAmount}"));
        }

        private void SetCreditorComment()
        {
            InputRequestModel.CreditorComment = string.Join("#", InputRequestModel.Creditors.Select(e => $"{e.DestinationComment}"));
        }

        private void SetDebtorCommand()
        {
            InputRequestModel.DebtorCommand = $@"{InputRequestModel.DocumentItemType},{(InputRequestModel.DocumentItemType.ToUpper() == ItemTypes.BOX.ToString() ? "-" : InputRequestModel.SourceAccount)},true,{InputRequestModel.SourceAmount}";
        }

        public string CheckExtraInfoRequired()
        {
            return string.Empty;
        }
        #endregion
    }
}