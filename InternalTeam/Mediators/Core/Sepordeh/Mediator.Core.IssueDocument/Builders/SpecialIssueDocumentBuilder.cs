using Mediator.Core.IssueDocument.Helpers;
using Mediator.Core.IssueDocument.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;

namespace Mediator.Core.IssueDocument.Builders
{
    public class SpecialIssueDocumentBuilder : IBuilder
    {
        public SpecialIssueDocumentBuilder(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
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

            if (InputRequestModel.UserMetaData != null && InputRequestModel.UserMetaData.Any())
            {
                for (int i = 0; i < InputRequestModel.UserMetaData.Count; i++)
                {
                    if (string.IsNullOrEmpty(InputRequestModel.UserMetaData[i].Key))
                        throw new MediatorException("InvalidUserMetaData.Key", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"UserMetaData[{i}].Key" } });
                    if (string.IsNullOrEmpty(InputRequestModel.UserMetaData[i].Value))
                        throw new MediatorException("InvalidUserMetaData.Value", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"UserMetaData[{i}].Value" } });
                }
            }

            if (string.IsNullOrEmpty(InputRequestModel.DocumentTitle))
                throw new MediatorException("InvalidDocumentTitle", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentTitle" } });

            if (!InputRequestModel.DocumentItem.Any() || InputRequestModel.DocumentItem == null)
                throw new MediatorException("InvalidDocumentItem", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentItem" } });

            if (string.IsNullOrEmpty(InputRequestModel.TransactionId))
                throw new MediatorException("InvalidTransactionId", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "TransactionId" } });

            var totalDebtor = InputRequestModel.DocumentItem.Where(x => x.IsDeptor == true).Sum(d => d.Amount);
            var totalCreditor = InputRequestModel.DocumentItem.Where(x => x.IsDeptor == false).Sum(d => d.Amount);
            if (totalDebtor != totalCreditor)
                throw new MediatorException("InvalidInputSpecialIssueDoc", 4642);

            for (int i = 0; i < InputRequestModel.DocumentItem.Count; i++)
            {
                var item = InputRequestModel.DocumentItem[i];
                if (string.IsNullOrEmpty(item.DocumentItemType))
                    throw new MediatorException("InvalidDocumentItem.DocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].DocumentItemType" } });

                if (!Enum.IsDefined(typeof(ItemTypes), item.DocumentItemType))
                    throw new MediatorException("InvalidDocumentItem.DocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"DocumentItem[{i}].DocumentItemType" } });

                if (string.IsNullOrEmpty(item.Comment))
                    throw new MediatorException("InvalidDocumentItem.Comment", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].Comment" } });

                if (!string.IsNullOrEmpty(item.IsoCode) && string.IsNullOrEmpty(item.ItemSOC))
                    throw new MediatorException("InvalidDocumentItem.ItemSOC", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemSOC" } });

                if (item.ItemUserMetaData != null && item.ItemUserMetaData.Any())
                {
                    for (int j = 0; j < item.ItemUserMetaData.Count; j++)
                    {
                        if (string.IsNullOrEmpty(item.ItemUserMetaData[j].Key))
                            throw new MediatorException("InvalidDocumentItem.ItemUserMetaData.Key", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemUserMetaData[{j}].Key" } });

                        if (string.IsNullOrEmpty(item.ItemUserMetaData[j].Value))
                            throw new MediatorException("InvalidDocumentItem.ItemUserMetaData.Value", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemUserMetaData[{j}].Value" } });
                    }
                }

                if (item.SystemMetaData != null && item.SystemMetaData.Any())
                {
                    for (int j = 0; j < item.SystemMetaData.Count; j++)
                    {
                        if (string.IsNullOrEmpty(item.SystemMetaData[j].Key))
                            throw new MediatorException("InvalidDocumentItem.SystemMetaData.Key", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].SystemMetaData[{j}].Key" } });
                    }
                }

                if (item.DocumentItemType == ItemTypes.VIRTUALBOX.ToString())
                {
                    if (string.IsNullOrEmpty(item.PersonnelCode))
                        throw new MediatorException("InvalidDocumentItem.PersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].PersonnelCode" } });

                    if (string.IsNullOrEmpty(item.BranchCode))
                        throw new MediatorException("InvalidDocumentItem.BranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].BranchCode" } });
                }
                else
                {
                    if (item.DocumentItemType != ItemTypes.BOX.ToString() && string.IsNullOrEmpty(item.AccountNumber))
                        throw new MediatorException("InvalidDocumentItem.AccountNumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].AccountNumber" } });

                    if (item.DocumentItemType == ItemTypes.TOPIC.ToString() && string.IsNullOrEmpty(item.BranchCode))
                        throw new MediatorException("InvalidDocumentItem.BranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].BranchCode" } });
                }
            }

            if (!string.IsNullOrWhiteSpace(InputRequestModel.IssueType) && !Enum.IsDefined(typeof(TransferType), InputRequestModel.IssueType))
            {
                throw new MediatorException("Invalid IssueType", 1038, new List<ErrorItem> { new() { Code = 1038, ParamName = "IssueType" } });
            }
        }

        public async Task AddTransaction(ILogger logger)
        {
            //var needToAddTrx = true;
            //var NoNeedToAddTrx = DispatcherMessage.GetExtraValue<bool?>("NoNeedToAddIssueTrx");
            //if (NoNeedToAddTrx != null && NoNeedToAddTrx == true)
            //    needToAddTrx = false;

            //if (needToAddTrx)
            //{
            var getTran = await DispatcherMessage.GetTransactionIdVer02();
            if (!getTran.IsSuccess)
                throw new MediatorException("ChecktrxIdOrBts", getTran.RsCode);

            string accessToken = CommonHelper.CheckAndGetAccessToken(logger, DispatcherMessage);

            InputRequestModel.TransactionId = getTran.RequestTransactionId;

            var totalAmount = InputRequestModel.DocumentItem.Where(x => x.IsDeptor == true).Sum(d => d.Amount);

            var issueTransactionDetails = new List<IssueTransactionDetail>();

            var hasStaticValue = DispatcherMessage.StaticValues.TryGetValue("ESB-In-IsAccessTokenSendNull", out var isAccessTokenSendNull);
            var isAccessTokenCanNull = hasStaticValue && isAccessTokenSendNull.ToSafeBool();

            issueTransactionDetails.AddRange(InputRequestModel.DocumentItem.Select(item => new IssueTransactionDetail
            {
                Amount = ((long)item.Amount),
                AccountNumber = string.IsNullOrEmpty(item.AccountNumber) ? item.PersonnelCode : item.AccountNumber,
                BranchCode = item.BranchCode,
                DocumentItemType = item.DocumentItemType,
                Comment = item.Comment,
                IsDeptor = item.IsDeptor.ToSafeBool(),
                BillNumber = item.BillNumber
            }));

            var issueTransaction = new IssueTransaction
            {
                Amount = ((long)totalAmount),
                SrcAccNo = "",
                TransactionId = getTran.TransactionId,
                ClientId = DispatcherMessage.ClientId,
                BillSerialNumber = InputRequestModel.TransferBillNumber,
                SecondaryBillSerialNumber = SecondaryBillSerialNumber,
                DestAccList = "",
                IssueTransactionDetails = issueTransactionDetails,
                Branch = (DispatcherMessage.StaticValues.TryGetValue("BranchCode", out var branch) && !string.IsNullOrEmpty(branch)) ? branch : InputRequestModel.CurrentBranch,
                MetaData = CommonHelper.IsTransactionWithTokenAndUserName(InputRequestModel, DispatcherMessage) ? new
                {
                    AccessToken = isAccessTokenCanNull ? null : accessToken,
                    CoreUserName = InputRequestModel.UserName,
                    CorePassword = string.Empty,
                    InputRequestModel.BranchCode

                }.ToJson() : CommonHelper.IsTransactionWithEsbUser(InputRequestModel) ?
                new
                {
                    AccessToken = isAccessTokenCanNull ? null : accessToken,
                    CoreUserName = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"],
                    CorePassword = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"]
                }.ToJson() :
                new
                {
                    AccessToken = isAccessTokenCanNull ? null : accessToken,
                    CoreUserName = InputRequestModel.UserName,
                    CorePassword = InputRequestModel.Password,
                    CoreClient = InputRequestModel.Client,
                }.ToJson(),
                TransferType = InputRequestModel.IssueType
            };
            DispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, DispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
            //}
        }

        public void GenerateCoreRequest()
        {
            //var extraValue = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.PAYAISSUEDOCUMENT.START");
            string itemTransferMoneyBillNumber = string.Join("#", InputRequestModel.DocumentItem.Select(x => x.BillNumber));

            //if (extraValue != null || !string.IsNullOrEmpty(extraValue))
            //{
            //    var inputRequest = extraValue.JsonDeserialize<BillStructureResponseModel>();
            //    if (inputRequest != null && !inputRequest.IsSuccess && inputRequest.RsCode != 1)
            //    {
            //        InputRequestModel.TransferBillNumber = InputRequestModel.DocumentItem.Where(x => x.IsDeptor == false).Select(x => x.BillNumber).FirstOrDefault();
            //        itemTransferMoneyBillNumber = null;
            //    }
            //}

            var client = "";
            string username;
            string password;
            string currentBranch;


            var hasClientConfig = DispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMappingPaya", out string config);//;
            var mappedClient = config?.JsonDeserialize<List<ClientMappingConfigModel>>().FirstOrDefault(c => c.ApiKey == InputRequestModel.ApiKey);


            if (CommonHelper.IsTransactionWithTokenAndUserName(InputRequestModel, DispatcherMessage))
            {
                username = InputRequestModel.UserName;
                password = string.Empty;
                currentBranch = InputRequestModel.BranchCode;
            }
            else if (CommonHelper.IsTransactionWithEsbUser(InputRequestModel) && string.IsNullOrEmpty(InputRequestModel.ApiKey))
            {

                username = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                password = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                currentBranch = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            }
            else if (!string.IsNullOrEmpty(InputRequestModel.ApiKey) && hasClientConfig && mappedClient != null)
            {
                username = mappedClient.Username;
                password = mappedClient.Password;
                currentBranch = mappedClient.Branch;
                client = mappedClient.Client;
            }
            else
            {
                username = InputRequestModel.UserName;
                password = InputRequestModel.Password;
                currentBranch = InputRequestModel.CurrentBranch;
                client = "client=" + $@"""{InputRequestModel.Client}""";
            }
            if (DispatcherMessage.StaticValues.TryGetValue("BranchCode", out var branch) && !string.IsNullOrEmpty(branch))
                currentBranch = branch;

            InputRequestModel.CurrentBranch = currentBranch;

            var ip = DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            if (!string.IsNullOrEmpty(InputRequestModel.Ip))
            {
                ip = InputRequestModel.Ip;
            }

            var item = new StringBuilder();
            var itemComment = new StringBuilder();

            foreach (var doc in InputRequestModel.DocumentItem)
            {

                string amount = string.Empty;
                if (!string.IsNullOrEmpty(doc.IsoCode) && doc.IsoCode.ToUpper() != "IRR")
                {
                    amount = doc.Amount.ToSafeString();
                }
                else
                {
                    amount = doc.Amount.ToSafeString().SplitString(".").FirstOrDefault();
                }
                item.Append($"{doc.DocumentItemType},{(doc.DocumentItemType.ToUpper() == ItemTypes.TOPIC.ToString() ? $"{doc.AccountNumber}@{doc.BranchCode}" : doc.DocumentItemType.ToUpper() == ItemTypes.VIRTUALBOX.ToString() ? $"{doc.BranchCode}@{doc.PersonnelCode}" : doc.DocumentItemType.ToUpper() == ItemTypes.BOX.ToString() ? "-" : doc.AccountNumber)},{doc.IsDeptor},{amount}{(string.IsNullOrEmpty(doc.WithdrawalTool) ? string.Empty : "," + doc.WithdrawalTool)}#");
                itemComment.Append($"{doc.Comment}#");
            }

            var asyncTrackerId = CommonHelper.GetAsyncTrackerId(DispatcherMessage);

            var request = new StringBuilder().Append($@"<list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"" {client}>
                            <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{InputRequestModel.TransactionId}"" asyncTrackerId=""{asyncTrackerId}"">
                            <request no=""1"">
                            <parameter key=""comment"" value=""{InputRequestModel.DocumentTitle}"" type=""constant""/>
                            <parameter key=""documentExtraInfo"" value=""{DocumentExtraInfo()}"" type=""constant""/>
                            <parameter key=""branchCode"" value=""{InputRequestModel.BranchCode ?? currentBranch}"" type=""constant""/>
                            <parameter key=""transferMoneyBillNumber"" value=""{(InputRequestModel.DeactiveBillNumStarPrefix ? "" : "*")}{InputRequestModel.TransferBillNumber}"" type=""constant""/>
                            <parameter key=""itemTransferMoneyBillNumber"" value=""{itemTransferMoneyBillNumber}"" type=""constant""/>
                            <parameter key=""item"" value=""{item.ToString().TrimEnd('#')}"" type=""constant""/>
                            <parameter key=""itemComment"" value=""{itemComment.ToString().TrimEnd('#')}"" type=""constant""/>
                            {AddOptionalTag()}
                            <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo()}"" type=""constant""/>");



            var debtorsList = InputRequestModel.DocumentItem.Where(i => i.IsDeptor == true).ToList();
            StringBuilder customerNumbers = new StringBuilder();
            StringBuilder debtorDepositNumber = new StringBuilder();

            if (debtorsList.AnyNotNull())
            {


                foreach (var debtor in debtorsList)
                {
                    if (debtor.CustomerNumbers.AnyNotNull())
                    {
                        customerNumbers.Append(string.Join("$", debtor.CustomerNumbers).TrimEnd('$'));
                        customerNumbers.Append("@");
                        debtorDepositNumber.Append(debtor.AccountNumber + "$" + debtor.Amount);
                        debtorDepositNumber.Append("@");
                    }
                }

            }

            if (customerNumbers.ToString().TrimEnd('@').Length > 0)
            {
                request.Append($@"<parameter key=""customerNumber"" value=""{customerNumbers.ToString().TrimEnd('@')}"" type=""constant""/>");
            }

            if (debtorDepositNumber.ToString().TrimEnd('@').Length > 0 & customerNumbers.ToString().TrimEnd('@').Length > 0)
            {
                request.Append($@"<parameter key=""debtorDepositNumber"" value=""{debtorDepositNumber.ToString().TrimEnd('@')}"" type=""constant""/>");
            }

            if (InputRequestModel.FromCMS != null)
            {
                request.Append($@"<parameter key=""fromCMS"" value=""{InputRequestModel.FromCMS}"" type=""constant""/>");

            }
            if (!string.IsNullOrEmpty(InputRequestModel.CauseTypeCode))
            {
                request.Append($@"<parameter key=""causeTypeCode"" value=""{InputRequestModel.CauseTypeCode}"" type=""constant""/>");

            }
            if (!string.IsNullOrEmpty(InputRequestModel.DocumentTemplateCode))
            {
                request.Append($@"<parameter key=""documentTemplateCode"" value=""{InputRequestModel.DocumentTemplateCode}"" type=""constant""/>");

            }
            var isoCode = InputRequestModel.DocumentItem.Select(x => x.IsoCode).FirstOrDefault();
            if (string.IsNullOrEmpty(isoCode))
            {
                isoCode = "IRR";
            }
            else
            {
                var itemSocValue = new StringBuilder();
                foreach (var documentItem in InputRequestModel.DocumentItem)
                {
                    itemSocValue.Append(documentItem.ItemSOC);
                    if (!string.IsNullOrWhiteSpace(documentItem.ItemBrokerage))
                    {
                        itemSocValue.Append($",{documentItem.ItemBrokerage}");
                    }
                    itemSocValue.Append("#");
                }
                request.Append($@"<parameter key=""itemSOC"" value=""{itemSocValue.ToString().TrimEnd('#')}"" type=""constant""/>");
            }
            request.Append($@"<parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode='{isoCode}'"" type=""query""/>");
            request.Append($@"</request>
                             </usecase>
                            </usecases>
                             </list>");

            DispatcherMessage.X_Www_Form_Urlencoded_Content = request.ToString();
        }

        private string AddOptionalTag()
        {
            if (!string.IsNullOrEmpty(InputRequestModel.Confirmer))
                return $@"<parameter key=""confirmerUid"" value=""{InputRequestModel.Confirmer}"" type=""constant""/>";
            else
                return string.Empty;
        }

        public void PrePareInputData()
        {
            var billSerialNumbers = CommonHelper.MakeBillSerialNumber();
            SecondaryBillSerialNumber = billSerialNumbers.SecondaryBillSerialNumber;

            SecondaryBillSerialNumber = string.IsNullOrWhiteSpace(InputRequestModel.TransferBillNumber)
            ? SecondaryBillSerialNumber : InputRequestModel.TransferBillNumber;
        }

        #region Private Methods for Creating Core Pattern
        private string DocumentExtraInfo()
        {
            var userMetaData = CreateUserMetaData();
            var systemMetaData = CreateSystemMetaData();

            return $"{{'type':'','scope':'','token':null,'userMetaData':[{userMetaData}],'systemMetaData':{systemMetaData}}}";
        }

        private string CreateUserMetaData()
        {
            var hasUserMetaDataExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-UserMetaDataExtraValues", out var extraValue);
            if (hasUserMetaDataExtraValues && !string.IsNullOrEmpty(extraValue))
            {
                var userMetaDataExtraValues = extraValue.Split(",");
                foreach (var item in userMetaDataExtraValues)
                {
                    var key = item.Split(":").FirstOrDefault();
                    var value = item.Split(":").LastOrDefault();
                    if (InputRequestModel.UserMetaData != null && InputRequestModel.UserMetaData.Any())
                    {
                        var foundItemInUserMetaData = InputRequestModel.UserMetaData.FirstOrDefault(r => r.Key == key);
                        if (foundItemInUserMetaData == null)
                            InputRequestModel.UserMetaData.Add(new Detail() { Key = key, Value = value });
                    }
                    else
                    {
                        InputRequestModel.UserMetaData = new List<Detail> { new Detail { Key = key, Value = value } };
                    }

                }

            }

            if (InputRequestModel.UserMetaData != null && InputRequestModel.UserMetaData.Any())
            {
                var userMetaDataList = new Dictionary<string, string>();
                foreach (var item in InputRequestModel.UserMetaData)
                {
                    var key = $"'{item.Key}'";
                    var value = $"'{item.Value}'";
                    userMetaDataList.Add(key, value);
                }
                return userMetaDataList.ToJson().Replace("\"", "");
            }
            return "";
        }

        private string CreateSystemMetaData()
        {
            var systemMetaDataList = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(InputRequestModel.TerminalCode))
            {
                systemMetaDataList.Add("'terminalCode'", $"'{InputRequestModel.TerminalCode}'");
            }
            if (!string.IsNullOrEmpty(InputRequestModel.TransactionChannel))
            {
                systemMetaDataList.Add("'transactionChannel'", $"'{InputRequestModel.TransactionChannel}'");
            }
            if (!string.IsNullOrEmpty(InputRequestModel.DocumentExtraInfoIgnoreSayahBizCheck))
            {
                systemMetaDataList.Add("'DOCUMENT_EXTRA_INFO_IGNORE_SAYAH_BIZ_CHECK'", $"'{InputRequestModel.DocumentExtraInfoIgnoreSayahBizCheck}'");
            }
            if (!string.IsNullOrEmpty(InputRequestModel.TransactionType))
            {
                systemMetaDataList.Add("'transactionType'", $"'{InputRequestModel.TransactionType}'");
            }
            if (!string.IsNullOrEmpty(InputRequestModel.BusinessCode))
            {
                systemMetaDataList.Add("'BUSINESS_CODE'", $"'{InputRequestModel.BusinessCode}'");
            }

            systemMetaDataList.Add("'gateType'", "'Esb'");


            //var hasSystemMetaDataExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-SystemMetaDataExtraValues", out var extraValue);
            //if (hasSystemMetaDataExtraValues && !string.IsNullOrEmpty(extraValue))
            //{
            //    var systemMetaDataExtraValues = extraValue.Split(",");
            //    foreach (var item in systemMetaDataExtraValues)
            //    {
            //        var key = item.Split(":").FirstOrDefault();
            //        key = $"'{key}'";
            //        var value = item.Split(":").LastOrDefault();
            //        value = $"'{value}'";
            //        if (systemMetaDataList != null && systemMetaDataList.Any())
            //        {
            //            if (!systemMetaDataList.ContainsKey(key))
            //                systemMetaDataList.Add(key, value);
            //        }
            //        else
            //            systemMetaDataList.Add(key, value);

            //    }
            //}

            var result = systemMetaDataList.ToJson().Replace("\"", "");
            return string.IsNullOrEmpty(result) ? "{}" : result;
        }

        private string DocumentItemExtraInfo()
        {
            var documentItemExtraInfo = new StringBuilder();

            foreach (var item in InputRequestModel.DocumentItem)
            {
                var systemMetaData = new StringBuilder();
                var systemMetaItems = new Dictionary<string, string>();
                var mainSystemMetaItems = new Dictionary<string, string>();
                if (!DispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    mainSystemMetaItems.TryAdd("'TrxClientId'", $"'{DispatcherMessage.Client.ApiKey}'");
                    mainSystemMetaItems.TryAdd("'TrxClientName'", $"'{DispatcherMessage.Client.Name}'");
                }
                if (item.SystemMetaData != null && item.SystemMetaData.Any())
                {

                    foreach (var itemSystem in item.SystemMetaData)
                    {
                        var key = $"'{itemSystem.Key}'";
                        var value = $"'{itemSystem.Value}'";

                        mainSystemMetaItems.TryAdd(key, value);
                    }


                    if (!systemMetaItems.ContainsKey("'secondaryBillSerialNumber'") && !string.IsNullOrEmpty(item.SecondaryBillSerialNumber))
                    {
                        systemMetaItems.Add("'secondaryBillSerialNumber'", $"'{item.SecondaryBillSerialNumber}'");
                    }

                    if (!systemMetaItems.ContainsKey("'transactionFirstName'") && !string.IsNullOrEmpty(item.TransactionFirstName))
                    {
                        systemMetaItems.Add("'transactionFirstName'", $"'{item.TransactionFirstName}'");
                    }

                    if (!systemMetaItems.ContainsKey("'transactionLastName'") && !string.IsNullOrEmpty(item.TransactionLastName))
                    {
                        systemMetaItems.Add("'transactionLastName'", $"'{item.TransactionLastName}'");
                    }

                    if (!systemMetaItems.ContainsKey("'srcDepositNumber'") && !string.IsNullOrEmpty(item.SrcDepositNumber))
                    {
                        systemMetaItems.Add("'srcDepositNumber'", $"'{item.SrcDepositNumber}'");
                    }

                    if (!systemMetaItems.ContainsKey("'destDepositNumber'") && !string.IsNullOrEmpty(item.DestDepositNumber))
                    {
                        systemMetaItems.Add("'destDepositNumber'", $"'{item.DestDepositNumber}'");
                    }

                    if (!systemMetaItems.ContainsKey("'sideName'") && !string.IsNullOrEmpty(item.SideName))
                    {
                        systemMetaItems.Add("'sideName'", $"'{item.SideName}'");
                    }

                    if (!systemMetaItems.ContainsKey("'sequenceCounter'") && !string.IsNullOrEmpty(item.SequenceCounter))
                    {
                        systemMetaItems.Add("'sequenceCounter'", $"'{item.SequenceCounter}'");
                    }

                    if (!systemMetaItems.ContainsKey("'rrn'") && !string.IsNullOrEmpty(item.RRN))
                    {
                        systemMetaItems.Add("'rrn'", $"'{item.RRN}'");
                    }

                    if (!systemMetaItems.ContainsKey("'acquireBankId'") && !string.IsNullOrEmpty(item.AcquireBankId))
                    {
                        systemMetaItems.Add("'acquireBankId'", $"'{item.AcquireBankId}'");
                    }

                    if (!systemMetaItems.ContainsKey("'acquireBankCode'") && !string.IsNullOrEmpty(item.AcquireBankCode))
                    {
                        systemMetaItems.Add("'acquireBankCode'", $"'{item.AcquireBankCode}'");
                    }

                    if (!systemMetaItems.ContainsKey("'acquireBankName'") && !string.IsNullOrEmpty(item.AcquireBankName))
                    {
                        systemMetaItems.Add("'acquireBankName'", $"'{item.AcquireBankName}'");
                    }

                    if (!systemMetaItems.ContainsKey("'gateType'"))
                    {
                        if (!string.IsNullOrEmpty(item.GateType))
                        {
                            systemMetaItems.Add("'gateType'", $"'{item.GateType}'");
                        }
                        else
                        {
                            systemMetaItems.Add("'gateType'", "'Esb'");
                        }
                    }



                }
                else
                {
                    if (!string.IsNullOrEmpty(item.SecondaryBillSerialNumber))
                        systemMetaItems.Add("'secondaryBillSerialNumber'", $"'{item.SecondaryBillSerialNumber}'");

                    if (!string.IsNullOrEmpty(item.TransactionFirstName))
                        systemMetaItems.Add("'transactionFirstName'", $"'{item.TransactionFirstName}'");


                    if (!string.IsNullOrEmpty(item.TransactionLastName))
                        systemMetaItems.Add("'transactionLastName'", $"'{item.TransactionLastName}'");


                    if (!string.IsNullOrEmpty(item.SrcDepositNumber))
                        systemMetaItems.Add("'srcDepositNumber'", $"'{item.SrcDepositNumber}'");



                    if (!string.IsNullOrEmpty(item.DestDepositNumber))
                        systemMetaItems.Add("'destDepositNumber'", $"'{item.DestDepositNumber}'");



                    if (!string.IsNullOrEmpty(item.SideName))
                        systemMetaItems.Add("'sideName'", $"'{item.SideName}'");



                    if (!string.IsNullOrEmpty(item.SequenceCounter))
                        systemMetaItems.Add("'sequenceCounter'", $"'{item.SequenceCounter}'");


                    if (!string.IsNullOrEmpty(item.RRN))
                        systemMetaItems.Add("'rrn'", $"'{item.RRN}'");


                    if (!string.IsNullOrEmpty(item.AcquireBankId))
                        systemMetaItems.Add("'acquireBankId'", $"'{item.AcquireBankId}'");


                    if (!string.IsNullOrEmpty(item.AcquireBankCode))
                        systemMetaItems.Add("'acquireBankCode'", $"'{item.AcquireBankCode}'");


                    if (!string.IsNullOrEmpty(item.AcquireBankName))
                        systemMetaItems.Add("'acquireBankName'", $"'{item.AcquireBankName}'");


                    if (!string.IsNullOrEmpty(item.GateType))
                        systemMetaItems.Add("'gateType'", $"'{item.GateType}'");

                    else
                        systemMetaItems.Add("'gateType'", "'Esb'");

                }

                var hasDocumentItemExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", out var extraValue);

                if (hasDocumentItemExtraValues && !string.IsNullOrEmpty(extraValue) && item.IsDebtor.ToSafeBool())
                {
                    var documentItemExtraValues = extraValue.Split(",");
                    foreach (var docItem in documentItemExtraValues)
                    {
                        var key = docItem.Split(":").FirstOrDefault();
                        key = $"'{key}'";
                        var value = docItem.Split(":").LastOrDefault();
                        value = $"'{value}'";
                        if (mainSystemMetaItems != null && mainSystemMetaItems.Any())
                        {
                            if (!mainSystemMetaItems.ContainsKey(key))
                                mainSystemMetaItems.Add(key, value);
                        }
                        else
                            mainSystemMetaItems.Add(key, value);

                    }
                }


                var hasDocumentItemExtraValuesDestination = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", out var extraValueDest);

                if (hasDocumentItemExtraValuesDestination && !string.IsNullOrEmpty(extraValueDest) && !item.IsDebtor.ToSafeBool())
                {
                    var documentItemExtraValues = extraValueDest.Split(",");
                    foreach (var docItem in documentItemExtraValues)
                    {
                        var key = docItem.Split(":").FirstOrDefault();
                        key = $"'{key}'";
                        var value = docItem.Split(":").LastOrDefault();
                        value = $"'{value}'";
                        if (mainSystemMetaItems != null && mainSystemMetaItems.Any())
                        {
                            if (!mainSystemMetaItems.ContainsKey(key))
                                mainSystemMetaItems.Add(key, value);
                        }
                        else
                            mainSystemMetaItems.Add(key, value);

                    }
                }

                if (!item.IsDebtor.ToSafeBool() && (item.SystemMetaData == null || !item.SystemMetaData.Any()))
                {
                    var hasDocumentItemSystemMetaDataExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataExtraValues", out var extraValueSystemMetaData);
                    if (hasDocumentItemSystemMetaDataExtraValues && !string.IsNullOrEmpty(extraValueSystemMetaData))
                    {
                        var sourceItem = InputRequestModel.DocumentItem.FirstOrDefault(x => x.IsDebtor == true);
                        if (sourceItem.SystemMetaData != null && sourceItem.SystemMetaData.Any())
                        {
                            var documentItemExtraValues = extraValueSystemMetaData.Split(",");

                            foreach (var docItem in documentItemExtraValues)
                            {
                                if (sourceItem.SystemMetaData.Any(x => x.Key == docItem.Trim()))
                                {
                                    var debtorItem = sourceItem.SystemMetaData.Find(x => x.Key == docItem.Trim());
                                    if (mainSystemMetaItems.ContainsKey($"'{debtorItem.Key}'"))
                                        mainSystemMetaItems[$"'{debtorItem.Key}'"] = $"'{debtorItem.Value}'";
                                    else
                                        mainSystemMetaItems.TryAdd($"'{debtorItem.Key}'", $"'{debtorItem.Value}'");
                                }

                            }
                        }

                    }
                }


                systemMetaData.Append(systemMetaItems.ToJson().Trim('{', '}').Replace("\"", ""));
                systemMetaData.Append(",'Main_Sys_Meta_Data':" + mainSystemMetaItems.ToJson().Replace("\"", ""));


                string userMetaData;
                var userMetaDataList = new Dictionary<string, string>();
                if (item.ItemUserMetaData != null && item.ItemUserMetaData.Any())
                {
                    foreach (var itemUser in item.ItemUserMetaData)
                    {
                        var key = $"'{itemUser.Key}'";
                        var value = $"'{itemUser.Value}'";
                        userMetaDataList.TryAdd(key, value);
                    }
                }




                if (userMetaDataList != null && userMetaDataList.Any())
                    userMetaData = userMetaDataList.ToJson().Replace("\"", "");
                else
                    userMetaData = "";

                documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[{userMetaData}],'systemMetaData':{{{systemMetaData.ToString()}}}}}#");
            }

            return documentItemExtraInfo.ToString().TrimEnd('#');
        }

        private string CheckSourceKeys()
        {
            StringBuilder builder = new();

            var hasDocumentItemExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", out var extraValue);

            var hasMandetory = DispatcherMessage.ApiOptions.TryGetValue("ESB-In-DocumentItem-SystemMetaData-SourceExtraValues-MandetoryKeys", out var sourceKeys);

            if (!hasMandetory)
            {
                return builder.ToString();
            }
            if (!string.IsNullOrEmpty(sourceKeys))
            {
                string[] sourceKeysList = sourceKeys.Split(',');

                foreach (var key in sourceKeysList)
                {
                    int keyIndex = 0;
                    foreach (var item in InputRequestModel.DocumentItem)
                    {
                        bool hasKey = false;

                        if (!item.IsDebtor.ToSafeBool())
                        {
                            keyIndex++;
                            continue;
                        }

                        if (item.SystemMetaData != null && item.SystemMetaData.Any())
                        {
                            var itemFound = item.SystemMetaData.Find(x => x.Key.Trim() == key.Trim());

                            if (itemFound != null && !string.IsNullOrWhiteSpace(itemFound.Value))
                            {
                                keyIndex++;
                                continue;
                            }
                        }

                        if (hasDocumentItemExtraValues && !string.IsNullOrEmpty(extraValue) && item.IsDebtor.ToSafeBool())
                        {
                            var documentItemExtraValues = extraValue.Split(",");

                            foreach (var docItem in documentItemExtraValues)
                            {
                                var inputKey = docItem.Split(":").FirstOrDefault();
                                var inputValue = docItem.Split(":").LastOrDefault();

                                if (inputKey.Trim() == key.Trim() && !string.IsNullOrWhiteSpace(inputValue))
                                {
                                    hasKey = true;
                                    break;
                                }
                            }
                        }

                        if (!hasKey)
                            builder.Append(key).Append('-').Append(keyIndex).Append('#');

                        keyIndex++;
                    }
                }
            }


            return builder.ToString();
        }

        private string CheckDestKeys()
        {
            StringBuilder builder = new();

            var hasDocumentItemExtraValuesDestination = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", out var extraValueDest);
            var hasDocumentItemSystemMetaDataExtraValues = DispatcherMessage.StaticValues.TryGetValue("ESB-In-DocumentItem-SystemMetaDataExtraValues", out var extraValueSystemMetaData);

            var hasMandetory = DispatcherMessage.ApiOptions.TryGetValue("ESB-In-DocumentItem-SystemMetaData-DestExtraValues-MandetoryKeys", out var destKeys);

            if (!hasMandetory)
            {
                return builder.ToString();
            }
            if (!string.IsNullOrEmpty(destKeys))
            {
                string[] destKeysList = destKeys.Split(',');

                foreach (var key in destKeysList)
                {
                    int keyIndex = 0;
                    foreach (var item in InputRequestModel.DocumentItem)
                    {
                        bool hasKey = false;

                        if (item.IsDebtor.ToSafeBool())
                        {
                            keyIndex++;
                            continue;
                        }

                        if (item.SystemMetaData != null && item.SystemMetaData.Any())
                        {
                            var itemFound = item.SystemMetaData.Find(x => x.Key.Trim() == key.Trim());

                            if (itemFound != null && !string.IsNullOrWhiteSpace(itemFound.Value))
                            {
                                keyIndex++;
                                continue;
                            }
                        }

                        if (hasDocumentItemExtraValuesDestination && !string.IsNullOrEmpty(extraValueDest) && !item.IsDebtor.ToSafeBool())
                        {
                            var documentItemExtraValues = extraValueDest.Split(",");
                            foreach (var docItem in documentItemExtraValues)
                            {
                                var inputKey = docItem.Split(":").FirstOrDefault();
                                var inputValue = docItem.Split(":").LastOrDefault();

                                if (inputKey.Trim() == key.Trim() && !string.IsNullOrWhiteSpace(inputValue))
                                {
                                    hasKey = true;
                                    break;
                                }
                            }
                        }

                        if (!hasKey && !item.IsDebtor.ToSafeBool() && (item.SystemMetaData == null || !item.SystemMetaData.Any()))
                        {

                            if (hasDocumentItemSystemMetaDataExtraValues && !string.IsNullOrEmpty(extraValueSystemMetaData))
                            {
                                var sourceItem = InputRequestModel.DocumentItem.FirstOrDefault(x => x.IsDebtor == true);
                                if (sourceItem.SystemMetaData != null && sourceItem.SystemMetaData.Any())
                                {
                                    var documentItemExtraValues = extraValueSystemMetaData.Split(",");

                                    foreach (var docItem in documentItemExtraValues)
                                    {
                                        if (sourceItem.SystemMetaData.Any(x => x.Key.Trim() == docItem.Trim()))
                                        {
                                            var debtorItem = sourceItem.SystemMetaData.Find(x => x.Key == docItem.Trim());

                                            if (debtorItem.Key.Trim() == key.Trim() && !string.IsNullOrWhiteSpace(debtorItem.Value))
                                            {
                                                hasKey = true;
                                                break;
                                            }
                                        }

                                    }
                                }

                            }
                        }

                        if (!hasKey)
                            builder.Append(key).Append('-').Append(keyIndex).Append('#');

                        keyIndex++;
                    }
                }
            }


            return builder.ToString();
        }

        public string CheckExtraInfoRequired()
        {
            string sourceMissedKeys = CheckSourceKeys();
            string destMissedKeys = CheckDestKeys();

            string result = sourceMissedKeys + destMissedKeys;
            return result;
        }
        #endregion
    }
}