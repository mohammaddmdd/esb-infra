using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Infra.Fraud.SelfCall
{
    public class Mediator : IMediator
    {
        private List<string> GetIBans(List<string> input)
        {
            return input.Where(a => !string.IsNullOrWhiteSpace(a)).Where(a => a.ToLower().StartsWith("ir")).Select(a => a.ToCoreHashFormat())?.ToList();
        }
        private List<string> GetDeposits(List<string> input)
        {
            return input.Where(a => !string.IsNullOrWhiteSpace(a)).Where(a => !a.ToLower().StartsWith("ir")).Select(a => a.ToCoreHashFormat())?.ToList();
        }
        private List<string> GetIBan(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && input.ToLower().StartsWith("ir") ? new List<string> { input.ToCoreHashFormat() } : new List<string>();
        }

        private List<string> GetDeposit(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && !input.ToLower().StartsWith("ir") ? new List<string> { input.ToCoreHashFormat() } : new List<string>();
        }

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isSelfTransfer = dispatcherMessage.GetExtraValue<bool>("IsSelfTransfer");
                logger.LogInformation($"IsSelfTransfer: {isSelfTransfer}");

                string podsApiKeys;
                dispatcherMessage.ApiOptions.TryGetValue("PodsApiKeys", out podsApiKeys);
                var replaceSource = false;
                if (!string.IsNullOrWhiteSpace(podsApiKeys) && podsApiKeys.Split(",").Contains(dispatcherMessage.Client.ApiKey))
                    replaceSource = true;

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                var request = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString());
                var reqDic = request.Properties().ToDictionary(x => x.Name, x => x.Value);

                var tid = "";
                string docType;
                if (!reqDic.Keys.Any(a => a.ToLower() == "transactionid"))
                    tid = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                else
                    tid = reqDic.FirstOrDefault(a => a.Key.ToLower() == "transactionid").Value.ToString();

                reqDic["TransactionId"] = tid;
                dispatcherMessage.BodyBytes = reqDic.ToJson().ConvertToBytes();

                var reqWithoutTid = reqDic.Where(a => a.Key.ToLower() != "transactionid").ToDictionary(a => a.Key, a => a.Value);
                reqWithoutTid["TRANSACTIONID"] = tid;

                if (!dispatcherMessage.StaticValues.ContainsKey("ServiceName"))
                {
                    logger.LogWarning("ServiceName not defined in staticValues");
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                List<Fraud> fraudReq = new List<Fraud>();
                var serviceName = dispatcherMessage.StaticValues["ServiceName"];
                switch (serviceName)
                {
                    case "Pol":
                        var pol = reqWithoutTid.ToJson()
                            .JsonDeserialize<PolReq>();

                        fraudReq = new List<Fraud>() {
                        new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"])
                        {
                            TRANSACTIONID = pol.TransactionId,
                            srcAccountNumber = pol.Identifier.ToCoreHashFormat(),
                            TRANSACTIONAMOUNT = pol.Amount,
                            IsDebtor = 1,
                            SourceIBans = GetIBan(pol.Identifier),
                            DestIBans =  GetIBan(pol.DestIBAN),
                            SourceDeposits = GetDeposit(pol.Identifier),
                            DestDeposits =  GetDeposit(pol.DestIBAN),
                            DepositNumberOrIBAN = new List <string>() { pol.Identifier, pol.DestIBAN },
                            TRANSACTIONTYPE = 3,
                            TRANSACTIONTYPENAME = "Pol"
                        }};
                        break;

                    case "Paya":
                        var paya = reqWithoutTid.ToJson()
                            .JsonDeserialize<PayaReq>();

                        if (isSelfTransfer)
                        {
                            if (paya.DetailType.ToSafeInt() != (int)DetailTypeEnum.LMAP)
                            {
                                paya.DetailType = ((int)DetailTypeEnum.LMAP).ToString();
                            }
                        }
                        
                        replaceSource = replaceSource && !string.IsNullOrWhiteSpace(paya.SentToCentralBankIban);
                        if (replaceSource)
                        {
                            logger.LogInformation($"SourceDep Changed. from: {paya.SourceDepNum},to: {paya.SentToCentralBankIban}.");
                            paya.SourceDepNum = paya.SentToCentralBankIban;
                        }


                        replaceSource = replaceSource && !string.IsNullOrWhiteSpace(paya.SentToCentralBankIban);
                        if (replaceSource)
                        {
                            logger.LogInformation($"SourceDep Changed. from: {paya.SourceDepNum},to: {paya.SentToCentralBankIban}.");
                            paya.SourceDepNum = paya.SentToCentralBankIban;
                        }


                        fraudReq = new List<Fraud>() {
                        new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"])
                        {
                            srcAccountNumber = paya.SourceDepNum.ToCoreHashFormat(),
                            SourceIBans = GetIBan(paya.SourceDepNum),
                            DestIBans =  GetIBan(paya.DestinationIban),
                            SourceDeposits = replaceSource? new List<string>(): GetDeposit(paya.SourceDepNum),
                            DestDeposits =  GetDeposit(paya.DestinationIban),
                            TransactionDate = paya.TransactionDate,
                            TRANSACTIONID = paya.TransactionId,
                            TransactionBillNumber = paya.TransactionBillNumber,
                            BranchCode = paya.DestBankCode,
                            TRANSACTIONAMOUNT = paya.Amount,
                            DetailType = paya.DetailType,
                            SrcNationalCode = new List<string>(){ paya.NationalCode.ToCoreHashFormat() },
                            ShahabCode = paya.ShahabCode,
                            SentToCentralBankIban = paya.SentToCentralBankIban,
                            IsFromBox = paya.IsFromBox.ToString(),
                            IsDebtor = 1,
                            DepositNumberOrIBAN = new List<string>() { paya.SourceDepNum, paya.DestinationIban },
                            TRANSACTIONTYPE = 1,
                            TRANSACTIONTYPENAME = "Paya"
                        }};

                        docType = paya.SourceDepNum.GetDocumentType().docType;
                        if (docType.ToLower() != "deposit")
                        {
                            logger.LogWarning($"{docType} not support on fraudService");
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                        break;
                    case "Satna":

                        var satna = reqWithoutTid.ToJson()
                          .JsonDeserialize<SatnaReq>();

                        if (isSelfTransfer)
                        {
                            if (satna.DetailType.ToSafeInt() != (int)DetailTypeEnum.LMAP)
                            {
                                satna.DetailType = ((int)DetailTypeEnum.LMAP).ToString();
                            }
                        }
                        
                        replaceSource = replaceSource && !string.IsNullOrWhiteSpace(satna.SentToCentralBankIban);
                        if (replaceSource)
                        {
                            logger.LogInformation($"SourceDep Changed. from: {satna.SourceDepNum},to: {satna.SentToCentralBankIban}.");
                            satna.SourceDepNum = satna.SentToCentralBankIban;
                        }

                        replaceSource = replaceSource && !string.IsNullOrWhiteSpace(satna.SentToCentralBankIban);
                        if (replaceSource)
                        {
                            logger.LogInformation($"SourceDep Changed. from: {satna.SourceDepNum},to: {satna.SentToCentralBankIban}.");
                            satna.SourceDepNum = satna.SentToCentralBankIban;
                        }

                        fraudReq = new List<Fraud>() {
                        new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"])  {
                            srcAccountNumber = satna.SourceDepNum.ToCoreHashFormat(),
                            TransactionDate = satna.TransactionDate,
                            TRANSACTIONID = satna.TransactionId,
                            TransactionBillNumber = satna.TransactionBillNumber,

                            SourceIBans = GetIBan(satna.SourceDepNum),
                            DestIBans =  GetIBan(string.IsNullOrWhiteSpace(satna.DestinationDepNum)? satna.DestionationDepNum: satna.DestinationDepNum),
                            SourceDeposits = GetDeposit(satna.SourceDepNum),
                            DestDeposits =  GetDeposit(string.IsNullOrWhiteSpace(satna.DestinationDepNum)? satna.DestionationDepNum: satna.DestinationDepNum),

                            BranchCode = satna.DestBankCode,
                            TRANSACTIONAMOUNT = satna.Amount,
                            DetailType = satna.DetailType,
                            SrcNationalCode = new List<string>(){ satna.SenderNationalCode.ToCoreHashFormat() },
                            ShahabCode = satna.SenderShahabCode,
                            SentToCentralBankIban = satna.SentToCentralBankIban,
                            IsFromBox = satna.IsFromBox.ToSafeString(),
                            IsDebtor = 1,
                            DepositNumberOrIBAN = new List<string>(){ satna.SourceDepNum, string.IsNullOrWhiteSpace(satna.DestinationDepNum)? satna.DestionationDepNum:satna.DestinationDepNum },
                            TRANSACTIONTYPE = 2,
                            TRANSACTIONTYPENAME = "Satna"
                        } };

                        docType = satna.SourceDepNum.GetDocumentType().docType;
                        if (docType.ToLower() != "deposit")
                        {
                            logger.LogWarning($"{docType} not support on fraudService");
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }

                        break;
                    case "IssueDoc":
                        var isSpecialIssueDoc = reqDic.Keys.Any(a => a.ToLower() == "documentitem") && reqDic.SingleOrDefault(a => a.Key.ToLower() == "documentitem").Value != null;

                        if (isSpecialIssueDoc)
                        {
                            var specialIssue = reqWithoutTid.ToJson()
                            .JsonDeserialize<SpecialIssueDoc>();

                            replaceSource = replaceSource && specialIssue?.SystemMetaData != null && specialIssue.SystemMetaData.Any(a => a.Key == "TrxSrcProductId") && !string.IsNullOrWhiteSpace(specialIssue.SystemMetaData.FirstOrDefault(a => a.Key == "TrxSrcProductId").Value.ToSafeString());
                            if (replaceSource)
                            {
                                var docItems = specialIssue.DocumentItem.Where(a => a.IsDeptor).ToList();

                                docItems.AddRange(specialIssue.DocumentItem.Where(a => !a.IsDeptor).Select(a => new DocumentItem
                                {
                                    Amount = a.Amount,
                                    IsDeptor = a.IsDeptor,
                                    AccountNumber = specialIssue.SystemMetaData.FirstOrDefault(a => a.Key == "TrxSrcProductId").Value.ToSafeString(),
                                    AcquireBankId = a.AcquireBankId,
                                    BranchCode = a.BranchCode,
                                    IsoCode = a.IsoCode,
                                    ItemSOC = a.ItemSOC,
                                    SequenceCounter = a.SequenceCounter,
                                    RRN = a.RRN,
                                    GateType = a.GateType,
                                    DocumentItemType = a.DocumentItemType,
                                }).ToList());
                                specialIssue.DocumentItem = docItems;
                                logger.LogInformation($"SourceDep Changed.");
                            }


                            var issueItems = specialIssue.DocumentItem
                                 .Select(a => new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"])
                                 {
                                     SourceIBans = GetIBans(specialIssue.DocumentItem.Where(a => a.IsDeptor && !string.IsNullOrWhiteSpace(a.AccountNumber)).Select(a => a.AccountNumber).ToList()),
                                     SourceDeposits = GetDeposits(specialIssue.DocumentItem.Where(a => a.IsDeptor && !string.IsNullOrWhiteSpace(a.AccountNumber)).Select(a => a.AccountNumber).ToList()),
                                     DestIBans = GetIBans(specialIssue.DocumentItem.Where(a => !a.IsDeptor && !string.IsNullOrWhiteSpace(a.AccountNumber)).Select(a => a.AccountNumber).ToList()),
                                     DestDeposits = GetDeposits(specialIssue.DocumentItem.Where(a => !a.IsDeptor && !string.IsNullOrWhiteSpace(a.AccountNumber)).Select(a => a.AccountNumber).ToList()),

                                     TRANSACTIONID = specialIssue.TransactionID,
                                     UserId = specialIssue.PersonnelCode,
                                     TransactionBillNumber = specialIssue.TransferBillNumber,
                                     srcAccountNumber = a.AccountNumber.ToCoreHashFormat(),
                                     DocumentItemType = a.DocumentItemType,
                                     BranchCode = a.BranchCode,
                                     TRANSACTIONAMOUNT = a.Amount,
                                     IsDebtor = a.IsDeptor ? 1 : 0,
                                     TransactionChannel = specialIssue.TransactionChannel,
                                     TerminalCode = specialIssue.TerminalCode,
                                     ItemSOC = a.ItemSOC,
                                     IsoCode = a.IsoCode,
                                     GateType = a.GateType,
                                     SequenceCounter = a.SequenceCounter,
                                     RefrenceNumber = a.RRN,
                                     AcquireBankId = a.AcquireBankId,
                                     DepositNumberOrIBAN = specialIssue.DocumentItem.Where(a => !string.IsNullOrWhiteSpace(a.AccountNumber)).Select(a => a.AccountNumber).ToList(),
                                     TRANSACTIONTYPE = 4,
                                     TRANSACTIONTYPENAME = "Transfer"
                                 })
                                .Where(a => a.IsDebtor == 1 && a.DocumentItemType.ToLower() == "deposit");

                            if (!issueItems.Any())
                            {
                                logger.LogWarning("There is no deposit sended by user");
                                dispatcherMessage.IsPreMediationStep = true;
                                return;
                            }

                            fraudReq = issueItems.ToList();
                        }
                        else
                        {
                            var issueDoc = reqWithoutTid.ToJson().JsonDeserialize<IssueDoc>();
                            if (issueDoc.DocumentItemType.ToLower() != "deposit")
                            {
                                logger.LogWarning("There is no deposit sended by user");
                                dispatcherMessage.IsPreMediationStep = true;
                                return;
                            }

                            replaceSource = replaceSource && issueDoc?.SystemMetaData != null && issueDoc.SystemMetaData.Any(a => a.Key == "TrxSrcProductId") && !string.IsNullOrWhiteSpace(issueDoc.SystemMetaData.FirstOrDefault(a => a.Key == "TrxSrcProductId").Value.ToSafeString());
                            if (replaceSource)
                            {
                                issueDoc.SourceAccount = issueDoc.SystemMetaData.FirstOrDefault(a => a.Key == "TrxSrcProductId").Value;
                                logger.LogInformation($"SourceDep Changed.");
                            }

                            fraudReq = new List<Fraud>() {
                                new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"])
                                {
                                        SourceIBans = GetIBan(issueDoc.SourceAccount),
                                        DestIBans =  GetIBans(issueDoc.Creditors.Select(a=>a.DestinationAccount).ToList()),
                                        SourceDeposits = GetDeposit(issueDoc.SourceAccount),
                                        DestDeposits =  GetDeposits(issueDoc.Creditors.Select(a=>a.DestinationAccount).ToList()),

                                    TRANSACTIONID = issueDoc.TransactionId,
                                    UserId = issueDoc.PersonnelCode,
                                    TransactionBillNumber = issueDoc.TransferBillNumber,
                                    srcAccountNumber = issueDoc.SourceAccount.ToCoreHashFormat(),
                                    DocumentItemType = issueDoc.DocumentItemType,
                                    BranchCode = issueDoc.BranchCode,
                                    TRANSACTIONAMOUNT = issueDoc.SourceAmount.Value,
                                    IsDebtor = 1,
                                    DepositNumberOrIBAN = issueDoc.Creditors.Select(a => a.DestinationAccount).ToList()
                                                         .Union(new List<string>() { issueDoc.SourceAccount }).ToList(),
                                    TRANSACTIONTYPE = 4,
                                    TRANSACTIONTYPENAME = "Transfer"
                                }
                            };
                        }

                        break;
                    default:
                        logger.LogWarning($"Invalid ServiceName. {serviceName}");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                }

                var fraudReqJson = fraudReq.ToJson();

                dispatcherMessage.SetExtraValue("FraudRequest", fraudReqJson);
                dispatcherMessage.SecondaryBodyBytes = fraudReqJson.ConvertToBytes();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                dispatcherMessage.IsPreMediationStep = true;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode != System.Net.HttpStatusCode.RequestTimeout &&
                    dispatcherMessage.StatusCode != System.Net.HttpStatusCode.InternalServerError)
                {
                    var result = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                    if (result.ResultData != null && result.ResultData.Any() && result.ResultData.Any(a => !a.IsSuccess))
                        throw new MediatorException("Fraud has error", result.ResultData.First(a => !a.IsSuccess).RsCode);
                }
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}