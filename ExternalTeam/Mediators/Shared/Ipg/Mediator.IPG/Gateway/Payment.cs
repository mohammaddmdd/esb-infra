using Fanap.IPG.Common;
using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.InfoObject;
using Fanap.IPG.Common.IPGApplication;
using Fanap.IPG.Common.Models;
using Fanap.IPG.Common.Models.Common;
using Fanap.IPG.Common.Models.Payment;
using IPG.CommonLibrary;
using IPG.CommonLibrary.InfoObject;
using IPG.Gateway.SwitchMessages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Account = IPG.CommonLibrary.InfoObject.Account;
using CardOnMobEmail = Fanap.IPG.Common.InfoObject.CardOnMobEmail;
using CCrypto = Fanap.IPG.Common.Cryptography;
using Currency = Fanap.IPG.Common.Currency;
using DateTime = System.DateTime;
using Exception = System.Exception;
using FUtility = Fanap.IPG.Common.CommonUtility;
using Fanap.IPG.Common.JsonObject;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Threading.Tasks;
using Mediator.IPG.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.Shareds;
using Mediator.IPG.Models;

namespace IPG.Gateway
{
    public class Payment
    {
        private readonly ILogger logger;
        private readonly DispatcherMessage dispatcherMessage;
        private readonly IRequestManager requestManager;
        private readonly IBackendCacheService cacheService;
        private readonly UtilityManagments utilityManagments;
        const string DefaultDateTimeFormat = "yyyy/MM/dd HH:mm:ss";

        public Payment(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
            utilityManagments = new UtilityManagments(_dispatcherMessage, _logger, _requestManager, _cacheService);


        }

        //        public ActionResult ThirdPartyPayment(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, decimal amount, int company, string email, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language, string transactionId, string multiPaymentData, string transactionDate, int seqCounter, int destCommandID = 0, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation(string.Format("ThirdPartyPayment function for {0} cardNumber and {1} company  with request of {2} clientIP is started. merchantCode:{3} , terminalCode:{4}, multiPaymentData:{5} , transactionDate:{6} ,seqCounter:{7}, destCommandID:{8}, transactionId:{9}, appName: {10} , cardHolderMobileNo: {11} ", cardnumber.ToCardNumDisplayFormat(), company, clientIP, merchantCode, terminalCode, multiPaymentData, transactionDate, seqCounter, destCommandID, transactionId, appName, cardHolderMobileNo));
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            ThirdPartyPaymentRM responseMessage = null;
        //            ThirdPartyPaymentMessage thirdPartyMessage = null;
        //            try
        //            {
        //                language.Set();

        //                ClientAuth(transactionId);
        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, true, amount, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(language, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message);
        //                    }
        //                }


        //                thirdPartyMessage = new ThirdPartyPaymentMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    Amount = amount,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    Company = company.ToString(),
        //                    MultiPaymentData = multiPaymentData,
        //                    DestCommandID = destCommandID,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                if (Settings.SetSeqNumberTranDateByCaller)
        //                {
        //                    if (!string.IsNullOrEmpty(transactionDate) && seqCounter != 0)
        //                    {
        //                        ValidateCustomTrxDate(transactionDate, language);

        //                        thirdPartyMessage.TransactionDate = Utility.ToFormatedString(Convert.ToDateTime(transactionDate));
        //                        thirdPartyMessage.SeqCounter = seqCounter;
        //                    }
        //                }

        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    thirdPartyMessage.MerchantCode = merchantCode;
        //                    thirdPartyMessage.TerminalCode = terminalCode;
        //                }

        //                responseMessage = (ThirdPartyPaymentRM)MessageManager.Send(thirdPartyMessage);
        //                result.SeqNumber = thirdPartyMessage.SeqCounter;
        //                result.TransDate = thirdPartyMessage.TransactionDate;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(thirdPartyMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (terminal == ModernTerminal.Finix)
        //                    result.RefrenceNumber = thirdPartyMessage.ReferenceNumber;
        //                else
        //                    result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(thirdPartyMessage.ReferenceNumber)) : thirdPartyMessage.ReferenceNumber;



        //                if (responseMessage != null && responseMessage.UnqReferenceNumber != null)
        //                    result.ObjArray = new[] { responseMessage.UnqReferenceNumber };

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(thirdPartyMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)thirdPartyMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(thirdPartyMessage.TransactionDate),
        //                        SeqCounter = thirdPartyMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)thirdPartyMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)thirdPartyMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = thirdPartyMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)thirdPartyMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = terminalCode,
        //                    AppName = thirdPartyMessage.AppName,
        //                    PhoneNumber = thirdPartyMessage.CardHolderMobileNo,
        //                };

        //                transaction.DestCommandID = destCommandID;

        //                Utility.SetTransactionToDB(transaction, transDetail, transactionId);

        //                //if (!string.IsNullOrEmpty(transactionId))
        //                //    db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);


        //                //db.SubmitChanges();

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex,ex.Message);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("company", company);
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("DestCommandID", transaction.DestCommandID);
        //                    ex.Data.SafeAdd("InsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", thirdPartyMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", thirdPartyMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", thirdPartyMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", thirdPartyMessage.ToString());
        //                    ex.Data.SafeAdd("Result", responseMessage?.MainResult ?? MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", amount);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding ThirdPartyPayment Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = thirdPartyMessage.SeqCounter;
        //                    result.TransDate = thirdPartyMessage.TransactionDate;
        //                    result.ResultData = responseMessage.CompanyName;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("ThirdPartyPayment function for " + cardnumber.ToCardNumDisplayFormat() + " cardNumber is finished");
        //            return result;
        //        }

        //        private static int? ExtractOrgCode(string transactionId)
        //        {

        //            int? orgCode;
        //            if (transactionId.ToSafeString().Split('-').Length == 3 || transactionId.ToSafeString().Split('-').Length == 4)
        //                orgCode = transactionId.ToSafeString().Split('-')[0].Replace("C", "").ToSafeInt();
        //            else
        //            {
        //                var index = transactionId.ToSafeString().IndexOf('/');
        //                var count = index == -1 ? 0 : index;
        //                orgCode = string.IsNullOrEmpty(transactionId) ? (int?)null : transactionId.Substring(0, count).ToSafeInt();
        //            }

        //            return orgCode;
        //        }

        //        public ActionResult GetSubAccountList(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, ModernTerminal terminal, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("GetSubAccountList Function is started for cardnumber: {0}, with request of clientIP: {1}, loadCard: {2}, ModernTerminal: {3}, appName:{4}", cardnumber.ToCardNumDisplayFormat(), clientIP, loadCard, terminal, appName));
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            GetSubAccountRM responseMessage = null;
        //            GetSubAccountMessage getSubAccountMessage = null;

        //            try
        //            {
        //                ClientAuth();

        //                if (cardnumber.IsShetabCard()) throw new LocalException("PayOrder from subAccount does not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                getSubAccountMessage = new GetSubAccountMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2.ToString(),
        //                    Pin2 = pin2.ToString(),
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Email = eMail,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName
        //                };
        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    getSubAccountMessage.MerchantCode = merchantCode;
        //                    getSubAccountMessage.TerminalCode = terminalCode;
        //                }
        //                responseMessage = (GetSubAccountRM)MessageManager.Send(getSubAccountMessage);
        //                result.SeqNumber = getSubAccountMessage.SeqCounter;
        //                result.TransDate = getSubAccountMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(getSubAccountMessage.ReferenceNumber)) : getSubAccountMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(getSubAccountMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(getSubAccountMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getSubAccountMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(getSubAccountMessage.TransactionDate),
        //                        SeqCounter = getSubAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)getSubAccountMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getSubAccountMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = getSubAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)getSubAccountMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = terminalCode,
        //                    AppName = getSubAccountMessage.AppName
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);
        //                //CacheManagerTransaction.Clear(transaction.ReferenceNumber, transaction.TransactionDate);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "GetSuBAccount Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", (getSubAccountMessage != null) ? getSubAccountMessage.ReferenceNumber : 0);
        //                    ex.Data.SafeAdd("TransactionDate", (getSubAccountMessage != null) ? getSubAccountMessage.TransactionDate : "");
        //                    ex.Data.SafeAdd("SeqCounter", (getSubAccountMessage != null) ? getSubAccountMessage.SeqCounter : 0);
        //                    ex.Data.SafeAdd("Data", (getSubAccountMessage != null) ? getSubAccountMessage.ToString() : "");
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding GetSuBAccount Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = getSubAccountMessage.SeqCounter;
        //                    result.TransDate = getSubAccountMessage.TransactionDate;
        //                    //result.RefrenceNumber = getSubAccountMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //                List<SubAccount> accList = responseMessage.SubAccounts;
        //                result.ObjArray = accList.ToArray();
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("GetSubAccount Function is finished");
        //            return result;

        //        }

        //        public ActionResult IssueGiftCard(int clientMerchID, int clientTermID, string track2, string pinBlock, decimal amount, int count, long kioskOrgId, int branchCode, string textOnCardCode, string textOnCard, string publicKey, string clientIP, ModernTerminal terminal, string transactionId = "")
        //        {
        //            logger.LogInformation(string.Format("Try to issue giftcard, merchID {0}, termID {1},organizationID {2},branchCode {3},textOnCardCode {4}", clientMerchID, clientTermID, kioskOrgId, branchCode, textOnCardCode));
        //            ActionResult result = new ActionResult();
        //            ActionResult udBillResult = new ActionResult(), getCardResult = new ActionResult(), reverseResult;
        //            bool checkShetabGiftCard = Settings.CheckShetabGiftCard;
        //            decimal amountPlusComission = 0;
        //            long cmsrefNum = 0;
        //            GiftCardOrder cardOrder = null;
        //            string cardNumber = "";
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            Transaction transaction = null;
        //            try
        //            {
        //                ClientAuth(transactionId);

        //                if (count > Settings.GiftCardMaxCount) throw new LocalException("cardCount larger than giftCardMaxCount", Messages.NotAllowedChargCardCount, MessageResult.InternalError, "methodName", MethodBase.GetCurrentMethod().Name);
        //                if (amount > Settings.GiftCardMaxAmount) throw new LocalException("cardAmount larger than giftCardMaxAmount", Messages.InvalidCyberCardAmount, MessageResult.InvalidAmount, "methodName", MethodBase.GetCurrentMethod().Name);

        //                cardNumber = track2.ToSafeString().Split('=')[0];
        //                string[] validCard = Settings.GiftCardIssueValidCards.ToSafeString().Split(',');
        //                if (!validCard.Contains(cardNumber[6].ToString())) throw new LocalException("Invalid src card to issue giftCard", Messages.ServiceNotAllowedOnCard, "cardNumber", cardNumber.ToCardNumDisplayFormat());

        //                ActionResult getOrgList = MBService.GetKioskOrganization();
        //                if (!getOrgList.IsSuccess) throw new LocalException("GetKioskOrganization result was not successfull", getOrgList.Message);
        //                if (!CheckKioskOrganization((KioskOrganizationObj[])getOrgList.ObjArray, kioskOrgId)) throw new LocalException("KioskOrganization is not valid", Messages.KioskDoseNotExists, "kioskOrgID", kioskOrgId.ToSafeString());


        //                if (!Utility.CheckTranck2(track2)) throw new LocalException("Invalid Track2", Messages.NotApproval);

        //                if (checkShetabGiftCard && cardNumber.IsShetabCard()) throw new LocalException("shetab Card not allowed", Messages.ServiceNotAllowedOnCard);

        //                if (Settings.EnableGiftCardComission /*&& cardNumber.IsShetabCard()*/)
        //                    amountPlusComission = (amount + Settings.GiftCardComission) * count;
        //                else
        //                    amountPlusComission = amount * count;

        //                string billId = Utility.GetBillId(Settings.GiftCardUdBillCompany, Settings.UdBillKind.ToString());
        //                string paymentId = Utility.GetPaymentId(amountPlusComission.ToString(), billId);

        //                udBillResult = UndefinedBillPayment(clientMerchID, clientTermID, billId, paymentId, amountPlusComission, track2, pinBlock, string.Empty,
        //                                                    string.Empty, string.Empty, 0, 0, 0, string.Empty, string.Empty,
        //                                                    clientIP, 0, terminal, transactionId);

        //                result.RefrenceNumber = udBillResult.RefrenceNumber;
        //                result.SeqNumber = udBillResult.SeqNumber;
        //                result.TransDate = udBillResult.TransDate;
        //                if (!udBillResult.IsSuccess) throw new LocalException("UDBillResult was not successfull", udBillResult.Message, udBillResult.Result, "merchantcode", clientMerchID);
        //                cmsrefNum = CacheManagerGiftCardNumber.Next();//Utility.GetNextGiftCardRefrenceNum();//Redis Change
        //                getCardResult = MBService.IssueGiftCard(kioskOrgId, branchCode, clientTermID, cardNumber, amount, count, cmsrefNum, Convert.ToDateTime(udBillResult.TransDate), textOnCard, textOnCardCode, publicKey);

        //                transaction = db.Transactions.FirstOrDefault(a =>
        //                    a.TransactionDate == Convert.ToDateTime(udBillResult.TransDate) &&
        //                    a.UnqReferenceNumber == udBillResult.RefrenceNumber.ToString());

        //                if (transaction == null)
        //                {
        //                    logger.LogInformation("Try to find transaction with ReferenceNumber");
        //                    transaction = db.Transactions.FirstOrDefault(a =>
        //                        a.TransactionDate == Convert.ToDateTime(udBillResult.TransDate) &&
        //                        a.ReferenceNumber == udBillResult.RefrenceNumber);
        //                }

        //                if (transaction == null)
        //                    logger.LogError($"Transaction not found. TransDate: {udBillResult.TransDate}, RefrenceNumber: {udBillResult.RefrenceNumber}.");

        //                cardOrder = new GiftCardOrder
        //                {
        //                    TransactionDate = Convert.ToDateTime(udBillResult.TransDate),
        //                    ReferenceNumber = transaction.ReferenceNumber,
        //                    Count = count,
        //                    Comission = Settings.EnableGiftCardComission ? Settings.GiftCardComission : 0,
        //                    IsSettle = false,
        //                    BranchCode = branchCode,
        //                    TextOnCard = (textOnCardCode != null) ? textOnCardCode.ToString() : textOnCard,
        //                    MerchID = clientMerchID,
        //                    TermID = clientTermID,
        //                    OrganizationCode = (int)kioskOrgId,
        //                    Amount = amount,
        //                    CmsIssueRefNum = (int)cmsrefNum
        //                };

        //                result.ResultData = amount + "#" + Settings.GiftCardComission;

        //                if (getCardResult.IsSuccess && getCardResult.ObjArray != null)
        //                {
        //                    GiftCardObj[] giftCardList = (GiftCardObj[])getCardResult.ObjArray;
        //                    cardOrder.OrderState = (int)GiftCardOrderState.Success;
        //                    GiftCard giftCard;
        //                    foreach (GiftCardObj card in giftCardList)
        //                    {
        //                        giftCard = new GiftCard
        //                        {
        //                            TransactionDate = Convert.ToDateTime(udBillResult.TransDate),
        //                            ReferenceNumber = transaction.ReferenceNumber,
        //                            CardNumber = card.CardPAN,
        //                            Track1 = card.Track1,//encrypted with merchant publicKey
        //                            Track2 = card.Track2,//encrypted with merchant publicKey
        //                            Track3 = card.Track3,//encrypted with merchant publicKey
        //                            Pin1 = card.Pin1,//encrypted with merchant publicKey
        //                            Cvv2 = Cryptography.AesEncrypt(card.Cvv2),
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate)
        //                        };
        //                        db.GiftCards.InsertOnSubmit(giftCard);
        //                    }


        //                    result.IsSuccess = true;
        //                    result.ObjArray = giftCardList;
        //                }
        //                else
        //                {
        //                    cardOrder.OrderState = (int)GiftCardOrderState.UnSuccess;
        //                    reverseResult = SendReverse(transaction.ReferenceNumber, udBillResult.SeqNumber,
        //                                                Convert.ToDateTime(udBillResult.TransDate), cardNumber, terminal,
        //                                                (int)MessageCode.BillPayment, clientMerchID, clientTermID, clientIP, amountPlusComission, 0, track2, 0);
        //                    if (!reverseResult.IsSuccess)
        //                    {
        //                        logger.LogError(string.Format("IssueGiftCard==>Reverse UD Bill was not successfull for {0} merchantcode and {1} referencenumber", clientMerchID, udBillResult.RefrenceNumber));
        //                        logger.LogInformation("inserting transaction for reverse job");
        //                        JobManager.AddToReverseTransactionJob(transaction.ReferenceNumber, Convert.ToDateTime(udBillResult.TransDate));
        //                    }

        //                    result.IsSuccess = false;
        //                    result.Message = getCardResult.Message;
        //                }
        //                db.GiftCardOrders.InsertOnSubmit(cardOrder);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "IssueGiftCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("MTerminal", terminal);
        //                ex.Data.SafeAdd("merchantcode", clientMerchID);
        //                ex.Data.SafeAdd("terminalCode", clientTermID);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("count", count);
        //                ex.Data.SafeAdd("kioskOrgID", kioskOrgId);
        //                ex.Data.SafeAdd("brancheID", branchCode);
        //                ex.Data.SafeAdd("textOnCardCode", textOnCardCode);
        //                logger.LogError(ex, "IssueGiftCard");
        //                try
        //                {
        //                    ActionResult cancelIssueCardResult = null;
        //                    if (getCardResult.IsSuccess && getCardResult.ObjArray != null)
        //                    {
        //                        logger.LogInformation(string.Format("On exception==>Not inserted giftCard, merchantID:{0}", clientMerchID));
        //                        GiftCardObj[] giftCardList = (GiftCardObj[])getCardResult.ObjArray;

        //                        foreach (GiftCardObj card in giftCardList)
        //                            logger.LogInformation($"GiftCard Details: CardPan:{card.CardPAN.ToCardNumDisplayFormat()}");

        //                        #region commented
        //                        //long cmsCancelIssueRefNum =Utility.GetNextGiftCardRefrenceNum();
        //                        //cancelIssueCardResult = MBService.CancelIssueGiftCard(kioskOrgId, branchCode, clientTermID,amount, count,cmsCancelIssueRefNum,DateTime.Now, cmsrefNum,Convert.ToDateTime(udBillResult.TransDate));

        //                        //GiftCardOrder thisOrder = db.GiftCardOrders.Where(c => c.TransactionDate == Convert.ToDateTime(udBillResult.TransDate) && c.ReferenceNumber == udBillResult.RefrenceNumber).FirstOrDefault();

        //                        //if (cancelIssueCardResult.IsSuccess)
        //                        //{
        //                        //    reverseResult = SendReverse(udBillResult.RefrenceNumber, udBillResult.SeqNumber, Convert.ToDateTime(udBillResult.TransDate), string.Empty, terminal, (int)MessageCode.BillPayment, clientMerchID, clientTermID, clientIP, realAmount, 0, track2);
        //                        //    if (reverseResult.IsSuccess)
        //                        //        logger.LogInformation(string.Format("UdBillPayment for giftCard successfully reversed , cmsRefNum:{0}", cmsCancelIssueRefNum));                                                              
        //                        //    else
        //                        //        logger.LogError(string.Format("On Error ==> IssueGiftCard function, Reverse was not successfull refrencenumber: {0}", udBillResult.RefrenceNumber));

        //                        //    result.RefrenceNumber = reverseResult.RefrenceNumber;
        //                        //    result.SeqNumber = reverseResult.SeqNumber;
        //                        //    result.TransDate = reverseResult.TransDate;

        //                        //    if (thisOrder != null) //inserted order need to update
        //                        //    {
        //                        //        thisOrder.OrderState = (int)GiftCardOrderState.Reversed;
        //                        //        thisOrder.CmsCancelIssueRefNum = (int)cmsCancelIssueRefNum;
        //                        //        logger.LogInformation(string.Format("inserted giftCardOrder trying to updated, cmsRefNum:{0}",cmsCancelIssueRefNum));
        //                        //    }
        //                        //    else
        //                        //    {
        //                        //        //not inserted order
        //                        //        if (cardOrder != null)
        //                        //        {
        //                        //            cardOrder.OrderState = (int) GiftCardOrderState.Reversed;
        //                        //            cardOrder.CmsCancelIssueRefNum = (int) cmsCancelIssueRefNum;
        //                        //            db.GiftCardOrders.InsertOnSubmit(cardOrder);
        //                        //            logger.LogInformation(string.Format("not inserted giftCardOrder trying to insert, cmsRefNum:{0}",cmsCancelIssueRefNum));
        //                        //        }
        //                        //    }

        //                        //}
        //                        //else
        //                        //{
        //                        //    logger.LogError(string.Format("On Error ==> CancelIssueGiftCard result is:{0} and the message is:{1},cmsrefrencenumber:{2}",cancelIssueCardResult.IsSuccess, cancelIssueCardResult.Message, cmsCancelIssueRefNum));
        //                        //    if(thisOrder!=null)
        //                        //        thisOrder.CmsCancelIssueRefNum = (int)cmsCancelIssueRefNum;
        //                        //    else
        //                        //    {
        //                        //        if (cardOrder != null)
        //                        //        {
        //                        //            cardOrder.CmsCancelIssueRefNum = (int) cmsCancelIssueRefNum;
        //                        //            db.GiftCardOrders.InsertOnSubmit(cardOrder);
        //                        //        }
        //                        //    }
        //                        //}
        //                        //db.SubmitChanges();
        //                        #endregion
        //                        result.IsSuccess = true;
        //                        result.ObjArray = giftCardList;
        //                    }
        //                    else if (udBillResult.IsSuccess)
        //                    {
        //                        reverseResult = SendReverse(transaction.ReferenceNumber, udBillResult.SeqNumber, Convert.ToDateTime(udBillResult.TransDate), cardNumber, terminal, (int)MessageCode.BillPayment, clientMerchID, clientTermID, clientIP, amountPlusComission, 0, track2, 0);
        //                        if (reverseResult.IsSuccess)
        //                            logger.LogInformation(string.Format("UdBillPayment for giftCard successfully reversed. refrencenumber:{0}", reverseResult.RefrenceNumber));
        //                        else
        //                        {
        //                            logger.LogError(string.Format("On Error ==> IssueGiftCard function, Reverse was not successfull refrencenumber: {0}", transaction.ReferenceNumber));
        //                            JobManager.AddToReverseTransactionJob(transaction.ReferenceNumber, Convert.ToDateTime(udBillResult.TransDate));
        //                        }

        //                        result.RefrenceNumber = reverseResult.RefrenceNumber;
        //                        result.SeqNumber = reverseResult.SeqNumber;
        //                        result.TransDate = reverseResult.TransDate;
        //                        result.IsSuccess = false;
        //                        result.Message = MessageText.UNKNOWN_ERROR;
        //                    }
        //                }
        //                catch (Exception exc)
        //                {
        //                    logger.LogError(exc, "IssueGiftCard result Function => Error in cancelIssueCyberCard or doRefund");
        //                }
        //            }
        //            logger.LogInformation("IssueGiftCard function is finished");
        //            return result;
        //        }

        //        public ActionResult CancelIssueGiftcard(int merchantID, int terminalID, long orgRefrenceNumber, string orgTransDate, string track2, string clientIP, ModernTerminal terminal)
        //        {
        //            logger.LogInformation(string.Format("Try to CancelIssueGiftcard, merchID {0}, termID {1},refrenceNumber {2},transactionDate {3}", merchantID, terminalID, orgRefrenceNumber, orgTransDate));
        //            ActionResult result = new ActionResult();
        //            ActionResult reverseResult = new ActionResult(), cancelCardResult = new ActionResult();
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                Transaction transaction = db.Transactions.FirstOrDefault(trans => trans.TransactionDate == Convert.ToDateTime(orgTransDate) && trans.UnqReferenceNumber == orgRefrenceNumber.ToString());

        //                if (transaction == null)
        //                {
        //                    logger.LogInformation("Try to find transaction with ReferenceNumber.");
        //                    transaction = db.Transactions.FirstOrDefault(trans =>
        //                        trans.TransactionDate == Convert.ToDateTime(orgTransDate) &&
        //                        trans.ReferenceNumber == orgRefrenceNumber);
        //                }

        //                if (transaction == null) throw new LocalException("transaction not found", MessageText.INVALID_TRANSACTION, "refrenceNumber", orgRefrenceNumber, "transactionDate", orgTransDate);

        //                GiftCardOrder order = db.GiftCardOrders.FirstOrDefault(c => c.ReferenceNumber == transaction.ReferenceNumber && c.TransactionDate == Convert.ToDateTime(orgTransDate));
        //                if (order == null) throw new LocalException("GiftCardOrder not found", MessageText.INVALID_TRANSACTION, "refrenceNumber", orgRefrenceNumber, "transactionDate", orgTransDate);

        //                if (DateTime.Now.Subtract(order.TransactionDate.Date).Days > 0)
        //                    throw new LocalException("can not reverse transaction, invalid day", MessageText.REFUND_NOT_ALLOWED, "refrenceNumber", orgRefrenceNumber, "transactionDate", orgTransDate);

        //                long cmsCancelIssueRefNum = CacheManagerGiftCardNumber.Next();//Utility.GetNextGiftCardRefrenceNum();//Redis Change
        //                ActionResult cancelIssueCardResult = MBService.CancelIssueGiftCard(order.OrganizationCode, order.BranchCode,
        //                                                                                                    order.TermID, order.Amount, order.Count,
        //                                                                                                    cmsCancelIssueRefNum,
        //                                                                                                    DateTime.Now, order.CmsIssueRefNum,
        //                                                                                                    Convert.ToDateTime(orgTransDate));
        //                if (!cancelIssueCardResult.IsSuccess)
        //                {
        //                    logger.LogInformation($"cancelIssueCardResult was not successfull. try to insert transaction into reverseJobInfo");
        //                    JobManager.AddToCancelIssueGiftCardJob(order.OrganizationCode, order.BranchCode, order.TermID, order.Amount, order.Count, order.CmsIssueRefNum, Convert.ToDateTime(orgTransDate));
        //                }
        //                //throw new LocalException("CancelIssueGiftCard was not successfull", cancelIssueCardResult.Message, "refrenceNumber", orgRefrenceNumber);

        //                order.CmsCancelIssueRefNum = (int)cmsCancelIssueRefNum;
        //                order.OrderState = (int)GiftCardOrderState.Reversed;

        //                decimal realAmount = (order.Amount + Settings.GiftCardComission) * order.Count;
        //                reverseResult = SendReverse(transaction.ReferenceNumber, transaction.SeqCounter, Convert.ToDateTime(orgTransDate), transaction.CardNumber, terminal, (int)MessageCode.BillPayment, merchantID, terminalID, clientIP, realAmount, 0, track2, 0);
        //                if (!reverseResult.IsSuccess)
        //                {
        //                    result.Message = reverseResult.Message;
        //                    logger.LogError(string.Format("!!!!!!  Reverse was not successfull why ???!!, refrencenumber: {0},cmsrefnum: {1}", orgRefrenceNumber, order.CmsIssueRefNum));
        //                    logger.LogInformation("inserting transaction for reverse");
        //                    JobManager.AddToReverseTransactionJob(transaction.ReferenceNumber, Convert.ToDateTime(orgTransDate));
        //                }
        //                db.SubmitChanges();

        //                var giftCard = order.GiftCards.FirstOrDefault();
        //                if (giftCard != null)
        //                    UserManager.InsertLog(ActivityType.CancelIssueGiftCard, clientIP, string.Empty, giftCard.CardNumber, cancelIssueCardResult.IsSuccess, cancelIssueCardResult.Message, terminal, string.Format("{0}#{1}#{2}#{3}", reverseResult.IsSuccess, cmsCancelIssueRefNum, orgRefrenceNumber, orgTransDate));

        //                result.RefrenceNumber = reverseResult.RefrenceNumber;
        //                result.SeqNumber = reverseResult.SeqNumber;
        //                result.TransDate = reverseResult.TransDate;
        //                result.IsSuccess = true;

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "CancelIssueGiftcard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("MTerminal", terminal);
        //                ex.Data.SafeAdd("merchantcode", merchantID);
        //                ex.Data.SafeAdd("refrenceNumber", orgRefrenceNumber);
        //                ex.Data.SafeAdd("transactionDate", orgTransDate);
        //                logger.LogInformation(string.Format("OnException==> cancelIssueCardresult is:{0},reverseResult is:{1}", cancelCardResult.IsSuccess, reverseResult.IsSuccess));
        //                logger.LogError(ex, "CancelIssueGiftcard");
        //            }
        //            logger.LogInformation("CancelIssueGiftcard function is finished");
        //            return result;
        //        }

        //        public ActionResult CancelIssueGiftcardByOnlyTransactionId(string transactionId)
        //        {
        //            logger.LogInformation(string.Format("Try to CancelIssueGiftcardByTransactionId,transactionId {0}", transactionId));
        //            ActionResult result = new ActionResult();
        //            ActionResult reverseResult = new ActionResult(), cancelCardResult = new ActionResult();
        //            try
        //            {
        //                ClientAuth(transactionId);

        //                Utility.ValidateTransactionIdFormat(transactionId);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                Transaction transaction = db.Transactions.FirstOrDefault(x => x.TransactionId == transactionId);
        //                var terminalType = (ModernTerminal)transaction.MTerminalTyp;
        //                GiftCardOrder giftCardOrder = db.GiftCardOrders.FirstOrDefault(x => x.ReferenceNumber == transaction.ReferenceNumber && x.TransactionDate == transaction.TransactionDate);
        //                result = CancelIssueGiftcardByTransactionId(giftCardOrder.MerchID, (int)transaction.TermID, transactionId, transaction.ClientIP, terminalType);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "CancelIssueGiftcardByTransactionId");
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex, "CancelIssueGiftcardByTransactionId");
        //            }
        //            logger.LogInformation("CancelIssueGiftcardByTransactionId function finished");
        //            return result;
        //        }

        //        public ActionResult CancelIssueGiftcardByTransactionId(int merchantID, int terminalID, string transactionId, string clientIP, ModernTerminal terminal)
        //        {
        //            logger.LogInformation(string.Format("Try to CancelIssueGiftcardByTransactionId, merchID {0}, termID {1},transactionId {2}", merchantID, terminalID, transactionId));
        //            ActionResult result = new ActionResult();
        //            ActionResult reverseResult = new ActionResult(), cancelCardResult = new ActionResult();
        //            try
        //            {
        //                ClientAuth(transactionId);

        //                Utility.ValidateTransactionIdFormat(transactionId);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                TransactionId tid = db.TransactionIds.FirstOrDefault(a => a.TranId == transactionId);
        //                if (tid == null) throw new LocalException("TransactionId not found", MessageText.TRANSACTION_ID_NOT_FOUND, "transactionId", transactionId);

        //                Transaction transaction = db.Transactions.FirstOrDefault(trans => trans.TransactionId == transactionId);
        //                if (transaction == null) throw new LocalException("transaction not found", MessageText.INVALID_TRANSACTION, "transactionId", transactionId);

        //                result = CancelIssueGiftcard(merchantID, terminalID, transaction.ReferenceNumber, transaction.TransactionDate.ToString(), "", clientIP, terminal);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "CancelIssueGiftcardByTransactionId");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("MTerminal", terminal);
        //                ex.Data.SafeAdd("merchantcode", merchantID);
        //                logger.LogInformation(string.Format("OnException==> cancelIssueCardresult is:{0},reverseResult is:{1}", cancelCardResult.IsSuccess, reverseResult.IsSuccess));
        //                logger.LogError(ex, "CancelIssueGiftcardByTransactionId");
        //            }
        //            logger.LogInformation("CancelIssueGiftcardByTransactionId function finished");
        //            return result;
        //        }

        //        private bool CheckKioskOrganization(KioskOrganizationObj[] kioskOrgList, long currentKioskOrg)
        //        {
        //            foreach (KioskOrganizationObj kioskOrg in kioskOrgList)
        //            {
        //                if (kioskOrg.OrganizationCode == currentKioskOrg)
        //                    return true;
        //            }
        //            return false;
        //        }

        //        public ActionResult BlockCard(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, string clientIP, ModernTerminal mTerminal)
        //        {
        //            return BlockCardByLanguage(cardNumber, pin2, cvv2, expireMonth, expireYear, loadCard, clientIP, mTerminal, UiLanguages.Fa);
        //        }

        //        public ActionResult BlockCardByLanguage(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, string clientIP, ModernTerminal mTerminal, UiLanguages language)
        //        {
        //            ActionResult cardAuthenticateResult;
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("Try to block . cardnumber :{0} , clientIP : {1}, ModernTerminal: {2}", cardNumber.ToCardNumDisplayFormat(), clientIP, mTerminal));
        //            try
        //            {
        //                ClientAuth();

        //                if (cardNumber.IsShetabCard()) throw new LocalException("Can not block shetab card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, language), MessageResult.ServiceNotAllowedOnCard, "cardnumber", cardNumber.ToCardNumDisplayFormat());
        //                cardAuthenticateResult = CardAuthenticateByLanguage(cardNumber, pin2, cvv2, expireMonth, expireYear, loadCard, "", clientIP, mTerminal, language);
        //                if (!cardAuthenticateResult.IsSuccess) throw new LocalException("card authenticate was not successfull", cardAuthenticateResult.Message, cardAuthenticateResult.Result, "CardNumber", cardNumber.ToCardNumDisplayFormat());

        //                result = MBService.BlockCard(cardNumber);
        //                var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                var username = (user == null ? null : user.Username);
        //                UserManager.InsertLog(ActivityType.BlockCard, clientIP, username, cardNumber, result.IsSuccess, result.Message, mTerminal, null);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "BlockCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("Cardnumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("MTerminal", mTerminal);
        //                logger.LogError(ex, "BlockCard");
        //            }
        //            logger.LogInformation(string.Format("Block function is finished. Cardnumber :{0}, clientIP : {1}, ModernTerminal: {2}", cardNumber.ToCardNumDisplayFormat(), clientIP, mTerminal));
        //            return result;
        //        }

        //        public ActionResult CardAuthenticate(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, string eMail, string clientIP, ModernTerminal terminal)
        //        {
        //            return CardAuthenticateByLanguage(cardNumber, pin2, cvv2, expireMonth, expireYear, loadCard, eMail, clientIP, terminal, UiLanguages.Fa);
        //        }

        //        public ActionResult CardAuthenticateByLanguage(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, string eMail, string clientIP, ModernTerminal terminal, UiLanguages language)
        //        {
        //            ActionResult result;
        //            try
        //            {
        //                if (Settings.HasAuthorizeCardOnShetab7)
        //                {
        //                    result = DoCardAuthorize(cardNumber, pin2, cvv2, expireYear, expireMonth, eMail, clientIP, terminal, "");
        //                }
        //                else
        //                {
        //                    ClientAuth();
        //                    if (terminal == ModernTerminal.Telephone || !cardNumber.IsShetabCard())
        //                        result = GetBalanceByLanguage(cardNumber, pin2, cvv2, expireMonth, expireYear, eMail, clientIP, loadCard, terminal, language);
        //                    else
        //                    {
        //                        decimal amount = Settings.CardAuthenticatePayAmount;
        //                        result = TransferToAccountByLanguage(cardNumber, pin2, cvv2, expireMonth, expireYear, loadCard, PayForOperation.CardAuthenticate, amount, 0, ModernTerminal.Internal, clientIP, language);
        //                    }
        //                }

        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage, Result = ex.ResultCode };
        //                logger.LogWarning(ex, "CardAuthenticate");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), Result = MessageResult.InternalError };
        //                ex.Data.SafeAdd("cardnumebr", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("terminal", terminal);
        //                logger.LogError(ex, "CardAuthenticate");
        //            }
        //            return result;
        //        }

        //        public ActionResult PinChange(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, PinType pinType, string oldPin, string newPin, string email, string clientIP, ulong loadCard, ModernTerminal terminal, string cardHolderMobileNo = null)
        //        {
        //            return PinChangeByLanguage(cardnumber, pin2, cvv2, expireMonth, expireYear, pinType, oldPin, newPin, email, clientIP, loadCard, terminal, UiLanguages.Fa, cardHolderMobileNo: cardHolderMobileNo);
        //        }

        //        public ActionResult PinChangeByLanguage(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, PinType pinType, string oldPin, string newPin, string email, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("Pin Change Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber with request of" + clientIP + "is started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            PINChangeMessage pinChangeMessage = null;
        //            PINChangeRM responseMessage = null;
        //            try
        //            {
        //                language.Set();

        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }
        //                pinChangeMessage = new PINChangeMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    PinType = pinType,
        //                    OldPin = (pinType == PinType.Pin2) ? pin2 : oldPin.ToString(),
        //                    NewPin = newPin,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                responseMessage = (PINChangeRM)MessageManager.Send(pinChangeMessage);
        //                result.SeqNumber = pinChangeMessage.SeqCounter;
        //                result.TransDate = pinChangeMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(pinChangeMessage.ReferenceNumber)) : pinChangeMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(pinChangeMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(pinChangeMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)pinChangeMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(pinChangeMessage.TransactionDate),
        //                        SeqCounter = pinChangeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)pinChangeMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)pinChangeMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = pinChangeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)pinChangeMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = pinChangeMessage.MerchantCode,
        //                    TerminalCode = pinChangeMessage.TerminalCode,
        //                    AppName = pinChangeMessage.AppName,
        //                    PhoneNumber = pinChangeMessage.CardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();

        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex, "PinChange Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", pinChangeMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", pinChangeMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", pinChangeMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", pinChangeMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding PinChang Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    //responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = pinChangeMessage.SeqCounter;
        //                    result.TransDate = pinChangeMessage.TransactionDate;
        //                    //result.RefrenceNumber = pinChangeMessage.ReferenceNumber;

        //                    var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                    var username = (user == null ? null : user.Username);
        //                    UserManager.InsertLog(pinType == PinType.Pin1 ? ActivityType.ChangeCardPin1 : ActivityType.ChangeCardPin2, clientIP, username, cardnumber, result.IsSuccess, result.Message, terminal, null);
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);
        //            logger.LogInformation("Pin Change Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber is finished");
        //            return result;
        //        }

        //        public ActionResult Pin1ChangeWithPhysicalCard(string trk2, string pin1, string newPin, string email, string clientIP, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("Pin1ChangeWithPhysicalCard Function with request of" + clientIP + "is started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            Pin1ChangeWithPhysicalCardMessage pinChangeMessage = null;
        //            Pin1ChangeWithPhysicalCardRM responseMessage = null;
        //            string cardnumber = string.Empty;
        //            try
        //            {
        //                language.Set();

        //                ClientAuth();

        //                if (string.IsNullOrEmpty(trk2) || string.IsNullOrEmpty(pin1) || string.IsNullOrEmpty(newPin))
        //                    throw new LocalException("Wrong Inputs ", Messages.WrongInputParameters);

        //                if (!Utility.CheckTranck2(trk2))
        //                    throw new LocalException("Invalid track2 ", Messages.NotApproval);
        //                cardnumber = trk2.ToSafeString().Split('=')[0];


        //                pinChangeMessage = new Pin1ChangeWithPhysicalCardMessage
        //                {
        //                    Track2 = trk2,
        //                    PinBlock = pin1,
        //                    NewPin = newPin,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo,

        //                };
        //                responseMessage = (Pin1ChangeWithPhysicalCardRM)MessageManager.Send(pinChangeMessage);
        //                result.SeqNumber = pinChangeMessage.SeqCounter;
        //                result.TransDate = pinChangeMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(pinChangeMessage.ReferenceNumber)) : pinChangeMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(pinChangeMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(pinChangeMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)pinChangeMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(pinChangeMessage.TransactionDate),
        //                        SeqCounter = pinChangeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)pinChangeMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)pinChangeMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = pinChangeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)pinChangeMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = pinChangeMessage.MerchantCode,
        //                    TerminalCode = pinChangeMessage.TerminalCode,
        //                    AppName = pinChangeMessage.AppName,
        //                    PhoneNumber = pinChangeMessage.CardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();

        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex, "Pin1ChangeWithPhysicalCard Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", pinChangeMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", pinChangeMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", pinChangeMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", pinChangeMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Pin1ChangeWithPhysicalCard Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    //responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = pinChangeMessage.SeqCounter;
        //                    result.TransDate = pinChangeMessage.TransactionDate;
        //                    //result.RefrenceNumber = pinChangeMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);
        //            logger.LogInformation("Pin1ChangeWithPhysicalCard Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber is finished");
        //            return result;
        //        }

        //        public ActionResult DeactivatePin2(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("DeactivatePin2 Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber with request of" + clientIP + " started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;

        //            DeactivatePin2Message deactivatePin2Message = null;
        //            DeactivatePin2RM responseMessage = null;
        //            try
        //            {
        //                language.Set();
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                deactivatePin2Message = new DeactivatePin2Message()
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                responseMessage = (DeactivatePin2RM)MessageManager.Send(deactivatePin2Message);
        //                result.SeqNumber = deactivatePin2Message.SeqCounter;
        //                result.TransDate = deactivatePin2Message.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(deactivatePin2Message.ReferenceNumber)) : deactivatePin2Message.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(deactivatePin2Message.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(deactivatePin2Message.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)deactivatePin2Message.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(deactivatePin2Message.TransactionDate),
        //                        SeqCounter = deactivatePin2Message.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)deactivatePin2Message.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)deactivatePin2Message.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = deactivatePin2Message.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)deactivatePin2Message.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = Settings.MyMerchantID,
        //                    TerminalCode = Settings.TerminalCode,
        //                    AppName = deactivatePin2Message.AppName,
        //                    PhoneNumber = deactivatePin2Message.CardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex, "PinChange Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", deactivatePin2Message.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", deactivatePin2Message.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", deactivatePin2Message.SeqCounter);
        //                    ex.Data.SafeAdd("Data", deactivatePin2Message.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Deactivate Pin2 Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = deactivatePin2Message.SeqCounter;
        //                    result.TransDate = deactivatePin2Message.TransactionDate;

        //                    var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                    var username = (user == null ? null : user.Username);
        //                    UserManager.InsertLog(ActivityType.DeactivatePin2, clientIP, username, cardnumber, result.IsSuccess, result.Message, terminal, null);
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);

        //            logger.LogInformation("Deactivate Pin2 Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber finished");
        //            return result;
        //        }

        //        public ActionResult GetBalance(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            return GetBalanceByLanguage(cardnumber, pin2, cvv2, expireMonth, expireYear, eMail, clientIP, loadCard, terminal, UiLanguages.Fa, appName, cardHolderMobileNo);
        //        }

        //        public ActionResult GetBalanceByLanguage(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            return GetBalanceAction(0, 0, cardnumber, pin2, cvv2, expireMonth, expireYear, eMail, clientIP, loadCard, terminal, language, appName, cardHolderMobileNo);
        //        }

        //        public ActionResult GetBalanceAction(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation(string.Format("Get Balance Function is started for cardnumber: {0}, with request of clientIP: {1}, loadCard: {2}, ModernTerminal: {3}", cardnumber.ToCardNumDisplayFormat(), clientIP, loadCard, terminal));
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            GetBalanceRM responseMessage = null;
        //            GetBalanceMessage getBalanceMessage = null;
        //            language.Set();
        //            try
        //            {
        //                ClientAuth();

        //                if (Settings.CheckShetabCards)
        //                {
        //                    if (cardnumber.IsShetabCard())
        //                    {
        //                        string[] validList = Settings.GetBalanceAccessList.ToSafeString().Split(',');
        //                        if (!validList.Contains(terminal.ToString()))
        //                            throw new LocalException("GetBalance does not allowed on this card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, language), MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    }
        //                }
        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }
        //                getBalanceMessage = new GetBalanceMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2.ToString(),
        //                    Pin2 = pin2.ToString(),
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Email = eMail,
        //                    IP = clientIP,
        //                    ModernTerminalType = (Settings.ChangeMobileGPRSInGetBalance && ((terminal == ModernTerminal.MobileGPRS) || (terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    getBalanceMessage.MerchantCode = merchantCode;
        //                    getBalanceMessage.TerminalCode = terminalCode;
        //                }
        //                responseMessage = (GetBalanceRM)MessageManager.Send(getBalanceMessage);
        //                result.SeqNumber = getBalanceMessage.SeqCounter;
        //                result.TransDate = getBalanceMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(getBalanceMessage.ReferenceNumber)) : getBalanceMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(getBalanceMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(getBalanceMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getBalanceMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(getBalanceMessage.TransactionDate),
        //                        SeqCounter = getBalanceMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)getBalanceMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getBalanceMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = getBalanceMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)getBalanceMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    MerchantCode = getBalanceMessage.MerchantCode as int?,
        //                    TerminalCode = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                    AppName = getBalanceMessage.AppName,
        //                    PhoneNumber = cardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                if (Settings.CheckShetabCards)
        //                {
        //                    if (cardnumber.IsShetabCard())
        //                        result.Result = MessageResult.ServiceNotAllowedOnCard;
        //                }
        //                logger.LogWarning(ex, "GetBalance Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction?.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction?.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction?.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber?.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction?.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    if (getBalanceMessage != null)
        //                    {
        //                        ex.Data.SafeAdd("ReferenceNumber", getBalanceMessage.ReferenceNumber);
        //                        ex.Data.SafeAdd("TransactionDate", getBalanceMessage.TransactionDate);
        //                        ex.Data.SafeAdd("SeqCounter", getBalanceMessage.SeqCounter);
        //                        ex.Data.SafeAdd("Data", getBalanceMessage.ToString());
        //                    }
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Balance Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = getBalanceMessage.SeqCounter;
        //                    result.TransDate = getBalanceMessage.TransactionDate;
        //                    //result.RefrenceNumber = getBalanceMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //                List<Account> accList = responseMessage.Accounts;
        //                result.ObjArray = accList.ToArray();
        //            }
        //            else result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);
        //            logger.LogInformation("Get Balance Function is finished");
        //            return result;
        //        }

        //        public ActionResult GetStatement(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string clientIP, ulong loadCard, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation(string.Format("Get Statement Function for {0} cardnumber with request of {1} clientIP is started", cardnumber.ToCardNumDisplayFormat(), clientIP));
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            GetStatementRM responseMessage = null;
        //            GetStatementMessage getStatementMessage = null;

        //            try
        //            {
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                getStatementMessage = new GetStatementMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2.ToString(),
        //                    Pin2 = pin2.ToString(),
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Email = email,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                responseMessage = (GetStatementRM)MessageManager.Send(getStatementMessage);
        //                result.SeqNumber = getStatementMessage.SeqCounter;
        //                result.TransDate = getStatementMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(getStatementMessage.ReferenceNumber)) : getStatementMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(getStatementMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(getStatementMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getStatementMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(getStatementMessage.TransactionDate),
        //                        SeqCounter = getStatementMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)getStatementMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getStatementMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = getStatementMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)getStatementMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = getStatementMessage.MerchantCode,
        //                    TerminalCode = getStatementMessage.TerminalCode,
        //                    AppName = getStatementMessage.AppName,
        //                    PhoneNumber = getStatementMessage.CardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "GetStatement Function");                
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", getStatementMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", getStatementMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", getStatementMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", getStatementMessage.ToString());
        //                    ex.Data.SafeAdd("Result", responseMessage?.MainResult ?? MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Statement Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = getStatementMessage.SeqCounter;
        //                    result.TransDate = getStatementMessage.TransactionDate;
        //                    //result.RefrenceNumber = getStatementMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //                List<Statement> statementList = responseMessage.Statements;
        //                result.ObjArray = statementList.ToArray();
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation(string.Format("Get Statement Function for {0} cardnumber with request of {1} clientIP is finished", cardnumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }
        //        //**** ------  Transfers Methods ------ ****//
        //        private ActionResult ThirdPartyTransferToCard(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string desCardNumer, decimal amount, string clientIP, ModernTerminal terminal, long authorizeRefrenceNum, string transactionId)
        //        {
        //            logger.LogInformation($"ThirdPartyTransferToCard function is started for cardnumber: {cardnumber.ToCardNumDisplayFormat()}, with request of clientIP: {clientIP}, desCardNumer: {desCardNumer.ToCardNumDisplayFormat()}, amount {amount}, ModernTerminal: {terminal}.");
        //            var result = new ActionResult();
        //            var thirdPartyService = GWConnectionFactory.GetThirdPartyTransferServicesCon();
        //            try
        //            {
        //                logger.LogInformation("Try to call TransferToCard method from ThirdParties Service.");

        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var validationRes = Utility.ValidateThirdPartyTransactionId(transactionId);
        //                    if (!validationRes.IsSuccess)
        //                        throw new LocalException("transactionId is not valid", validationRes.Message, validationRes.Result);
        //                }

        //                var serviceResult = thirdPartyService.TransferToCard(new ThirdPartyTransferInputModel
        //                {
        //                    Cardnumber = cardnumber,
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    ExpireMonth = expireMonth,
        //                    ExpireYear = expireYear,
        //                    DestinationCardNumber = desCardNumer,
        //                    Amount = amount.ToSafeInt(),
        //                    ClientIp = clientIP,
        //                    Terminal = (int)terminal,
        //                    AuthorizeRefrenceNum = authorizeRefrenceNum,
        //                    TransactionId = transactionId
        //                }.ToNewtonSoftJson());

        //                logger.LogInformation($"TransferToCard Service is finished with response: {serviceResult.ToJson().MaskForbiddenValues()}.");

        //                result.IsSuccess = serviceResult.IsSuccess;
        //                result.Message = serviceResult.Message;
        //                result.RefrenceNumber = serviceResult.RefrenceNumber;
        //                result.Result = Enum.IsDefined(typeof(MessageResult), serviceResult.Result.ToString()) ?
        //                   (MessageResult)Enum.Parse(typeof(MessageResult), serviceResult.Result.ToString()) :
        //                   MessageResult.Unknown;
        //                result.SeqNumber = serviceResult.SeqNumber;
        //                result.TransDate = serviceResult.TransDate;

        //                logger.LogInformation($"ThirdPartyTransferToCard function is finished for cardnumber: {cardnumber.ToCardNumDisplayFormat()}, with request of clientIP: {clientIP}, desCardNumer: {desCardNumer.ToCardNumDisplayFormat()}, Result: {result.Result}, RefrenceNumber: {result.RefrenceNumber}, IsSuccess: {result.IsSuccess}, Message: {serviceResult.Message}.");
        //            }
        //            catch (TimeoutException ex)
        //            {
        //                logger.LogWarning(ex, ex.Message);
        //                result = new ActionResult
        //                {
        //                    Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, UiLanguages.Fa),
        //                    IsSuccess = false,
        //                    Result = MessageResult.NoResponse
        //                };
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex,ex.Message);
        //                result = new ActionResult
        //                {
        //                    Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, UiLanguages.Fa),
        //                    IsSuccess = false,
        //                    Result = MessageResult.NoResponse
        //                };
        //            }

        //            return result;
        //        }

        //        public ActionResult TransferToCard(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string desCardNumer, decimal amount, long authorizeRefrenceNum, string email, string clientIP, ulong loadCard, string desCardName, string transferFromDesc, string transferToDesc, ModernTerminal terminal, string subAccFrom, string appName = null, string transactionId = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation($"Do Transfer Function is started. merchantCode: {merchantCode}, terminalCode: {terminalCode}, sourceCardNumber: {cardnumber.ToCardNumDisplayFormat()}, clientIP: {clientIP}, desCardNumer: {desCardNumer.ToCardNumDisplayFormat()}, amount {amount}, loadCard: {loadCard}, ModernTerminal: {terminal}, SubAccFrom: {subAccFrom} , authorizeRefrenceNum:{authorizeRefrenceNum}, TransactionId: {transactionId}.");
        //            var result = new ActionResult();
        //            Transaction transaction = null;
        //            PayOrder payOrder = null;
        //            PayOrderRM responseMessage = null;
        //            PayOrderMessage payOrderMessage = null;
        //            try
        //            {
        //                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
        //                {
        //                    merchantCode = Settings.MobileMerchantId;
        //                    terminalCode = Settings.MobileTerminalId;
        //                }

        //                if (terminal == ModernTerminal.InternetBank)
        //                    Thread.Sleep(1100);
        //                //var db = ConnectionFactory.GetDBCon();
        //                ClientAuth(transactionId);

        //                transferFromDesc = transferFromDesc.ReplaceInvalidCharsInDescWithWhiteSpace();
        //                transferToDesc = transferToDesc.ReplaceInvalidCharsInDescWithWhiteSpace();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, true, amount, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
        //                if (!Utility.CheckCardNumber(desCardNumer)) throw new LocalException("Destination cardNumber format is wrong", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber, "DesCardNumber", desCardNumer.ToCardNumDisplayFormat());

        //                if (loadCard != 0)
        //                {
        //                    var loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                if (cardnumber.IsShetabCard())
        //                {
        //                    if (Settings.AllowThirdPartyTransfer)
        //                        return ThirdPartyTransferToCard(cardnumber, pin2, cvv2, expireMonth, expireYear, desCardNumer, amount, clientIP, terminal, authorizeRefrenceNum, transactionId);

        //                    throw new LocalException("Service not allowed on card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, UiLanguages.Fa), MessageResult.ServiceNotAllowedOnCard, "srcCardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }


        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(UiLanguages.Fa, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message, valildationRes.Result);
        //                    }
        //                }

        //                if (transactionId.ToSafeString().Split('-').Length == 3 && authorizeRefrenceNum == 0)
        //                {
        //                    var db = ConnectionFactory.GetDBCon();
        //                    var cardInfoTransaction = db.Transactions.FirstOrDefault(a => a.TransactionId == transactionId && a.TransKind == 1006);
        //                    if (cardInfoTransaction == null)
        //                        throw new LocalException("sepahTransactionId not found.", Messages.TransactionNotFound);

        //                    authorizeRefrenceNum = cardInfoTransaction.ReferenceNumber;
        //                }

        //                payOrderMessage = new PayOrderMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    DestinationCardNum = desCardNumer,
        //                    PayAmount = amount,
        //                    TransferFromDesc = transferFromDesc,
        //                    TransferToDesc = transferToDesc,
        //                    IP = clientIP,
        //                    Email = email,
        //                    //ModernTerminalType = terminal,
        //                    ModernTerminalType = (Settings.ChangeMobileGPRSInPayOrder && ((terminal == ModernTerminal.MobileGPRS) || (terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : terminal,
        //                    SubAccFrom = subAccFrom,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo,
        //                };


        //                if (Settings.BankType == "ghavamin")
        //                {
        //                    var db = ConnectionFactory.GetDBCon();

        //                    var cardInfoDetail = db.TransactionDetails.FirstOrDefault(a => a.ReferenceNumber == authorizeRefrenceNum && a.TransactionDate > DateTime.Now.AddMinutes(-5) && a.TransKind == (int)Transactionkind.CardInformation);
        //                    var cardInfoTransaction = db.Transactions.FirstOrDefault(a => a.ReferenceNumber == authorizeRefrenceNum && a.TransactionDate > DateTime.Now.AddMinutes(-5) && a.TransKind == (int)Transactionkind.CardInformation);

        //                    if (cardInfoDetail == null || cardInfoTransaction == null)
        //                        throw new LocalException("Related cardInfo transaction not found", Messages.ErrorTransactionInvalid);

        //                    var extraData = cardInfoDetail.ExtraData.JsonDeserialize<TransactionDetailExtraData>();
        //                    payOrderMessage.ShetabData = extraData.ShetabData;

        //                    payOrderMessage.TransactionDate = Utility.ToFormatedString(cardInfoDetail.TransactionDate);
        //                    payOrderMessage.SeqCounter = cardInfoTransaction.SeqCounter;
        //                }

        //                if (authorizeRefrenceNum != -1)
        //                {
        //                    payOrderMessage.ReferenceNumber = authorizeRefrenceNum;
        //                }
        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    payOrderMessage.MerchantCode = merchantCode;
        //                    payOrderMessage.TerminalCode = terminalCode;
        //                }
        //                responseMessage = (PayOrderRM)MessageManager.Send(payOrderMessage);
        //                result.SeqNumber = payOrderMessage.SeqCounter;
        //                result.TransDate = payOrderMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(payOrderMessage.ReferenceNumber)) : payOrderMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(payOrderMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (!string.IsNullOrEmpty(payOrderMessage.TransactionDate))
        //                {
        //                    var transactionDate = Convert.ToDateTime(payOrderMessage.TransactionDate);

        //                    //if (Settings.BankType == "ghavamin")
        //                    //    transactionDate = transactionDate.AddSeconds(1);

        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transactionDate,
        //                        SeqCounter = payOrderMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)payOrderMessage.Code,

        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transactionDate,
        //                        DesCardNumber = desCardNumer,
        //                        DesCardName = desCardName,
        //                        TransferKind = (int)TransferKind.TransferToCard,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        Transaction = transaction,
        //                        SubAccFrom = subAccFrom
        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = payOrderMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)payOrderMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,

        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transaction.TransactionDate,
        //                        DesCardNumber = desCardNumer,
        //                        DesCardName = desCardName,
        //                        TransferKind = (int)TransferKind.TransferToCard,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        SubAccFrom = subAccFrom,
        //                        Transaction = transaction
        //                    };
        //                }



        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                    AppName = payOrderMessage.AppName,
        //                    PhoneNumber = payOrderMessage.CardHolderMobileNo,
        //                    DestinationCardNum = payOrder.DesCardNumber.ToParsedMaskedCardNumber(),
        //                };

        //                //if (!string.IsNullOrEmpty(transactionId))
        //                //    db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.PayOrders.InsertOnSubmit(payOrder);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail, transactionId, payOrder);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "Transfer Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                    ex.Data.SafeAdd("PayOrderInsertCommand", Utility.GetPayOrderInsertCommand(payOrder));
        //                }
        //                else
        //                {
        //                    //ex.Data.SafeAdd("ReferenceNumber", payOrderMessage.ReferenceNumber);
        //                    //ex.Data.SafeAdd("TransactionDate", payOrderMessage.TransactionDate);
        //                    //ex.Data.SafeAdd("SeqCounter", payOrderMessage.SeqCounter);
        //                    //ex.Data.SafeAdd("Data", payOrderMessage.ToString());
        //                    //ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Transfer Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = payOrderMessage.SeqCounter;
        //                    result.TransDate = payOrderMessage.TransactionDate;
        //                    //result.RefrenceNumber = payOrderMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("Do Transfer Function is finished");
        //            return result;
        //        }

        //        public ActionResult TransferCardToIban(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string iban, decimal amount, long authorizeRefrenceNum, string eMail, string clientIP, string transferFromDesc, string transferToDesc, ModernTerminal terminal, string subAccFrom, string appName = null, string transactionId = null)
        //        {
        //            logger.LogInformation($"Transfer card to Iban Function is started. merchantCode: {merchantCode}, terminalCode: {terminalCode}, sourceCardNumber: {cardnumber.ToCardNumDisplayFormat()}, clientIP: {clientIP}, desIban: {iban}, amount {amount}, ModernTerminal: {terminal}, SubAccFrom: {subAccFrom} , authorizeRefrenceNum:{authorizeRefrenceNum}, TransactionId: {transactionId}.");
        //            var result = new ActionResult();
        //            Transaction transaction = null;
        //            PayOrder payOrder = null;
        //            PayOrderRM responseMessage = null;
        //            PayOrderMessage payOrderMessage = null;
        //            try
        //            {
        //                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
        //                {
        //                    merchantCode = Settings.MobileMerchantId;
        //                    terminalCode = Settings.MobileTerminalId;
        //                }

        //                Thread.Sleep(1100);
        //                ClientAuth(transactionId);

        //                transferFromDesc = transferFromDesc.ReplaceInvalidCharsInDescWithWhiteSpace();
        //                transferToDesc = transferToDesc.ReplaceInvalidCharsInDescWithWhiteSpace();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, 0, true, amount, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
        //                if (!FUtility.IsShebaValid(iban)) throw new LocalException("Destination Iban format is wrong", MessageText.INVALID_IBAN_INFORMATION, MessageResult.InvalidIban, "DesIban", iban);



        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(UiLanguages.Fa, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message, valildationRes.Result);
        //                    }
        //                }

        //                if (transactionId.ToSafeString().Split('-').Length == 3 && authorizeRefrenceNum == 0)
        //                {
        //                    var db = ConnectionFactory.GetDBCon();
        //                    var cardInfoTransaction = db.Transactions.FirstOrDefault(a => a.TransactionId == transactionId && a.TransKind == 1030);
        //                    if (cardInfoTransaction == null)
        //                        throw new LocalException("TransactionId not found.", Messages.TransactionNotFound);

        //                    authorizeRefrenceNum = cardInfoTransaction.ReferenceNumber;
        //                }

        //                payOrderMessage = new PayOrderMessage(MessageCode.TransferCardToIban)
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    DestinationCardNum = iban,
        //                    PayAmount = amount,
        //                    TransferFromDesc = transferFromDesc,
        //                    TransferToDesc = transferToDesc,
        //                    IP = clientIP,
        //                    Email = eMail,
        //                    ModernTerminalType = (Settings.ChangeMobileGPRSInPayOrder && ((terminal == ModernTerminal.MobileGPRS) || (terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : terminal,
        //                    SubAccFrom = subAccFrom,
        //                    AppName = appName,
        //                };


        //                if (Settings.BankType == "ghavamin")
        //                {
        //                    var db = ConnectionFactory.GetDBCon();

        //                    var cardInfoDetail = db.TransactionDetails.FirstOrDefault(a => a.ReferenceNumber == authorizeRefrenceNum && a.TransactionDate > DateTime.Now.AddMinutes(-5) && a.TransKind == (int)Transactionkind.GetIbanInfo);
        //                    var cardInfoTransaction = db.Transactions.FirstOrDefault(a => a.ReferenceNumber == authorizeRefrenceNum && a.TransactionDate > DateTime.Now.AddMinutes(-5) && a.TransKind == (int)Transactionkind.GetIbanInfo);

        //                    if (cardInfoDetail == null || cardInfoTransaction == null)
        //                        throw new LocalException("Related cardInfo transaction not found", Messages.ErrorTransactionInvalid);

        //                    var extraData = cardInfoDetail.ExtraData.JsonDeserialize<TransactionDetailExtraData>();
        //                    payOrderMessage.ShetabData = extraData.ShetabData;

        //                    payOrderMessage.TransactionDate = Utility.ToFormatedString(cardInfoDetail.TransactionDate);
        //                    payOrderMessage.SeqCounter = cardInfoTransaction.SeqCounter;
        //                }

        //                if (authorizeRefrenceNum != -1)
        //                {
        //                    payOrderMessage.ReferenceNumber = authorizeRefrenceNum;
        //                }
        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    payOrderMessage.MerchantCode = merchantCode;
        //                    payOrderMessage.TerminalCode = terminalCode;
        //                }
        //                responseMessage = (PayOrderRM)MessageManager.Send(payOrderMessage);

        //                result.SeqNumber = payOrderMessage.SeqCounter;
        //                result.TransDate = payOrderMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(payOrderMessage.ReferenceNumber)) : payOrderMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(payOrderMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (!string.IsNullOrEmpty(payOrderMessage.TransactionDate))
        //                {
        //                    var transactionDate = Convert.ToDateTime(payOrderMessage.TransactionDate);


        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transactionDate,
        //                        SeqCounter = payOrderMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)payOrderMessage.Code,

        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transactionDate,
        //                        DesCardNumber = iban,
        //                        TransferKind = (int)payOrderMessage.Code,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        Transaction = transaction,
        //                        SubAccFrom = subAccFrom
        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = payOrderMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)payOrderMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId,

        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)payOrderMessage.ReferenceNumber,
        //                        TransactionDate = transaction.TransactionDate,
        //                        DesCardNumber = iban,
        //                        TransferKind = (int)payOrderMessage.Code,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        SubAccFrom = subAccFrom,
        //                        Transaction = transaction
        //                    };
        //                }
        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = eMail,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                    AppName = payOrderMessage.AppName,
        //                    PhoneNumber = payOrderMessage.CardHolderMobileNo,
        //                    DestinationCardNum = iban,
        //                };

        //                Utility.SetTransactionToDB(transaction, transDetail, transactionId, payOrder);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "Transfer card to Iban Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                    ex.Data.SafeAdd("PayOrderInsertCommand", Utility.GetPayOrderInsertCommand(payOrder));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Transfer Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else
        //            {
        //                result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //                result.Result = MessageResult.NoResponse;
        //            }
        //            logger.LogInformation("Do Transfer Card to Iban Function is finished");
        //            return result;
        //        }

        //        public ActionResult MultiTransfers(string srcCardnumber, string pin2, string cvv2, int expireMonth, int expireYear, PayOrderInfo[] payOrderInfo, string email, string clientIP, ulong loadCard, ModernTerminal terminal)
        //        {
        //            logger.LogInformation("MultiTransfers Function for " + srcCardnumber.ToCardNumDisplayFormat() + " cardnumber with request of " + clientIP + " is started");
        //            ActionResult result = new ActionResult();
        //            ActionResult cardInformationResult = null, transferResult = null;
        //            bool loadCardResult;
        //            DataTable dt = new DataTable();
        //            DataRow dr;
        //            dt.Columns.Add("ReferenceNumber", typeof(int));
        //            dt.Columns.Add("SeqCounter", typeof(int));
        //            dt.Columns.Add("TransactionDate", typeof(string));
        //            dt.Columns.Add("Amount", typeof(decimal));
        //            dt.Columns.Add("DesCardnumber", typeof(string));
        //            dt.Columns.Add("DesCardName", typeof(string));
        //            dt.Columns.Add("IsSuccess", typeof(bool));
        //            dt.Columns.Add("Message", typeof(string));
        //            dt.Columns.Add("CardNumber", typeof(string));
        //            dt.Columns.Add("Result", typeof(string));
        //            try
        //            {
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(srcCardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(srcCardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", srcCardnumber.ToCardNumDisplayFormat());
        //                }
        //                TimeSpan waitTime = new TimeSpan(0, 0, 1);
        //                for (int i = 0; i < payOrderInfo.Length; i++)
        //                {
        //                    logger.LogInformation(string.Format("The number of payOrder to do is {0} : desCardNumber:{1} amount: {2},desCardName:{3}", i + 1, payOrderInfo[i].DesCardNumber.ToCardNumDisplayFormat(), payOrderInfo[i].Amount, payOrderInfo[i].DesCardName.ToCardNumDisplayFormat()));
        //                    dr = dt.NewRow();
        //                    dr["CardNumber"] = srcCardnumber;
        //                    dr["DesCardnumber"] = payOrderInfo[i].DesCardNumber;
        //                    dr["Amount"] = payOrderInfo[i].Amount;
        //                    try
        //                    {
        //                        if (!Utility.CheckCardNumber(payOrderInfo[i].DesCardNumber)) throw new LocalException("Destination cardNumber format is wrong", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber, "DesCardNumber", payOrderInfo[i].DesCardNumber.ToCardNumDisplayFormat());
        //                        cardInformationResult = GetCardInformation(0, 0, srcCardnumber, payOrderInfo[i].DesCardNumber, Language.Fa, email, clientIP, terminal);

        //                        if (cardInformationResult.IsSuccess && cardInformationResult.ResultData != null)
        //                        {
        //                            string name = cardInformationResult.ResultData.ToString();

        //                            if (Utility.CheckCardName(payOrderInfo[i].DesCardNumber))
        //                                if (!string.IsNullOrEmpty(payOrderInfo[i].DesCardName) && Utility.FilterString(name) != Utility.FilterString(payOrderInfo[i].DesCardName))
        //                                    throw new LocalException("Incorrect destination card name", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber, "RealDesCardName", name, "InputDesCardName", payOrderInfo[i].DesCardName);

        //                            Thread.Sleep(waitTime);
        //                            transferResult = TransferToCard(0, 0, srcCardnumber, pin2, cvv2, expireMonth, expireYear, payOrderInfo[i].DesCardNumber, payOrderInfo[i].Amount, cardInformationResult.RefrenceNumber, email, clientIP,
        //                                loadCard, payOrderInfo[i].DesCardName, "", "", terminal, string.Empty);

        //                            dr["ReferenceNumber"] = transferResult.RefrenceNumber;
        //                            dr["SeqCounter"] = transferResult.SeqNumber;
        //                            dr["TransactionDate"] = transferResult.TransDate;
        //                            dr["IsSuccess"] = transferResult.IsSuccess;
        //                            dr["Message"] = transferResult.Message;
        //                            dr["Result"] = transferResult.Result;
        //                            dr["DesCardName"] = cardInformationResult.ResultData.ToString();
        //                        }
        //                        else
        //                        {
        //                            dr["ReferenceNumber"] = cardInformationResult.RefrenceNumber;
        //                            dr["SeqCounter"] = cardInformationResult.SeqNumber;
        //                            dr["TransactionDate"] = cardInformationResult.TransDate;
        //                            dr["IsSuccess"] = cardInformationResult.IsSuccess;
        //                            dr["Message"] = cardInformationResult.Message;
        //                            dr["Result"] = cardInformationResult.Result;
        //                            dr["IsSuccess"] = cardInformationResult.IsSuccess;
        //                            dr["DesCardName"] = payOrderInfo[i].DesCardName;

        //                        }
        //                        cardInformationResult = transferResult = null;
        //                        dt.Rows.Add(dr);
        //                    }
        //                    catch (LocalException ex)
        //                    {
        //                        dr["Message"] = ex.ResultMessage;
        //                        dr["IsSuccess"] = false;
        //                        dr["ReferenceNumber"] = transferResult != null ? transferResult.RefrenceNumber : cardInformationResult != null ? cardInformationResult.RefrenceNumber : 0;
        //                        dr["TransactionDate"] = transferResult != null ? transferResult.TransDate : cardInformationResult != null ? cardInformationResult.TransDate : DateTime.Now.ToString();
        //                        dr["SeqCounter"] = transferResult != null ? transferResult.SeqNumber : cardInformationResult != null ? cardInformationResult.SeqNumber : 0;
        //                        dr["DesCardName"] = payOrderInfo[i].DesCardName;
        //                        dt.Rows.Add(dr);
        //                        logger.LogWarning(ex, "MultiTransfers Function");
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        dr["Message"] = MessageText.UNKNOWN_ERROR;
        //                        dr["IsSuccess"] = transferResult != null ? transferResult.IsSuccess : cardInformationResult != null ? cardInformationResult.IsSuccess : false;
        //                        dr["ReferenceNumber"] = transferResult != null ? transferResult.RefrenceNumber : cardInformationResult != null ? cardInformationResult.RefrenceNumber : 0;
        //                        dr["TransactionDate"] = transferResult != null ? transferResult.TransDate : cardInformationResult != null ? cardInformationResult.TransDate : DateTime.Now.ToString();
        //                        dr["SeqCounter"] = transferResult != null ? transferResult.SeqNumber : cardInformationResult != null ? cardInformationResult.SeqNumber : 0;
        //                        dr["DesCardName"] = payOrderInfo[i].DesCardName;
        //                        dt.Rows.Add(dr);
        //                        ex.Data.SafeAdd("Amount", payOrderInfo[i].Amount);
        //                        ex.Data.SafeAdd("DesCardNumber", payOrderInfo[i].DesCardNumber.ToCardNumDisplayFormat());
        //                        ex.Data.SafeAdd("DesCardName", payOrderInfo[i].DesCardName);
        //                        logger.LogError(ex, "MultiTransfers Function");
        //                    }
        //                    logger.LogInformation(string.Format("PayOrder result is :{0} and specified message is:{1} ", dr["IsSuccess"].ToString(), dr["Message"].ToString()));
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "MultiTransfers Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("CardNumber", srcCardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("ClinetIP", clientIP);
        //                logger.LogError(ex, "MultiTransfers Function");
        //            }
        //            if (dt.Rows.Count != 0)
        //            {
        //                DataSet ds = new DataSet();
        //                ds.Tables.Add(dt);
        //                result.ResultLists = ds;
        //            }
        //            logger.LogInformation("MultiTransfers Function for " + srcCardnumber.ToCardNumDisplayFormat() + " cardnumber is finished");
        //            return result;
        //        }

        //        //IPG Implementation of transfering money from card to account using DoPayment method
        //        public ActionResult TransferToAccount(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, PayForOperation payForOperation, decimal amount, decimal comission, ModernTerminal mTerminal, string clientIP)
        //        {
        //            return TransferToAccountByLanguage(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, payForOperation, amount, comission, mTerminal, clientIP, UiLanguages.Fa);
        //        }

        //        public ActionResult DoWalletPayment(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, decimal totalAmount, ModernTerminal mTerminal, string clientIP, string appName = null)
        //        {
        //            ActionResult result = null;
        //            int merchantID = 0;
        //            int terminalID = 0;
        //            string keyContainerName = "";
        //            logger.LogInformation(string.Format("Try to DoWalletPayment from card:{0} , clientIP:{1} and Terminal:{2} .", cardnumber.ToCardNumDisplayFormat(), clientIP, mTerminal));
        //            try
        //            {

        //                merchantID = Settings.MerchandCode;
        //                terminalID = Settings.TerminalCode;
        //                keyContainerName = Settings.CyberKeyContainerName;

        //                ActionResult invoiceUIDResult = GenerateValidInvoice(merchantID, terminalID, keyContainerName, totalAmount, clientIP, mTerminal);
        //                if (!invoiceUIDResult.IsSuccess) throw new LocalException("Error in generate valid invoice", invoiceUIDResult.Message, MessageResult.InternalError, "MerchantID", merchantID, "TerminalID", terminalID);
        //                string[] resultData = invoiceUIDResult.ResultData.ToString().Split('#');
        //                long invoiceUID = long.Parse(resultData[1]);

        //                result = DoPaymentByLanguage(cardnumber, pin2, cvv2, expireMonth, expireYear, invoiceUID, loadCard, clientIP, mTerminal, 0, string.Empty, UiLanguages.Fa, "", String.Empty, "", 0, string.Empty, appName);
        //                result.ResultData = invoiceUID;

        //                if (result.IsSuccess)
        //                {
        //                    GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                    Terminal thisTerm = db.Terminals.FirstOrDefault(term => term.MerchID == merchantID && term.TermID == terminalID);
        //                    result.ResultData += "#" + thisTerm.DepositNumber;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex);
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage, Result = ex.ResultCode };
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cardnumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("terminal", mTerminal);
        //                logger.LogError(ex);

        //                if (result == null) result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //            }

        //            logger.LogInformation("DoWalletPayment finished");
        //            return result;
        //        }

        //        private string GetMultiPayDataForFinix(decimal dotinCommision)
        //        {
        //            logger.LogInformation("Start of GetMultiPayDataForFinix");
        //            string result = "";

        //            try
        //            {
        //                var dotinCommissionShebaShetabCard = Settings.DotinCommissionShebaShetabCard;

        //                string multiPayData = "";

        //                //if (amount > 0)
        //                //    multiPayData = "<item><iban>" + commissionShebaShetabCard + "</iban><type>0</type><value>" + amount + "</value></item>";

        //                //if (commision>0)
        //                //    multiPayData += "<item><iban>" + commissionShebaShetabCard + "</iban><type>0</type><value>" + commision + "</value></item>";

        //                if (dotinCommision > 0)
        //                    multiPayData += "<item><iban>" + dotinCommissionShebaShetabCard + "</iban><type>0</type><value>" + dotinCommision + "</value></item>";

        //                result = Convert.ToBase64String(Encoding.UTF8.GetBytes(multiPayData));
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        //IPG Implementation of transfering money from card to account using DoPayment method
        //        public ActionResult TransferToAccountByLanguage(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, PayForOperation payForOperation, decimal amount, decimal comission, ModernTerminal mTerminal, string clientIP, UiLanguages language)
        //        {
        //            ActionResult result = null;
        //            int merchantID = 0;
        //            int terminalID = 0;
        //            string keyContainerName = "";
        //            logger.LogInformation(string.Format("Try to transfer money from card to account from {0} cardnumber for {1} operation for {2} clientIP and {3} Terminal.", cardnumber.ToCardNumDisplayFormat(), payForOperation, clientIP, mTerminal));
        //            try
        //            {
        //                switch (payForOperation)
        //                {
        //                    case PayForOperation.GetCyberCard:
        //                        {
        //                            merchantID = Settings.MerchandCode;
        //                            terminalID = Settings.TerminalCode;
        //                            keyContainerName = Settings.CyberKeyContainerName;
        //                            break;
        //                        }
        //                    case PayForOperation.TransferToAccount:
        //                        {
        //                            merchantID = Settings.TransferMerchantCode;
        //                            terminalID = Settings.TransferTerminalCode;
        //                            keyContainerName = Settings.TransferKeyContainerName;
        //                            break;
        //                        }
        //                    case PayForOperation.CardAuthenticate:
        //                        {
        //                            merchantID = Settings.CardAuthenticateMerchantID;
        //                            terminalID = Settings.CardAuthenticateTerminalID;
        //                            keyContainerName = Settings.CardAuthenticateContainerName;
        //                            break;
        //                        }
        //                    case PayForOperation.ChargeFinixWallet: // اگر خواستیم پذیرنده را مجزا کنیم یا ترمینالش را دو مرحله ای کنیم
        //                        {
        //                            merchantID = Settings.MerchandCode;
        //                            terminalID = Settings.TerminalCode;
        //                            keyContainerName = Settings.CyberKeyContainerName;
        //                            break;
        //                        }
        //                    default:
        //                        throw new LocalException("Error payForOperation is invalid ", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "payForOperation", payForOperation);
        //                }
        //                ActionResult invoiceUIDResult = GenerateValidInvoice(merchantID, terminalID, keyContainerName, amount + comission, clientIP, mTerminal);
        //                if (!invoiceUIDResult.IsSuccess) throw new LocalException("Error in generate valid invoice", invoiceUIDResult.Message, MessageResult.InternalError, "MerchantID", merchantID, "TerminalID", terminalID);
        //                string[] resultData = invoiceUIDResult.ResultData.ToString().Split('#');
        //                long invoiceUID = long.Parse(resultData[1]);

        //                result = DoPayment(cardnumber, pin2, cvv2, expireMonth, expireYear, invoiceUID, loadCard, clientIP, mTerminal, 0, string.Empty, string.Empty, string.Empty);
        //                result.ResultData = invoiceUID;
        //                if (result.IsSuccess)
        //                {
        //                    GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                    Terminal thisTerm = db.Terminals.FirstOrDefault(term => term.MerchID == merchantID && term.TermID == terminalID);
        //                    result.ResultData += "#" + thisTerm.DepositNumber;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "TransferToAccount");
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage, Result = ex.ResultCode };
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cardnumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("terminal", mTerminal);
        //                ex.Data.SafeAdd("pay for operation", payForOperation);
        //                logger.LogError(ex, "transferToAccount");
        //                if (result == null) result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //            }
        //            logger.LogInformation("Transfer to account function from " + cardnumber.ToCardNumDisplayFormat() + " is finished");
        //            return result;
        //        }

        //        //IPG Implementation of transfering money from card to account using transferToAccount method
        //        public ActionResult TransferToDeposite(string cardnumber, int pin2, int cvv2, int expireMonth, int expireYear, string depositNumber, string description, decimal amount, string desDepositName, ulong loadCard, string clientIP, ModernTerminal terminal)
        //        {
        //            logger.LogInformation(string.Format("TransferToDeposite function started ClientIp : {0} ,CardNumber : {1} ,DepositeNumber : {2}", clientIP, cardnumber.ToCardNumDisplayFormat(), depositNumber));
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            ActionResult refundResult, transferResult = new ActionResult(), transToAccResult = new ActionResult();
        //            try
        //            {
        //                ClientAuth();

        //                transToAccResult = TransferToAccount(cardnumber, pin2.ToString(), cvv2.ToString(), expireMonth, expireYear, loadCard, PayForOperation.TransferToAccount, amount, 0, terminal, clientIP);
        //                result.TransDate = transToAccResult.TransDate;
        //                result.RefrenceNumber = transToAccResult.RefrenceNumber;
        //                result.SeqNumber = transToAccResult.SeqNumber;
        //                result.Message = transToAccResult.Message;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (transToAccResult.IsSuccess)
        //                {
        //                    string[] resData = transToAccResult.ResultData.ToString().Split('#');
        //                    invoiceUID = long.Parse(resData[0]);
        //                    transferResult = MBService.TransferMoney(resData[1], depositNumber, amount, "", description, (int)Currency.Rial);
        //                    if (transferResult.IsSuccess)
        //                    {
        //                        result.IsSuccess = true;
        //                        result.Message = transferResult.Message;
        //                        TransferMoney tMoney = new TransferMoney
        //                        {
        //                            InvoiceUID = invoiceUID,
        //                            DesDepositName = desDepositName,
        //                            Description = description,
        //                            DesDepositNumber = depositNumber
        //                        };
        //                        db.TransferMoneys.InsertOnSubmit(tMoney);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("TransferToDeposite finished successfully CardNumber : {0} ,InvoiceUID : {1}", cardnumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, terminal);
        //                        if (!refundResult.IsSuccess) logger.LogWarning(string.Format("TransferToDeposite function => DoRefund was not successfull CardNumber : {0} ,InvoiceUID : {1}", cardnumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = transferResult.Message;
        //                        logger.LogInformation(string.Format("TransferToDeposite finished unsuccessfully CardNumber : {0} ,InvoiceUID : {1}", cardnumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "TransferToDeposite Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transferResult.IsSuccess)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = transferResult.Message;
        //                    logger.LogWarning(string.Format("TransferToDeposite was successfull but exception occured CardNumber : {0} ,DepositNumber : {1}", cardnumber.ToCardNumDisplayFormat(), depositNumber));
        //                }
        //                else
        //                {
        //                    result.IsSuccess = false;
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //                    if (transToAccResult.IsSuccess)
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, terminal);
        //                        if (!refundResult.IsSuccess) logger.LogWarning(string.Format("TransferToDeposite function => DoRefund was not successfull CardNumber : {0} ,InvoiceUID : {1}", cardnumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                    }
        //                }
        //                ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ModernTerminal", terminal);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                logger.LogError(ex, "TransferToDeposite Function");
        //            }
        //            logger.LogInformation("TransferToDeposite function is finished");
        //            return result;
        //        }

        //        //Swtich implementation of transfering money from card to account
        //        public ActionResult TransferFromCardtoAccount(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string desDepositNumber, string transferFromDesc, string transferToDesc, decimal amount, string desDepositName, long authorizeRefrenceNum, int merchantCode, int terminalCode, ulong loadCard, string clientIP, string email, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation(string.Format("TransferFromCardtoAccount Function is started for cardnumber: {0}, with request of clientIP: {1}, desDeposit: {2}, amount {3}, loadCard: {4}, ModernTerminal: {5}", cardnumber.ToCardNumDisplayFormat(), clientIP, desDepositNumber, amount, loadCard, terminal));
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            PayOrder payOrder = null;
        //            TransferToAccountRM responseMessage = null;
        //            TransferToAccountMessage transferMessage = null;
        //            try
        //            {
        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, true, amount, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                if (!FUtility.CheckAccountNum(desDepositNumber)) throw new LocalException("Destination Account Number format is wrong", MessageText.INVALID_DEPOSITNUMBER, MessageResult.IncorrectAccountNumber, "DesAccountNumber", desDepositNumber);

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                transferMessage = new TransferToAccountMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    DestinationAccNum = desDepositNumber,
        //                    PayAmount = amount,
        //                    TransferFromDesc = transferFromDesc,
        //                    TransferToDesc = transferToDesc,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                if (authorizeRefrenceNum != -1)
        //                {
        //                    transferMessage.ReferenceNumber = authorizeRefrenceNum;
        //                }
        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    transferMessage.MerchantCode = merchantCode;
        //                    transferMessage.TerminalCode = terminalCode;
        //                }
        //                responseMessage = (TransferToAccountRM)MessageManager.Send(transferMessage);
        //                result.SeqNumber = transferMessage.SeqCounter;
        //                result.TransDate = transferMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(transferMessage.ReferenceNumber)) : transferMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(transferMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (!string.IsNullOrEmpty(transferMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)transferMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(transferMessage.TransactionDate),
        //                        SeqCounter = transferMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)transferMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)transferMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(transferMessage.TransactionDate),
        //                        DesCardNumber = desDepositNumber,
        //                        DesCardName = desDepositName,
        //                        TransferKind = (int)TransferKind.TransferToAccount,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        Transaction = transaction
        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)transferMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = transferMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)transferMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID
        //                    };
        //                    payOrder = new PayOrder
        //                    {
        //                        ReferenceNumber = (int)transferMessage.ReferenceNumber,
        //                        TransactionDate = transaction.TransactionDate,
        //                        DesCardNumber = desDepositNumber,
        //                        DesCardName = desDepositName,
        //                        TransferKind = (int)TransferKind.TransferToCard,
        //                        TransferFromDesc = transferFromDesc,
        //                        TransferToDesc = transferToDesc,
        //                        Transaction = transaction
        //                    };
        //                }

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = terminalCode,
        //                    AppName = transferMessage.AppName,
        //                    PhoneNumber = transferMessage.CardHolderMobileNo
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.PayOrders.InsertOnSubmit(payOrder);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail, null, payOrder);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "TransferFromCardToAccount Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                    ex.Data.SafeAdd("TransferFromCardToAccount InsertCommand", Utility.GetPayOrderInsertCommand(payOrder));
        //                }
        //                else
        //                {
        //                    //ex.Data.SafeAdd("ReferenceNumber", payOrderMessage.ReferenceNumber);
        //                    //ex.Data.SafeAdd("TransactionDate", payOrderMessage.TransactionDate);
        //                    //ex.Data.SafeAdd("SeqCounter", payOrderMessage.SeqCounter);
        //                    //ex.Data.SafeAdd("Data", payOrderMessage.ToString());
        //                    //ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding TransferFromCardToAccount Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = transferMessage.SeqCounter;
        //                    result.TransDate = transferMessage.TransactionDate;
        //                    //result.RefrenceNumber = transferMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("TransferFromCardToAccount Function is finished");
        //            return result;
        //        }

        //        public ActionResult GetDepositInfo(string depositNumber, string clientIP)
        //        {
        //            logger.LogInformation(string.Format(" Try to getDepositInfo for {0} depositeNumber with request of {1} clientIP", depositNumber, clientIP));
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                ClientAuth();

        //                result = MBService.GetDepositInfo(depositNumber);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetDepositInfo function");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.Result = MessageResult.InternalError;
        //                ex.Data.SafeAdd("DepositeNumber", depositNumber);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                logger.LogError(ex, "GetDepositInfo Function");
        //            }
        //            logger.LogInformation(string.Format("GetDepositInfo Function for {0} depositNumber is finished", depositNumber));
        //            return result;
        //        }

        //        public ActionResult GetAccountInformation(string cardnumber, string destinationAccountNum, Language language, string eMail, string clientIP, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("Get AccountInformation Function for " + destinationAccountNum + " Account Number with request of" + clientIP + "is started");
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            AccountInformationRM responseMessage = null;
        //            AccountInformationMessage accInformationMessage = null;
        //            try
        //            {
        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                ClientAuth();

        //                if (cardnumber.IsShetabCard())
        //                {
        //                    if (Settings.ShetabCardAllowedForTransferToAccount)
        //                    {
        //                        string[] validList = Settings.TransferToAccountAccessList.ToSafeString().Split(',');
        //                        if (!validList.Contains(terminal.ToString()))
        //                            throw new LocalException("TransferToAccount does not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    }
        //                    else
        //                    {
        //                        throw new LocalException("TransferToAccount does not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    }
        //                }

        //                if (!FUtility.CheckAccountNum(destinationAccountNum)) throw new LocalException("Destination Account Number format is wrong", MessageText.INVALID_DEPOSITNUMBER, MessageResult.IncorrectAccountNumber, "DesAccountNumber", destinationAccountNum);

        //                accInformationMessage = new AccountInformationMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    DestinationAccNum = destinationAccountNum,
        //                    Languange = language.ToString(),
        //                    IP = clientIP,
        //                    Email = eMail,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                responseMessage = (AccountInformationRM)MessageManager.Send(accInformationMessage);
        //                result.SeqNumber = accInformationMessage.SeqCounter;
        //                result.TransDate = accInformationMessage.TransactionDate;
        //                result.RefrenceNumber = accInformationMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(accInformationMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (!string.IsNullOrEmpty(accInformationMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)accInformationMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(accInformationMessage.TransactionDate),
        //                        SeqCounter = accInformationMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)accInformationMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)accInformationMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = accInformationMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)accInformationMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var tranDetail = new TransactionDetail(transaction)
        //                {
        //                    DestinationAccNum = destinationAccountNum,
        //                    MerchantCode = Settings.MerchandCode,
        //                    TerminalCode = Settings.TerminalCode,
        //                    AppName = accInformationMessage.AppName,
        //                    PhoneNumber = accInformationMessage.CardHolderMobileNo
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(tranDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, tranDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.Result = MessageResult.ServiceNotAllowedOnCard;
        //                logger.LogWarning(ex, "GetAccountInformation");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("DesAccountNumber", destinationAccountNum);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", accInformationMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", accInformationMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", accInformationMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", accInformationMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                    ex.Data.SafeAdd("DesAccountNumber", destinationAccountNum);
        //                }
        //                logger.LogError(ex, "Adding AccountInformation Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = accInformationMessage.SeqCounter;
        //                    result.TransDate = accInformationMessage.TransactionDate;
        //                    //result.RefrenceNumber = accInformationMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //                result.ResultData = responseMessage.Name ?? "";
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("Get AccountInformation Function for " + destinationAccountNum + " accNumber is finished");
        //            return result;
        //        }

        //        public ActionResult GetIBanInformation(string cardnumber, string iban, Language language, string eMail, string clientIP, ModernTerminal terminal, long merchantId, int terminalId, string appName = null)
        //        {
        //            logger.LogInformation("Get GetIBanInformation Function for " + iban + " Iban with request of" + clientIP + "is started");
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            AccountInformationRM responseMessage = null;
        //            CardInformationMessage accInformationMessage = null;

        //            try
        //            {
        //                ClientAuth();

        //                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
        //                {
        //                    merchantId = Settings.MobileMerchantId;
        //                    terminalId = Settings.MobileTerminalId;
        //                }

        //                if (cardnumber.IsShetabCard())
        //                {
        //                    if (Settings.ShetabCardAllowedForTransferToAccount)
        //                    {
        //                        string[] validList = Settings.TransferToAccountAccessList.ToSafeString().Split(',');
        //                        if (!validList.Contains(terminal.ToString()))
        //                            throw new LocalException("TransferToIban does not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    }
        //                    else
        //                    {
        //                        throw new LocalException("TransferToIban does not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    }
        //                }

        //                if (!FUtility.IsShebaValid(iban)) throw new LocalException("Destination Iban Number format is wrong", MessageText.INVALID_IBAN_INFORMATION, MessageResult.InvalidIban, "DesIban", iban);

        //                accInformationMessage = new CardInformationMessage(MessageCode.GetIbanInfo)
        //                {
        //                    CardNumber = cardnumber,
        //                    DestinationCardNum = iban,
        //                    Languange = language.ToString(),
        //                    IP = clientIP,
        //                    Email = eMail,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    TerminalCode = terminalId,
        //                    MerchantCode = merchantId,
        //                };
        //                responseMessage = (AccountInformationRM)MessageManager.Send(accInformationMessage);
        //                result.SeqNumber = accInformationMessage.SeqCounter;
        //                result.TransDate = accInformationMessage.TransactionDate;
        //                result.RefrenceNumber = accInformationMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(accInformationMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                if (merchantId != 0 && terminalId != 0)
        //                {
        //                    accInformationMessage.MerchantCode = merchantId;
        //                    accInformationMessage.TerminalCode = terminalId;
        //                }


        //                if (!string.IsNullOrEmpty(accInformationMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)accInformationMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(accInformationMessage.TransactionDate),
        //                        SeqCounter = accInformationMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)accInformationMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalId != 0 ? terminalId : Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)accInformationMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = accInformationMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)accInformationMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalId != 0 ? terminalId : Settings.MyTerminalID,
        //                    };

        //                var tranDetail = new TransactionDetail(transaction)
        //                {
        //                    DestinationAccNum = iban,
        //                    MerchantCode = Settings.MerchandCode,
        //                    TerminalCode = Settings.TerminalCode,
        //                    AppName = accInformationMessage.AppName,
        //                    PhoneNumber = accInformationMessage.CardHolderMobileNo
        //                };

        //                Utility.SetTransactionToDB(transaction, tranDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetIbanInformation");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("DestIban", iban);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", accInformationMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", accInformationMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", accInformationMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", accInformationMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                    ex.Data.SafeAdd("DestIban", iban);
        //                }
        //                logger.LogError(ex, "Adding IbanInformation Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.Result = MessageResult.Success;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //                result.ResultData = responseMessage.Name ?? "";
        //            }
        //            else
        //            {
        //                result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //                result.Result = MessageResult.NoResponse;
        //            }
        //            logger.LogInformation("Get IbanInformation Function for " + iban + " Iban is finished");
        //            return result;
        //        }

        //        //**** ------  BillPayments Methods ------ ****//
        //        public ActionResult BillPaymentAction(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string billIdentificationArg, string paymentIdentificationArg, string email, string mobile, string clientIP, ulong loadCard, int merchantID, int terminalID, decimal amount, string track2, string pinBlock, long invoiceUID, bool isUndefinedBill, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string transactionId = "", Int64? batchNumber = null, string transactionDate = "", int seqCounter = 0, int destCommandID = 0, string appName = null)
        //        {
        //            logger.LogInformation($"Bill Payment Function is started for cardnumber: {cardnumber.ToCardNumDisplayFormat()}, with request of clientIP: {clientIP}, billIdentificationArg: {billIdentificationArg}, paymentIdentificationArg: {paymentIdentificationArg}, loadCard: {loadCard}, ModernTerminal: {terminal}, invoiceUID: {invoiceUID}, transactionDate:{transactionDate}, seqCounter:{seqCounter}, destCommandID:{destCommandID}, cardHolderMobileNo: {mobile}.");
        //            ActionResult result = new ActionResult(), reverseResult = new ActionResult();

        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            BillPay billPay = null;
        //            BillPaymentRM responseMessage = null;
        //            BillPaymentMessage billPaymentMessage = null;
        //            Invoice thisInvoice = null;
        //            long? invUID = invoiceUID == 0 ? (long?)null : invoiceUID;
        //            GatewayDBDataContext db = null;

        //            try
        //            {
        //                language.Set();
        //                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
        //                {
        //                    merchantID = Settings.MobileMerchantId;
        //                    terminalID = Settings.MobileTerminalId;
        //                }

        //                if (billIdentificationArg.Length > Settings.BillIdMaxLength || paymentIdentificationArg.Length > Settings.PayIdMaxLength)
        //                    throw new LocalException("billID or payId is more than 13 digits", Messages.IncorrectBillPayId);

        //                ClientAuth(transactionId);

        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(language, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message);
        //                    }
        //                }

        //                if (!string.IsNullOrEmpty(track2) && !string.IsNullOrEmpty(pinBlock))
        //                {
        //                    if (!Utility.CheckTranck2(track2))
        //                        throw new LocalException("Invalid track2 ", Messages.NotApproval);
        //                    cardnumber = track2.ToSafeString().Split('=')[0];
        //                }
        //                else
        //                {
        //                    if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal))
        //                        throw new LocalException("Invalid card information", Messages.NotApproval, MessageResult.IncorrectCardNumber);
        //                }

        //                if (cardnumber.IsShetabCard())
        //                {
        //                    string[] validList = Settings.BillPaymentAccessList.ToSafeString().Split(',');
        //                    if (!validList.Contains(terminal.ToString()))
        //                        throw new LocalException("BillPayment does not allowed on this card", Messages.ServiceNotAllowedOnCard, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());

        //                }

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", Messages.UnknownError, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                if (!isUndefinedBill)
        //                    amount = long.Parse(paymentIdentificationArg.Substring(0, paymentIdentificationArg.Length - 5) + "000");

        //                db = ConnectionFactory.GetDBCon();

        //                if (invoiceUID != 0)
        //                {
        //                    thisInvoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                    if (thisInvoice == null) throw new LocalException("Invoice not found", Messages.InvoiceNotFind, "invoiceUID", invoiceUID.ToSafeString());

        //                }

        //                string bankId = string.Empty;
        //                if (merchantID != 0)
        //                {
        //                    Merchant merchant = db.Merchants.FirstOrDefault(merch => merch.MerchID == merchantID);
        //                    if (merchant == null) throw new LocalException("merchant does not exist", Messages.MerchantDoseNotExists, "merchID", merchantID.ToSafeString());
        //                    bankId = merchant.BankCode.ToSafeString();
        //                    logger.LogInformation(string.Format("bankId : {0} , Merchant : {1} .", bankId.ToSafeString(), merchantID.ToSafeString()));
        //                }


        //                billPaymentMessage = new BillPaymentMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Track2 = track2,
        //                    PinBlock = pinBlock,
        //                    BillIdentificationNum = billIdentificationArg,
        //                    PaymentIdentificationNum = paymentIdentificationArg,
        //                    IP = clientIP.Contains('#') ? clientIP.Substring(0, clientIP.IndexOf('#')) : clientIP,
        //                    Email = email,
        //                    Amount = amount,
        //                    ModernTerminalType = terminal,
        //                    BankId = bankId,
        //                    DestCommandID = destCommandID,
        //                    AppName = appName,
        //                    CardHolderMobileNo = mobile
        //                };

        //                if (Settings.SetSeqNumberTranDateByCaller)
        //                {
        //                    if (!string.IsNullOrEmpty(transactionDate) && seqCounter != 0)
        //                    {
        //                        ValidateCustomTrxDate(transactionDate, language);

        //                        billPaymentMessage.TransactionDate = Utility.ToFormatedString(Convert.ToDateTime(transactionDate));
        //                        billPaymentMessage.SeqCounter = seqCounter;
        //                    }
        //                }

        //                if (isUndefinedBill || (merchantID != 0 && terminalID != 0))
        //                {
        //                    billPaymentMessage.MerchantCode = merchantID;
        //                    billPaymentMessage.TerminalCode = terminalID;
        //                }

        //                responseMessage = (BillPaymentRM)MessageManager.Send(billPaymentMessage);
        //                result.SeqNumber = billPaymentMessage.SeqCounter;
        //                result.TransDate = billPaymentMessage.TransactionDate;
        //                if (terminal == ModernTerminal.Finix)
        //                    result.RefrenceNumber = billPaymentMessage.ReferenceNumber;
        //                else
        //                    result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(billPaymentMessage.ReferenceNumber)) : billPaymentMessage.ReferenceNumber;

        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(billPaymentMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;
        //                if (responseMessage != null)
        //                    result.ResultData = responseMessage.UnqReferenceNumber;

        //                if (responseMessage != null)
        //                {
        //                    if (responseMessage.MainResult == MessageResult.Success)
        //                    {
        //                        result.IsSuccess = true;
        //                        result.Message = responseMessage.ResultMessage;

        //                        result.SeqNumber = billPaymentMessage.SeqCounter;
        //                        result.TransDate = billPaymentMessage.TransactionDate;
        //                        //result.RefrenceNumber = billPaymentMessage.ReferenceNumber;
        //                        if (thisInvoice != null)
        //                        {
        //                            thisInvoice.TransactionDate = Convert.ToDateTime(billPaymentMessage.TransactionDate);
        //                            thisInvoice.VerificationState = thisInvoice.Terminal.TwoStep ? (int)PaymentVerification.VerifySuspend : (int)PaymentVerification.Verified;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        result.Message = responseMessage.ResultMessage;//responseMessage.ResultMessage;
        //                        if (thisInvoice != null)
        //                            thisInvoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                    }
        //                }
        //                else
        //                {
        //                    result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);
        //                    if (thisInvoice != null)
        //                        thisInvoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                }

        //                if (!string.IsNullOrEmpty(billPaymentMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)billPaymentMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(billPaymentMessage.TransactionDate),
        //                        SeqCounter = billPaymentMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)billPaymentMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        InvoiceUID = invUID,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalID != 0 ? terminalID : Settings.MyTerminalID,
        //                        UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                    };
        //                    if (!isUndefinedBill)
        //                        billPay = new BillPay
        //                        {
        //                            TransactionDate = Convert.ToDateTime(billPaymentMessage.TransactionDate),
        //                            ReferenceNumber = (int)billPaymentMessage.ReferenceNumber,
        //                            BillIdentification = billIdentificationArg,
        //                            PaymentIdentification = paymentIdentificationArg,
        //                            Transaction = transaction,
        //                            BatchNumber = batchNumber
        //                        };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)billPaymentMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = billPaymentMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)billPaymentMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        InvoiceUID = invUID,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalID != 0 ? terminalID : Settings.MyTerminalID,
        //                        TransactionId = transactionId == "" ? null : transactionId
        //                    };
        //                    if (!isUndefinedBill)
        //                        billPay = new BillPay
        //                        {
        //                            ReferenceNumber = (int)billPaymentMessage.ReferenceNumber,
        //                            TransactionDate = transaction.TransactionDate,
        //                            BillIdentification = billIdentificationArg,
        //                            PaymentIdentification = paymentIdentificationArg,
        //                            Transaction = transaction,
        //                            BatchNumber = batchNumber
        //                        };
        //                }
        //                transaction.DestCommandID = destCommandID;
        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantID,
        //                    TerminalCode = terminalID,
        //                    AppName = billPaymentMessage.AppName,
        //                    PhoneNumber = billPaymentMessage.CardHolderMobileNo
        //                };

        //                if (invoiceUID != 0)
        //                {
        //                    if (!string.IsNullOrEmpty(transactionId))
        //                        db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                    db.Transactions.InsertOnSubmit(transaction);
        //                    if (!isUndefinedBill)
        //                        db.BillPays.InsertOnSubmit(billPay);

        //                    db.TransactionDetails.InsertOnSubmit(transDetail);
        //                    db.SubmitChanges();
        //                }
        //                else
        //                {
        //                    var setTransToDBRes = Utility.SetTransactionToDB(transaction, transDetail, transactionId, null, !isUndefinedBill ? billPay : null);
        //                    if (!setTransToDBRes && result.IsSuccess)
        //                    {
        //                        result.IsSuccess = !reverseResult.IsSuccess;
        //                        result.Message = MessageText.UNKNOWN_ERROR;
        //                    }
        //                }

        //                logger.LogInformation("BillPaymentAction -> try section finished without exception.");
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "BillPayment Function");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", transaction.MaskedCardNumber);
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                    ex.Data.SafeAdd("BillPayInsertCommand", GetBillPayInsertCommand(billPay));
        //                    ex.Data.SafeAdd("DestCommandID", transaction.DestCommandID);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", billPaymentMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", billPaymentMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", billPaymentMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", billPaymentMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding Billpayment Transaction");

        //                #region Retry

        //                if (result.IsSuccess && ex is SqlException)
        //                {
        //                    try
        //                    {
        //                        logger.LogInformation("BillPaymentAction -> Retrying to SubmitChanges...");
        //                        db.SubmitChanges();
        //                        logger.LogInformation("BillPaymentAction -> Retrying finished successfuly.");
        //                    }
        //                    catch (Exception exp)
        //                    {
        //                        logger.LogError(exp, "BillPaymentAction -> error in retrying of saving transaction");

        //                        reverseResult = SendReverse(billPaymentMessage.ReferenceNumber, billPaymentMessage.SeqCounter, Convert.ToDateTime(billPaymentMessage.TransactionDate), cardnumber, terminal,
        //                            (int)billPaymentMessage.Code, (int)billPaymentMessage.MerchantCode, billPaymentMessage.TerminalCode, clientIP, billPaymentMessage.Amount, invoiceUID, string.Empty, 0);

        //                        if (reverseResult.IsSuccess)
        //                        {
        //                            logger.LogInformation(string.Format("OnException --> bill successfully reversed. invoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                            if (thisInvoice != null)
        //                            {
        //                                try
        //                                {
        //                                    thisInvoice.VerificationState = (int)PaymentVerification.SystemError;
        //                                    db.SubmitChanges();
        //                                    logger.LogInformation(string.Format("Update PaymentVerification.SystemError finished successfully InvoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                                }
        //                                catch (ChangeConflictException exc)
        //                                {
        //                                    logger.LogError(exc, "BillPaymentAction");
        //                                    LogChangeConflictExceptions(db.ChangeConflicts, exc);
        //                                    db.SubmitChanges();
        //                                    db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
        //                                }
        //                                catch (Exception exc)
        //                                {
        //                                    logger.LogError(exc, "!!!!!!! NotInsertedBillPayment, error in update PaymentVerification.SystemError on invoice why?????!!!!!!");
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            logger.LogError(string.Format("Attention !!!!!! SendReverse was not successful. ReferenceNumber:{0}, TransactionDate:{1} ", billPaymentMessage.ReferenceNumber, billPaymentMessage.TransactionDate));
        //                            logger.LogInformation("inserting transaction for reverse");
        //                            JobManager.AddToReverseTransactionJob(billPaymentMessage.ReferenceNumber, Convert.ToDateTime(billPaymentMessage.TransactionDate));
        //                        }

        //                        result.IsSuccess = !reverseResult.IsSuccess;
        //                        result.Message = MessageText.UNKNOWN_ERROR;
        //                    }
        //                }

        //                #endregion

        //                if (ex is ChangeConflictException)
        //                {
        //                    logger.LogError("ChangeConflictException occured in BillPaymentAction. Trying to resolve ...");
        //                    LogChangeConflictExceptions(db.ChangeConflicts, ex);
        //                    db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
        //                    db.SubmitChanges();
        //                    logger.LogInformation("ChangeConflictException in BillPaymentAction resolved successfuly.");
        //                }
        //            }

        //            logger.LogInformation("Bill Payment Function for " + cardnumber.ToCardNumDisplayFormat() + " is finished");
        //            return result;
        //        }

        //        private static void LogChangeConflictExceptions(ChangeConflictCollection conflicts, Exception ex)
        //        {
        //            int counter = 1;
        //            foreach (ObjectChangeConflict cc in conflicts)
        //            {
        //                var memberConflicts = cc.MemberConflicts;

        //                foreach (MemberChangeConflict conflict in memberConflicts)
        //                {
        //                    var name = conflict.Member.Name;
        //                    var currentValue = conflict.CurrentValue.ToSafeString();
        //                    var dbValue = conflict.DatabaseValue.ToSafeString();

        //                    logger.LogInformation("Conflict number " + counter++ + " MemberName - currentValue - dbValue :" + name + " - " + currentValue + " - " + dbValue);
        //                }
        //            }
        //        }

        //        public ActionResult UndefinedBillPayment(int merchantCode, int terminalCode, string billID, string paymentID, decimal amount, string track2, string pinBlock, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, long invoiceUID, string email, string mobile, string clientIP, ulong loadCard, ModernTerminal terminal, string transactionId)
        //        {
        //            return BillPaymentAction(cardnumber, pin2, cvv2, expireMonth, expireYear, billID, paymentID, email, mobile, clientIP, loadCard, merchantCode, terminalCode, amount, track2, pinBlock, invoiceUID, true, terminal, UiLanguages.Fa, transactionId);
        //        }

        //        public ActionResult BillPayment(int merchantCode, int terminalCode, long invoiceUID, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string billIdentificationArg, string paymentIdentificationArg, string email, string mobile, string clientIP, ulong loadCard, ModernTerminal terminal, string transactionId, string transactionDate, int seqCounter, int destCommandID = 0)
        //        {
        //            return BillPaymentAction(cardnumber, pin2, cvv2, expireMonth, expireYear, billIdentificationArg,
        //                                     paymentIdentificationArg, email, mobile, clientIP, loadCard, merchantCode, terminalCode, 0, string.Empty,
        //                                     string.Empty, invoiceUID, false, terminal, UiLanguages.Fa, transactionId, null, transactionDate, seqCounter, destCommandID);
        //        }

        //        public ActionResult BillPaymentByLanguage(int merchantCode, int terminalCode, long invoiceUID, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string billIdentificationArg, string paymentIdentificationArg, string email, string mobile, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, Int64? batchNumber = null)
        //        {
        //            return BillPaymentAction(cardnumber, pin2, cvv2, expireMonth, expireYear, billIdentificationArg,
        //                                     paymentIdentificationArg, email, mobile, clientIP, loadCard, merchantCode, terminalCode, 0, string.Empty,
        //                                     string.Empty, invoiceUID, false, terminal, language, "", batchNumber);
        //        }

        //        public ActionResult MultiBillPayment(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, BillInfo[] billInfos, long invoiceUID, string email, string mobile, string clientIP, ulong loadCard, ModernTerminal terminal)
        //        {
        //            return MultiBillPaymentByLanguage(merchantCode, terminalCode, cardnumber, pin2, cvv2, expireMonth, expireYear, billInfos, invoiceUID, email, mobile, clientIP, loadCard, terminal, UiLanguages.Fa);
        //        }

        //        public ActionResult MultiBillPaymentByLanguage(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, BillInfo[] billInfos, long invoiceUID, string email, string mobile, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language)
        //        {
        //            logger.LogInformation(string.Format("Try to MultiBillPayment Function for cardnumber: {0}, invoiceUID: {1}, with request of clientIP: {2}, ModernTerminal: {3} ", cardnumber.ToCardNumDisplayFormat(), invoiceUID, clientIP, terminal));

        //            ActionResult result = new ActionResult();
        //            resultObj resultObj = new resultObj();
        //            Invoice invoice = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();


        //            try
        //            {
        //                language.Set();
        //                ClientAuth();
        //                Int64? batchNumber = CacheManagerBatchBillNumber.Next();// Utility.GetNewBatchBillNumber();//Redis Change    
        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", Messages.NotApproval, MessageResult.IncorrectCardNumber, terminalCode, merchantCode);

        //                if (invoiceUID != 0)
        //                {
        //                    invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                    ActionResult actionResult = CheckInvoiceState(invoice);
        //                    if (!actionResult.IsSuccess)
        //                        throw new LocalException("Invoice is not ok", actionResult.Message);

        //                    resultObj.transactionReferenceID = invoiceUID.ToString();
        //                    resultObj.invoiceNumber = invoice.InvoiceNumber;
        //                    resultObj.invoiceDate = invoice.InvoiceDate;
        //                    resultObj.merchantCode = invoice.MerchID;
        //                    resultObj.terminalCode = invoice.TermID;
        //                    resultObj.action = ((int)MessageCode.BillPayment).ToString();
        //                    merchantCode = invoice.MerchID;
        //                    terminalCode = invoice.TermID;
        //                }
        //                resultObj.result = false;
        //                billResult billResult;
        //                List<billResult> billResults = new List<billResult>();

        //                for (int i = 0; i < billInfos.Length; i++)
        //                {
        //                    billResult = new billResult();
        //                    ActionResult thisBillResult = BillPaymentByLanguage(merchantCode, terminalCode, invoiceUID, cardnumber, pin2, cvv2,
        //                                                          expireMonth, expireYear, billInfos[i].BillId,
        //                                                          billInfos[i].PaymentId, email, mobile, clientIP, loadCard,
        //                                                          terminal, language, batchNumber);

        //                    logger.LogInformation(string.Format("BillPayment Transaction result with number of {0} is {1},refrenceNumber {2} ", (i + 1), thisBillResult.IsSuccess, thisBillResult.RefrenceNumber));
        //                    billResult.traceNumber = thisBillResult.SeqNumber;
        //                    billResult.transactionDate = thisBillResult.TransDate;
        //                    billResult.referenceNumber = thisBillResult.RefrenceNumber;
        //                    billResult.unqReferenceNumber = thisBillResult.ResultData.ToSafeLong();
        //                    billResult.billID = billInfos[i].BillId;
        //                    billResult.paymentID = billInfos[i].PaymentId;
        //                    billResult.ID = i;
        //                    billResult.result = thisBillResult.IsSuccess;
        //                    billResult.message = thisBillResult.Message;
        //                    billResults.Add(billResult);

        //                    if (thisBillResult.IsSuccess)
        //                        resultObj.result = true;
        //                    else
        //                    {
        //                        logger.LogInformation(string.Format("BillPayment Transaction with number of {0} and refrenceNumber of {1} was not successfull", (i + 1), thisBillResult.RefrenceNumber));
        //                        if (!(thisBillResult.Result == MessageResult.Success || thisBillResult.Result == MessageResult.NotSend ||
        //                                thisBillResult.Result == MessageResult.NoResponse || thisBillResult.Result == MessageResult.Null ||
        //                                thisBillResult.Result == MessageResult.Unknown || thisBillResult.Result == MessageResult.InternalError ||
        //                                thisBillResult.Result == MessageResult.TimeOut))
        //                        {
        //                            for (int j = i + 1; j < billInfos.Length; j++)
        //                            {
        //                                billResult = new billResult();
        //                                billResult.billID = billInfos[j].BillId;
        //                                billResult.paymentID = billInfos[j].PaymentId;
        //                                billResult.result = false;
        //                                billResult.message = Messages.PreviousErrorStopedOperation.Message;
        //                                billResult.transactionDate = thisBillResult.TransDate;
        //                                billResult.ID = j;
        //                                billResults.Add(billResult);
        //                            }
        //                            break;
        //                        }
        //                    }
        //                }

        //                if (invoice != null)
        //                {
        //                    if (resultObj.result)
        //                        invoice.VerificationState = invoice.Terminal.TwoStep ? (int)PaymentVerification.VerifySuspend : (int)PaymentVerification.Verified;
        //                    else
        //                        invoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                }

        //                resultObj.billResults = billResults;
        //                resultObj.resultMessage = Messages.EndOfOperation.Message;
        //                db.SubmitChanges();
        //            }
        //            catch (ChangeConflictException ex)
        //            {
        //                logger.LogWarning("ChangeConflictException occured in MultiBillPayment. Trying to resolve ...");

        //                LogChangeConflictExceptions(db.ChangeConflicts, ex);
        //                logger.LogWarning(ex, "MultiBillPayment");

        //                db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
        //                db.SubmitChanges();
        //                logger.LogInformation("ChangeConflictException in MultiBillPayment resolved successfuly.");
        //            }
        //            catch (LocalException ex)
        //            {
        //                resultObj.result = false;
        //                resultObj.resultMessage = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "MultiBillPayment Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                resultObj.resultMessage = Messages.UnknownError.Message;
        //                ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("ClinetIP", clientIP);
        //                logger.LogError(ex, "MultiBillPayment Function");
        //            }
        //            result.IsSuccess = resultObj.result;
        //            result.Message = Convert.ToBase64String(Encoding.UTF8.GetBytes(resultObj.ToXML(MessageCode.BillPayment)));
        //            result.ResultData = (resultObj)resultObj;
        //            //result.ObjArray = new object[1];
        //            //result.ObjArray[0] = batchNumber;

        //            logger.LogInformation(string.Format("End of MultiBillPayment Function for cardnumber: {0}, invoiceUID: {1}, with request of clientIP: {2}, ModernTerminal: {3} ", cardnumber.ToCardNumDisplayFormat(), invoiceUID, clientIP, terminal));
        //            return result;
        //        }

        //        public ActionResult GlobalBillPayment(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string onlineBillRef, decimal amount, long authorizeRefrenceNum, int company, string email, string clientIP, ulong loadCard, ModernTerminal terminal, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("GlobalBillPayment function for {0} cardNumber and {1} onlineBillRef with request of {2} clientIP is started", cardnumber.ToCardNumDisplayFormat(), onlineBillRef, clientIP));
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            OnlineBillRM responseMessage = null;
        //            OnlineBillMessage OnlineBillMessage = null;
        //            try
        //            {
        //                ClientAuth();
        //                OnlineBillMessage = new OnlineBillMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    Amount = amount,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    OnlineBillRef = onlineBillRef,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    Company = company,
        //                    AppName = appName
        //                };
        //                if (authorizeRefrenceNum != -1)
        //                {
        //                    OnlineBillMessage.ReferenceNumber =
        //                        authorizeRefrenceNum;
        //                }
        //                responseMessage = (OnlineBillRM)MessageManager.Send(OnlineBillMessage);
        //                result.SeqNumber = OnlineBillMessage.SeqCounter;
        //                result.TransDate = OnlineBillMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(OnlineBillMessage.ReferenceNumber)) : OnlineBillMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(OnlineBillMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(OnlineBillMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)OnlineBillMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(OnlineBillMessage.TransactionDate),
        //                        SeqCounter = OnlineBillMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)OnlineBillMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)OnlineBillMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = OnlineBillMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)OnlineBillMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = OnlineBillMessage.MerchantCode,
        //                    TerminalCode = OnlineBillMessage.TerminalCode,
        //                    OnlineBillRef = onlineBillRef,
        //                    Company = company,
        //                    AppName = OnlineBillMessage.AppName
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();


        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GlobalBillPayment");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("OnlineBillRef", onlineBillRef);
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("InsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", OnlineBillMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", OnlineBillMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", OnlineBillMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", OnlineBillMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", amount);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding GlobalBillPayment Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = OnlineBillMessage.SeqCounter;
        //                    result.TransDate = OnlineBillMessage.TransactionDate;
        //                    //result.RefrenceNumber = OnlineBillMessage.ReferenceNumber;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("GlobalBillPayment function for " + cardnumber.ToCardNumDisplayFormat() + " cardNumber is finished");
        //            return result;
        //        }

        //        public ActionResult PrepareGlobalBillPayment(string onlineBillRef, decimal amount, string email, int company, string clientIP, ulong loadCard, ModernTerminal terminal, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("PrepareGlobalBillPayment for {0} onlineBillRef with request of {1} clientIP is started", onlineBillRef, clientIP));
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            PrepareOnlineBillRM responseMessage = null;
        //            PrepareOnlineBillMessage prepareOnlineBillMessage = null;
        //            DataTable dt = new DataTable();
        //            DataRow dr;
        //            string cardnumber = Settings.GBCardNumber;
        //            string pin2 = Settings.GBPin2;
        //            string cvv2 = Settings.GBCvv2;
        //            string expireMonth = Settings.GBExpireMonth;
        //            string expireYear = Settings.GBExpireYear;
        //            dt.Columns.Add("Description", typeof(string));
        //            dt.Columns.Add("Amount", typeof(decimal));
        //            dt.Columns.Add("OnlineBillRef", typeof(string));

        //            try
        //            {
        //                ClientAuth();
        //                prepareOnlineBillMessage = new PrepareOnlineBillMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    Amount = amount,
        //                    ExpireMonth = expireMonth,
        //                    ExpireYear = expireYear,
        //                    OnlineBillRef = onlineBillRef,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    Company = company,
        //                    AppName = appName
        //                };
        //                responseMessage = (PrepareOnlineBillRM)MessageManager.Send(prepareOnlineBillMessage);
        //                result.SeqNumber = prepareOnlineBillMessage.SeqCounter;
        //                result.TransDate = prepareOnlineBillMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(prepareOnlineBillMessage.ReferenceNumber)) : prepareOnlineBillMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(prepareOnlineBillMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(prepareOnlineBillMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)prepareOnlineBillMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(prepareOnlineBillMessage.TransactionDate),
        //                        SeqCounter = prepareOnlineBillMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)prepareOnlineBillMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""
        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)prepareOnlineBillMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = prepareOnlineBillMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)prepareOnlineBillMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = prepareOnlineBillMessage.MerchantCode,
        //                    TerminalCode = prepareOnlineBillMessage.TerminalCode,
        //                    OnlineBillRef = onlineBillRef,
        //                    Company = company,
        //                    AppName = prepareOnlineBillMessage.AppName,
        //                    PhoneNumber = prepareOnlineBillMessage.CardHolderMobileNo
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "PrepareGlobalBillPayment");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("OnlineBilRef", onlineBillRef);
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", prepareOnlineBillMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", prepareOnlineBillMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", prepareOnlineBillMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", prepareOnlineBillMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", amount);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding PrepareGlobalBillPayment Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = prepareOnlineBillMessage.SeqCounter;
        //                    result.TransDate = prepareOnlineBillMessage.TransactionDate;
        //                    //result.RefrenceNumber = prepareOnlineBillMessage.ReferenceNumber;
        //                    dr = dt.NewRow();
        //                    dr["Description"] = responseMessage.Description;
        //                    dr["Amount"] = responseMessage.Amount;
        //                    dr["OnlineBillRef"] = responseMessage.OnlineBillRef;
        //                    dt.Rows.Add(dr);

        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            DataSet ds = new DataSet();
        //            ds.Tables.Add(dt);
        //            result.ResultLists = ds;
        //            logger.LogInformation("PrepareGlobalBillPayment function for " + cardnumber.ToCardNumDisplayFormat() + " cardNumber is finished");
        //            return result;
        //        }

        //        public ActionResult GlobalBillTracking(string onlineBillRef, decimal amount, int company, string email, string clientIP, ModernTerminal terminal, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("GlobalBillTracking function for {0} onlineBillRef with request of {1} clientIP is started", onlineBillRef, clientIP));
        //            ActionResult result = new ActionResult();
        //            Transaction transaction = null;
        //            OnlineBillTrackingRM responseMessage = null;
        //            OnlineBillTrackingMessage onlineBillTrackingMessage = null;
        //            DataTable dt = new DataTable();
        //            DataRow dr;
        //            string cardnumber = Settings.GBCardNumber;
        //            string pin2 = Settings.GBPin2;
        //            string cvv2 = Settings.GBCvv2;
        //            string expireMonth = Settings.GBExpireMonth;
        //            string expireYear = Settings.GBExpireYear;
        //            dt.Columns.Add("Description", typeof(string));
        //            dt.Columns.Add("Amount", typeof(decimal));
        //            dt.Columns.Add("OnlineBillRef", typeof(string));
        //            dt.Columns.Add("Status", typeof(string));

        //            try
        //            {
        //                ClientAuth();

        //                onlineBillTrackingMessage = new OnlineBillTrackingMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    Amount = amount,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    OnlineBillRef = onlineBillRef,
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    Company = company,
        //                    AppName = appName
        //                };
        //                responseMessage = (OnlineBillTrackingRM)MessageManager.Send(onlineBillTrackingMessage);
        //                result.SeqNumber = onlineBillTrackingMessage.SeqCounter;
        //                result.TransDate = onlineBillTrackingMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(onlineBillTrackingMessage.ReferenceNumber)) : onlineBillTrackingMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(onlineBillTrackingMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(onlineBillTrackingMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)onlineBillTrackingMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(onlineBillTrackingMessage.TransactionDate),
        //                        SeqCounter = onlineBillTrackingMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)onlineBillTrackingMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)onlineBillTrackingMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = onlineBillTrackingMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)onlineBillTrackingMessage.Code,
        //                        Result = -2,
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = onlineBillTrackingMessage.MerchantCode,
        //                    TerminalCode = onlineBillTrackingMessage.TerminalCode,
        //                    OnlineBillRef = onlineBillRef,
        //                    Company = company,
        //                    AppName = onlineBillTrackingMessage.AppName,
        //                    PhoneNumber = onlineBillTrackingMessage.CardHolderMobileNo
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GlobalBillTracking");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("OnlineBillRef", onlineBillRef);
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", onlineBillTrackingMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", onlineBillTrackingMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", onlineBillTrackingMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", onlineBillTrackingMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", amount);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding GlobalBillTracking Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = onlineBillTrackingMessage.SeqCounter;
        //                    result.TransDate = onlineBillTrackingMessage.TransactionDate;
        //                    //result.RefrenceNumber = onlineBillTrackingMessage.ReferenceNumber;
        //                    dr = dt.NewRow();
        //                    dr["Description"] = responseMessage.Description;
        //                    dr["Amount"] = responseMessage.Amount;
        //                    dr["OnlineBillRef"] = responseMessage.OnlineBillRef;
        //                    dr["Status"] = responseMessage.OnlineBillPaymentStatus;
        //                    dt.Rows.Add(dr);

        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            DataSet ds = new DataSet();
        //            ds.Tables.Add(dt);
        //            result.ResultLists = ds;
        //            logger.LogInformation("GlobalBillTracking for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber is finished");
        //            return result;
        //        }

        //        public ActionResult RegisterBillInvoice(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string signature, string clientIP, ModernTerminal terminal, string base64BillList, long parentLogId)
        //        {
        //            ActionResult result = new ActionResult();
        //            ActionResult billPayList;
        //            logger.LogInformation(string.Format("try to register bill invoice for {0} merchantID", merchantCode));
        //            try
        //            {
        //                ClientAuth();

        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#{6}#{7}#{8}#", merchantCode, terminalCode, invoiceNumber, invoiceDate, amount, redirectAddress, action, timeStamp, base64BillList);
        //                var checkSignResult = InterGatewayCheckMerchantSignature(merchantCode, terminalCode, data, signature, terminal, LogActivityType.RegisterBillInvoice, parentLogId);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, MessageResult.InternalError, "data", data, "signature", signature);
        //                //logger.LogInformation(string.Format("new valid merchant data is :{0} and sign is : {1}", data, signature));
        //                if (!(bool)((Terminal)checkSignResult.ResultData).AllowedBillPayment) throw new LocalException("MultiBillPayment for this merchant is not allowed", Messages.NotAllowedOperation, MessageResult.InternalError, terminalCode, merchantCode, "MerchantID", merchantCode, "TerminalID", terminalCode);
        //                if (action != "1001") throw new LocalException("Incorrect action : " + action, Messages.ActionNotRecognize, MessageResult.InternalError, terminalCode, merchantCode);// action from enum

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Invoice invoice = db.Invoices.Where(inv => inv.InvoiceNumber == invoiceNumber &&
        //                                                           inv.InvoiceDate == invoiceDate && inv.MerchID == merchantCode &&
        //                                                           inv.TermID == terminalCode).FirstOrDefault();

        //                if (invoice != null && invoice.TimeStamp.CompareTo(timeStamp) >= 0) throw new LocalException("an out date invoice", Messages.StampOutDated, MessageResult.InternalError, terminalCode, merchantCode, "invoice.TimeStamp", invoice.TimeStamp, "message timeStamp", timeStamp);
        //                if (invoice != null && invoice.Amount != amount) throw new LocalException("The invoice hase invalid amount", Messages.InvalidInvoiceAmount, MessageResult.InternalError, terminalCode, merchantCode, "invoice.Amount", invoice.Amount, "message Amount", amount);
        //                if (invoice != null) throw new LocalException("Duplicate Invoice", Messages.DuplicateInvoice, MessageResult.InternalError, terminalCode, merchantCode, "MerchantID", merchantCode, "TerminalID", terminalCode, "InvoceNumber", invoiceNumber);

        //                string billPaymentXml = Encoding.UTF8.GetString(Convert.FromBase64String(base64BillList));
        //                logger.LogInformation(string.Format("billPaymentXml is {0}", billPaymentXml));
        //                List<BillInfo> accList = Serializer.DeserializeObject<List<BillInfo>>(billPaymentXml.Replace("BillPaymentList", "ArrayOfBillInfo"));
        //                result.ObjArray = accList.ToArray();
        //                long sumOfBills = 0;
        //                foreach (BillInfo bill in accList)
        //                    sumOfBills += Utility.GetBillCost(bill.PaymentId);

        //                if (sumOfBills != amount) throw new LocalException("Invalid invoice amount", Messages.ActionNotRecognize, MessageResult.InternalError, terminalCode, merchantCode, "invoiceAmount", amount, "sumOfBillAmounts", sumOfBills);

        //                invoice = new Invoice
        //                {
        //                    InvoiceUID = DateTime.Now.Ticks,
        //                    InvoiceNumber = invoiceNumber,
        //                    InvoiceDate = invoiceDate,
        //                    Amount = amount,
        //                    MerchID = merchantCode,
        //                    TermID = terminalCode,
        //                    TimeStamp = timeStamp,
        //                    Signature = signature,
        //                    ClientIP = clientIP,
        //                    RedirectAddress = redirectAddress,
        //                    isMultiPayment = false,
        //                    IsChecked = false,
        //                    VerificationState = (int)PaymentVerification.InvoiceRegistered
        //                };
        //                MerchantAction mAction = new MerchantAction
        //                {
        //                    InvoiceUID = invoice.InvoiceUID,
        //                    Action = (int)MerchantAct.MultiBillPayment,
        //                    Data = base64BillList,
        //                    TimeStamp = timeStamp,
        //                    Signature = signature
        //                };
        //                db.Invoices.InsertOnSubmit(invoice);
        //                db.MerchantActions.InsertOnSubmit(mAction);
        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //                result.ResultData = invoice.Merchant.Name + "#" + invoice.InvoiceUID;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.Result = MessageResult.InternalError;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "RegisterBillInvoice", LogActivityType.RegisterBillInvoice, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("terminalCode", terminalCode);
        //                ex.Data.SafeAdd("redirectAddress", redirectAddress);
        //                ex.Data.SafeAdd("action", action);
        //                ex.Data.SafeAdd("timeStamp", timeStamp);
        //                ex.Data.SafeAdd("signature", signature);
        //                ex.Data.SafeAdd("base64billList", base64BillList);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                logger.LogError(ex, "RegisterBillInvoice", true, LogActivityType.RegisterBillInvoice, parentLogId);
        //                result.IsSuccess = false;
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            return result;
        //        }

        //        public ActionResult CheckBillCompany(string billID, ModernTerminal terminal)
        //        {
        //            return CheckBillCompanyByLanguage(billID, terminal, UiLanguages.Fa, 0);
        //        }

        //        public ActionResult CheckBillCompanyByLanguage(string billID, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, int merchantId = 0)
        //        {
        //            logger.LogInformation("Check Bill Company Function for " + billID + " is started");
        //            logger.LogInformation(string.Format("Start CheckBillCompanyByLanguage Check BillId :  {0} , merchantId : {1} , ModernTerminal : {2}", billID, merchantId.ToSafeString(), terminal.ToSafeString()));

        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                language.Set();
        //                if (!Utility.CheckDigitVerification(billID))
        //                    throw new LocalException("Invalid BillId", Messages.InvalidBillIdentification, MessageResult.IncorrectBillPayId, 0, 0, "methodName", MethodBase.GetCurrentMethod().Name);
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                string bankId = string.Empty;
        //                if (merchantId != 0)
        //                {
        //                    Merchant merchant = db.Merchants.FirstOrDefault(merch => merch.MerchID == merchantId);
        //                    if (merchant == null)
        //                        throw new LocalException("merchant does not exist", MessageText.GetMessageText(MessageText.MERCHANT_DOSE_NOT_EXISTS_CODE, language), "merchID", merchantId);
        //                    bankId = merchant.BankCode.ToSafeString();
        //                    logger.LogInformation(string.Format("bankId : {0} , Merchant : {1} .", bankId.ToSafeString(), merchantId.ToSafeString()));
        //                }
        //                ClientAuth();

        //                int length = billID.Length;
        //                int billKind = int.Parse(billID.Substring(length - 2, 1));
        //                int companyCode = int.Parse(billID.Substring(length - 5, 3));


        //                BillCompany company = new BillCompany();

        //                if (string.IsNullOrEmpty(bankId))
        //                {
        //                    company = db.BillCompanies.FirstOrDefault(comp => comp.BillKind == billKind && comp.ComCode == companyCode && comp.IsActive);
        //                }
        //                else
        //                {
        //                    company = db.BillCompanies.FirstOrDefault(comp => comp.BillKind == billKind && comp.ComCode == companyCode && comp.IsActive && comp.BankCode == bankId);
        //                }


        //                if (company != null)
        //                {
        //                    result.IsSuccess = true;
        //                    string propertyName = (language == UiLanguages.Fa ? "Name" : language.ToString() + "Name");
        //                    propertyName = (company.GetType().GetProperty(propertyName).GetValue(company, null) == null ? "Name" : propertyName);
        //                    result.Message = company.GetType().GetProperty(propertyName).GetValue(company, null).ToString();//company.Name;
        //                    result.Result = MessageResult.Success;
        //                }
        //                else
        //                {
        //                    result.Message = MessageText.INVALID_BILL_COMPANY;
        //                    result.Result = MessageResult.InvalidCompany;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "checkBillCompany");
        //            }
        //            logger.LogInformation("Check Bill Company Function is finished");
        //            return result;
        //        }

        //        public ActionResult CheckInsuredBillCompany(string billID, string payId, ModernTerminal terminal, int merchantId = 0)
        //        {
        //            logger.LogInformation($"Start CheckInsuredBillCompany Check BillId :  {billID} , merchantId : {merchantId} , ModernTerminal : {terminal} , PayId : {payId}");
        //            var finalResult = new ActionResult();
        //            try
        //            {
        //                if (billID.ToSafeString() == string.Empty)
        //                    throw new LocalException("billid is null or empty.", MessageText.INVALID_DATA);

        //                var resultBillCompany = CheckBillCompanyByLanguage(billID, terminal, UiLanguages.Fa, merchantId);

        //                if (resultBillCompany.IsSuccess)
        //                {

        //                    InsuredBillCompany insuredCompany = new InsuredBillCompany();
        //                    insuredCompany.ProviderName = resultBillCompany.Message;
        //                    finalResult.IsSuccess = true;

        //                    if (payId.ToSafeString() == string.Empty)
        //                        throw new LocalException("payId is null or empty.", MessageText.INVALID_DATA);

        //                    var insuredResult = GetShaparakInsuredPersonName(billID, payId);
        //                    if (insuredResult.IsSuccess == true)
        //                        insuredCompany.InsuredName = insuredResult.ResultData.ToSafeString();
        //                    finalResult.ResultData = insuredCompany;
        //                    finalResult.Result = MessageResult.Success;
        //                }
        //                else
        //                {
        //                    finalResult.Message = resultBillCompany.Message;//MessageText.INVALID_BILL_COMPANY;
        //                    finalResult.Result = resultBillCompany.Result;//MessageResult.InvalidCompany;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                finalResult.IsSuccess = false;
        //                finalResult.Result = ex.ResultCode;
        //                finalResult.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "CheckInsuredBillCompany");
        //            }
        //            catch (Exception ex)
        //            {
        //                finalResult.IsSuccess = false;
        //                finalResult.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogWarning(ex, "CheckInsuredBillCompany");
        //            }
        //            logger.LogInformation("Check Bill Company Function is finished");
        //            return finalResult;
        //        }

        //        //**** ------  Invoice Methods ------ ****//

        //        public ActionResult RegisterInvoice(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string signature, string clientIP, ModernTerminal terminal, string subPayments, string phoneNumber, string webSiteUrl, string billId, string paymentId, string chargeCompany, long parentLogId, string base64BillList, string irPrRecord, string docDescription, string cardHolderMobileNo)
        //        {
        //            return RegisterInvoiceBylanguage(invoiceNumber, invoiceDate, amount, merchantCode, terminalCode, redirectAddress, action, timeStamp, signature, clientIP, terminal, subPayments, phoneNumber, webSiteUrl, billId, paymentId, chargeCompany, parentLogId, base64BillList, irPrRecord, "", docDescription, cardHolderMobileNo, UiLanguages.Fa);
        //        }

        //        private void CheckMerchUrl(string url, Terminal terminal, long parentLogId)
        //        {

        //            if (!CheckWebSiteUrl(terminal.WebSiteUrl, url))
        //            {
        //                if (Settings.CheckMerchantWebSiteUrl && terminal.CheckDomain)
        //                    throw new LocalException("Merchant WebSiteUrl Invalid", Messages.MerchantUrlIsInvalid.FormatString(BanksManagement.CurrentBank.Name), MessageResult.InternalError, terminal.TermID, terminal.MerchID, "merchantCode", terminal.MerchID, "terminalCode", terminal.TermID, "webSiteUrl", url);

        //                logger.LogWarning(string.Format("Invalid merchant url detected. merchantID: {0},website: {1},registeredUrl: {2}", terminal.MerchID, url, terminal.WebSiteUrl), true, LogActivityType.RegisterInvoice, parentLogId);
        //            }

        //        }

        //        public ActionResult CheckMerchantUrl(string url, int terminalCode, int merchantCode, long parentLogId)
        //        {
        //            var res = new ActionResult();
        //            logger.LogInformation("Try to CheckMerchantUrl");
        //            try
        //            {
        //                ClientAuth();
        //                var dc = ConnectionFactory.GetDBCon();

        //                var terminal = dc.Terminals.SingleOrDefault(a => a.TermID == terminalCode && a.MerchID == merchantCode);
        //                if (terminal == null) throw new LocalException("Merchant or Terminal is unrecognized or not allowed", Messages.MerchantDoseNotExists, "MerchantCode", terminal.MerchID.ToSafeString(), "TerminalCode", terminal.TermID.ToSafeString());

        //                CheckMerchUrl(url, terminal, parentLogId);

        //                res = new ActionResult { IsSuccess = true, Message = Messages.SuccessResult.Message };
        //            }
        //            catch (LocalException ex)
        //            {
        //                res = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                res = new ActionResult { IsSuccess = false, Message = Messages.UnknownError.Message };
        //                logger.LogError(ex);
        //            }
        //            logger.LogInformation($"CheckMerchantUrl finished. res: {res}");

        //            return res;
        //        }

        //        public ActionResult RegisterInvoiceBylanguage(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string signature, string clientIP, ModernTerminal terminal, string subPayments, string phoneNumber, string webSiteUrl, string billId, string paymentId, string chargeCompany, long parentLogId, string base64BillList, string irPrRecord, string base64MuliPaymentData, string pidn, string mobile, UiLanguages language = UiLanguages.Fa, bool getInvoiceUid = false, string jsonData = null, string topupNumber = "")
        //        {
        //            logger.LogInformation(string.Format("RegisterInvoice Function is started invoiceNumber: {0}, invoiceDate: {1}, action: {2}, with request of clientIP: {3}, merchantCode: {4}, terminalCode: {5}, ModernTerminal: {6}, PhoneNumber: {7} : , mobile: {8}, topupNumber: {9}", invoiceNumber, invoiceDate, action, clientIP, merchantCode, terminalCode, terminal, phoneNumber, mobile, topupNumber));

        //            ActionResult result = new ActionResult();
        //            List<InvoiceSubPayment> insertList;
        //            BillInfo[] billListObjArrayResult = null;
        //            try
        //            {
        //                language.Set();
        //                ClientAuth();

        //                string data;
        //                if (string.IsNullOrWhiteSpace(jsonData))
        //                {
        //                    if (getInvoiceUid)
        //                        data = CreateValidationDataForQrCode(invoiceNumber, invoiceDate, amount, merchantCode,
        //                            terminalCode, action, timeStamp);
        //                    else
        //                        data = CreateValidationData(invoiceNumber, invoiceDate, amount, merchantCode, terminalCode,
        //                            redirectAddress, action, timeStamp, subPayments, phoneNumber, billId, paymentId,
        //                            chargeCompany, base64BillList, irPrRecord, base64MuliPaymentData, pidn, topupNumber);
        //                }
        //                else data = jsonData;

        //                var checkSignResult = Utility.CheckChannelSignature(data, merchantCode, terminalCode, signature, terminal, null, LogActivityType.RegisterInvoice, parentLogId, language);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, "terminalCode", terminalCode, "merchantCode", merchantCode, "data", data, "signature", signature);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Terminal thisterminal = checkSignResult.ResultData != null ? (Terminal)checkSignResult.ResultData : db.Terminals.SingleOrDefault(term => term.MerchID == merchantCode && term.TermID == terminalCode);
        //                //Terminal thisterminal = db.Terminals.SingleOrDefault(a=>a.TermID == terminalCode);
        //                if (thisterminal == null) throw new LocalException("Merchant or Terminal is unrecognized or not allowed", Messages.MerchantDoseNotExists, "MerchantCode", merchantCode.ToSafeString(), "TerminalCode", terminalCode.ToSafeString());

        //                if (!thisterminal.Enabled.ToSafeBool()) throw new LocalException("terminal is not enabled", Messages.NotAllowedOperation, "action", action);
        //                if (!Utility.IsValidAction(int.Parse(action))) throw new LocalException("Incorrect action : " + action, Messages.ActionNotRecognize, MessageResult.InternalError, terminalCode, merchantCode);
        //                if (!Utility.TerminalAllowedToThisAction(int.Parse(action), thisterminal)) throw new LocalException("not allowed operation", Messages.NotAllowedOperation, "action", action);

        //                if (int.Parse(action) == (int)MessageCode.MCITopup && thisterminal.TwoStep)
        //                    throw new LocalException("Twostep terminal is not allowed for topup", Messages.InvalidData, "MerchantCode", merchantCode.ToSafeString(), "TerminalCode", terminalCode.ToSafeString());

        //                if (int.Parse(action) == (int)MessageCode.MCITopup)
        //                    if (amount < Settings.MinTopupChargeAmount || amount > Settings.MaxTopupChargeAmount)
        //                        throw new LocalException("amount is not in valid range", Messages.InvalidInputAmount, "MerchantCode", merchantCode.ToSafeString(), "TerminalCode", terminalCode.ToSafeString());

        //                if (!string.IsNullOrEmpty(irPrRecord))
        //                {
        //                    var goodsData = irPrRecord.Substring(4);
        //                    var totalGoodsCount = irPrRecord.Substring(0, 4).ToSafeInt();

        //                    var goodsList = Enumerable.Range(0, goodsData.Length / 25).Select(i => goodsData.Substring(i * 25, 25));

        //                    decimal sumOfAmounts = 0, sumOfGoods = 0;

        //                    foreach (string goodsDetail in goodsList)
        //                    {
        //                        sumOfAmounts += goodsDetail.Substring(15).ToSafeDecimal();
        //                        sumOfGoods += goodsDetail.Substring(0, 2).ToSafeInt();
        //                    }

        //                    if (sumOfAmounts != amount) throw new LocalException("Invalid invoice amount", Messages.ActionNotRecognize, MessageResult.InternalError, terminalCode, merchantCode, "invoiceAmount", amount, "sumOfAmounts", sumOfAmounts);
        //                    if (sumOfGoods != totalGoodsCount) throw new LocalException("Total count and sum of details counts are not equal", Messages.ActionNotRecognize, MessageResult.InternalError, terminalCode, merchantCode, "sumOfGoods", sumOfGoods, "totalGoodsCount", totalGoodsCount);
        //                }

        //                string registeredMerchantUrl = thisterminal.WebSiteUrl;
        //                if (string.IsNullOrWhiteSpace(jsonData))
        //                    CheckMerchUrl(webSiteUrl, thisterminal, parentLogId);
        //                //if (!CheckWebSiteUrl(thisterminal.WebSiteUrl, webSiteUrl))
        //                //{
        //                //    if (Settings.CheckMerchantWebSiteUrl && thisterminal.CheckDomain)
        //                //        throw new LocalException("Merchant WebSiteUrl Invalid", Messages.MerchantUrlIsInvalid.FormatString(BanksManagement.CurrentBank.Name), MessageResult.InternalError, terminalCode, merchantCode, "merchantCode", merchantCode, "terminalCode", terminalCode, "webSiteUrl", webSiteUrl);

        //                //     logger.LogWarning(string.Format("Invalid merchant url detected. merchantID: {0},website: {1},registeredUrl: {2}", merchantCode, webSiteUrl, registeredMerchantUrl), true, LogActivityType.RegisterInvoice, parentLogId);
        //                //}

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Invoice invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceNumber == invoiceNumber &&
        //                                                           inv.InvoiceDate == invoiceDate && inv.MerchID == merchantCode &&
        //                                                           inv.TermID == terminalCode);
        //                if (invoice != null && invoice.VerificationState != (int)PaymentVerification.InvoiceRegistered) throw new LocalException("Paid invoice received", Messages.DuplicateInvoice, MessageResult.Unknown, terminalCode, merchantCode, "merchantCode", merchantCode, "verificationDtate", invoice.VerificationState);
        //                if (invoice != null && invoice.TimeStamp.CompareTo(timeStamp) >= 0) throw new LocalException("an out date invoice", Messages.StampOutDated, MessageResult.Unknown, terminalCode, merchantCode, "invoice.TimeStamp", invoice.TimeStamp, "message timeStamp", timeStamp);
        //                if (invoice != null && invoice.Amount != amount) throw new LocalException("The invoice hase invalid amount", Messages.InvalidInvoiceAmount, MessageResult.Unknown, terminalCode, merchantCode, "invoice.Amount", invoice.Amount, "message Amount", amount);
        //                if (invoice != null && !string.IsNullOrEmpty(base64BillList)) throw new LocalException("Duplicate Invoice", Messages.DuplicateInvoice, MessageResult.Unknown, terminalCode, merchantCode, "MerchantID", merchantCode, "TerminalID", terminalCode, "InvoceNumber", invoiceNumber);

        //                if (invoice != null)
        //                {
        //                    logger.LogInformation(string.Format("InvoiceUID {0} already exists", invoice.InvoiceUID));
        //                    if (subPayments != "")
        //                    {
        //                        if (!(bool)invoice.Terminal.AllowedMultiPayment) throw new LocalException("MultiPayment for this merchant is not allowed", Messages.NotAllowedOperation, MessageResult.InternalError, terminalCode, merchantCode, "MerchantID", merchantCode, "TerminalID", terminalCode);
        //                        InvoiceSubPayment subPays = invoice.InvoiceSubPayments.FirstOrDefault(inv => inv.Status != (int)SubPayStatus.Inactive && inv.Status != (int)SubPayStatus.Canceled);
        //                        if (subPays != null) throw new LocalException("Can Not Update SubPayments", Messages.SubPaymentsUpdateNotAllowed, MessageResult.InternalError, terminalCode, merchantCode);

        //                        ActionResult subPayResult = GetInvoiceSubPayments(subPayments, invoice.InvoiceUID, invoice.Amount, thisterminal);
        //                        if (!subPayResult.IsSuccess) throw new LocalException("Error In get subPayment list", subPayResult.Message, "base64SubPayments", subPayments);
        //                        insertList = (List<InvoiceSubPayment>)subPayResult.ResultData;
        //                        db.InvoiceSubPayments.DeleteAllOnSubmit(invoice.InvoiceSubPayments);
        //                        db.InvoiceSubPayments.InsertAllOnSubmit(insertList);
        //                        invoice.isMultiPayment = true;
        //                    }
        //                    if (!string.IsNullOrEmpty(billId) || !string.IsNullOrEmpty(chargeCompany))
        //                    {
        //                        MerchantAction merchantAction = db.MerchantActions.FirstOrDefault(inv => inv.InvoiceUID == invoice.InvoiceUID && inv.Action == Utility.GetMerchantAction(int.Parse(action)));
        //                        if (merchantAction != null)
        //                        {
        //                            merchantAction.Signature = signature;
        //                            merchantAction.TimeStamp = timeStamp;
        //                            merchantAction.Data = string.Format("BillId:{0}#PaymentId:{1}#ChargeCompany:{2}", billId, paymentId, chargeCompany);
        //                        }
        //                    }
        //                    invoice.TimeStamp = timeStamp;
        //                    invoice.Signature = signature;
        //                    logger.LogWarning("recived duplicate invoice with new timestamp");
        //                }
        //                else
        //                {
        //                    long invoiceUID = CacheManagerInvoiceUID.Next();//GenerateInvoiceUID();Redis Change
        //                    invoice = new Invoice
        //                    {
        //                        InvoiceUID = invoiceUID,
        //                        InvoiceNumber = invoiceNumber,
        //                        InvoiceDate = invoiceDate,
        //                        Amount = amount,
        //                        MerchID = merchantCode,
        //                        TermID = terminalCode,
        //                        TimeStamp = timeStamp,
        //                        Signature = signature,
        //                        ClientIP = clientIP,
        //                        RedirectAddress = redirectAddress,
        //                        isMultiPayment = subPayments != "",
        //                        IsChecked = false,
        //                        VerificationState = (int)PaymentVerification.InvoiceRegistered,
        //                        PIDN = Settings.HasPIDN ? pidn : null,
        //                        Mobile = mobile
        //                    };

        //                    if (!string.IsNullOrEmpty(irPrRecord))
        //                    {
        //                        var irPr = new IrPrRecord();
        //                        irPr.InvoiceUID = invoiceUID;
        //                        irPr.IrPr = irPrRecord;

        //                        db.IrPrRecords.InsertOnSubmit(irPr);
        //                    }

        //                    if (!string.IsNullOrEmpty(billId) || !string.IsNullOrEmpty(chargeCompany))
        //                    {
        //                        MerchantAction mAction = new MerchantAction
        //                        {
        //                            InvoiceUID = invoice.InvoiceUID,
        //                            Action = Utility.GetMerchantAction(int.Parse(action)),
        //                            Data = string.Format("BillId:{0}#PaymentId:{1}#ChargeCompany:{2}#TopupNumber:{3}", billId, paymentId, chargeCompany, topupNumber),
        //                            TimeStamp = timeStamp,
        //                            Signature = signature,
        //                        };
        //                        db.MerchantActions.InsertOnSubmit(mAction);
        //                    }

        //                    if (!string.IsNullOrEmpty(subPayments))
        //                    {
        //                        if (!thisterminal.AllowedMultiPayment) throw new LocalException("MultiPayment for this merchant is not allowed", Messages.NotAllowedOperation, MessageResult.Unknown, terminalCode, merchantCode, "MerchantID", merchantCode, "TerminalID", terminalCode);
        //                        ActionResult subPayResult = GetInvoiceSubPayments(subPayments, invoice.InvoiceUID, invoice.Amount, thisterminal);
        //                        if (!subPayResult.IsSuccess) throw new LocalException("Error In get subPayment list", subPayResult.Message, "base64SubPayments", subPayments);
        //                        insertList = (List<InvoiceSubPayment>)subPayResult.ResultData;
        //                        db.InvoiceSubPayments.InsertAllOnSubmit(insertList);
        //                    }

        //                    if (!string.IsNullOrEmpty(base64BillList))
        //                    {
        //                        string billPaymentXml = Encoding.UTF8.GetString(Convert.FromBase64String(base64BillList));
        //                        logger.LogInformation(string.Format("billPaymentXml is {0}", billPaymentXml));
        //                        List<BillInfo> accList = Serializer.DeserializeObject<List<BillInfo>>(billPaymentXml.Replace("BillPaymentList", "ArrayOfBillInfo"));

        //                        billListObjArrayResult = accList.ToArray();
        //                        long sumOfBills = 0;
        //                        foreach (BillInfo bill in accList)
        //                            sumOfBills += Utility.GetBillCost(bill.PaymentId);

        //                        if (sumOfBills != amount) throw new LocalException("Invalid invoice amount", Messages.ActionNotRecognize, MessageResult.Unknown, terminalCode, merchantCode, "invoiceAmount", amount, "sumOfBillAmounts", sumOfBills);

        //                        MerchantAction mAction = new MerchantAction
        //                        {
        //                            InvoiceUID = invoice.InvoiceUID,
        //                            Action = (int)MerchantAct.MultiBillPayment,
        //                            Data = base64BillList,
        //                            TimeStamp = timeStamp,
        //                            Signature = signature
        //                        };
        //                        db.MerchantActions.InsertOnSubmit(mAction);
        //                    }


        //                    if (!string.IsNullOrEmpty(base64MuliPaymentData))
        //                    {
        //                        MerchantAction mAction = new MerchantAction
        //                        {
        //                            InvoiceUID = invoice.InvoiceUID,
        //                            Action = (int)MerchantAct.SwMultiPayment,
        //                            Data = base64MuliPaymentData,
        //                            TimeStamp = timeStamp,
        //                            Signature = signature
        //                        };
        //                        db.MerchantActions.InsertOnSubmit(mAction);
        //                    }


        //                    if (!string.IsNullOrEmpty(phoneNumber))
        //                    {
        //                        if (thisterminal.TerminalType != (int)SwitchTerminalType.Telephone) throw new LocalException("Tel Invoice is not allowed", Messages.NotAllowedOperation, MessageResult.Unknown, terminalCode, merchantCode, "MerchantID", merchantCode);
        //                        TelInvoice telInvoice = new TelInvoice
        //                        {
        //                            InvoiceUID = invoiceUID,
        //                            Phone = phoneNumber,
        //                            RequestDate = DateTime.Now
        //                        };
        //                        db.TelInvoices.InsertOnSubmit(telInvoice);
        //                    }
        //                    db.Invoices.InsertOnSubmit(invoice);
        //                }

        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //                string webSiteUrlNames = invoice.Terminal.WebSiteUrl.ToSafeString().Split(',').ToList().First();
        //                result.ResultData = invoice.Merchant.Name + "#" + invoice.InvoiceUID + "#" + (thisterminal.ChannelType != null ? thisterminal.ChannelType : (int?)ChannelType.Unknown) + "#" + (String.IsNullOrEmpty(invoice.Merchant.EnName) ? invoice.Merchant.Name : invoice.Merchant.EnName) + "#" + webSiteUrlNames + "#" + thisterminal.ReceiptCountDownTime + "#" + thisterminal.AllowedToPostMerchantName;
        //                logger.LogInformation($"result.ResultData in RegisterInoiceByLanguage:{result.ResultData}");

        //                if (billListObjArrayResult != null)
        //                {
        //                    result.ObjArray = new object[3];
        //                    result.ObjArray[2] = billListObjArrayResult;
        //                }
        //                else
        //                    result.ObjArray = new object[2];

        //                //List<byte[]> images = new List<byte[]>();
        //                //images.Add(thisterminal.LargeLogo != null ? thisterminal.LargeLogo.ToArray() : null);
        //                //images.Add(thisterminal.SmallLogo != null ? thisterminal.SmallLogo.ToArray() : null);
        //                //result.ObjArray = images.ToArray();

        //                result.ObjArray[0] = thisterminal.LargeLogo != null ? thisterminal.LargeLogo.ToArray() : null;
        //                result.ObjArray[1] = thisterminal.SmallLogo != null ? thisterminal.SmallLogo.ToArray() : null;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "RegisterInvoiceBylanguage", LogActivityType.RegisterInvoice, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //            }
        //            catch (SqlException ex)
        //            {
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("terminalCode", terminalCode);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("phoneNumber", phoneNumber);
        //                logger.LogError(ex, "RegisterInvoiceBylanguage", true, LogActivityType.RegisterInvoice, parentLogId);
        //                result.IsSuccess = false;
        //                result.Result = MessageResult.Unknown;

        //                if (ex.Number == 1205)
        //                    result.Message = MessageText.DUPLICATE_INVOICE;
        //                else
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("terminalCode", terminalCode);
        //                ex.Data.SafeAdd("redirectAddress", redirectAddress);
        //                ex.Data.SafeAdd("action", action);
        //                ex.Data.SafeAdd("signature", signature);
        //                ex.Data.SafeAdd("subPaymentList", subPayments);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("timeStamp", timeStamp);
        //                ex.Data.SafeAdd("phoneNumber", phoneNumber);
        //                ex.Data.SafeAdd("base64BillList", base64BillList);

        //                logger.LogError(ex, "RegisterInvoice", true, LogActivityType.RegisterInvoice, parentLogId);
        //                result.IsSuccess = false;
        //                result.Result = MessageResult.Unknown;
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            logger.LogInformation(string.Format("RegisterInvoice Function is finished invoiceNumber: {0}, invoiceDate: {1}, action: {2}, with request of clientIP: {3}, merchantCode: {4}, terminalCode: {5}, ModernTerminal: {6}", invoiceNumber, invoiceDate, action, clientIP, merchantCode, terminalCode, terminal));
        //            return result;
        //        }

        //        private string CreateValidationDataForQrCode(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string action, string timeStamp)
        //        {
        //            string data = "#" + merchantCode + "#" + terminalCode + "#" + invoiceNumber + "#" + invoiceDate + "#" + amount + "#" + action + "#" + timeStamp + "#";
        //            return data;
        //        }

        //        private bool CheckWebSiteUrl(string registeredUrl, string inputUrl)
        //        {
        //            bool result = false;

        //            try
        //            {
        //                logger.LogInformation(string.Format("Checking merchant url to determine it is its own url or not. Merchant domains:{0} requested website url:{1}", registeredUrl, inputUrl));

        //                result = CheckWebsiteUrlByUriHost(registeredUrl, inputUrl);

        //                if (!result)
        //                {
        //                    inputUrl = PrepareUrlToCompare(inputUrl);

        //                    //checking merchant domains
        //                    if (registeredUrl.ToSafeString() != string.Empty)
        //                    {
        //                        var domains = registeredUrl.ToSafeString().Split(',');

        //                        for (int i = 0; i < domains.Length; i++)
        //                        {
        //                            domains[i] = PrepareUrlToCompare(domains[i]);

        //                            if (domains[i] == inputUrl)
        //                            {
        //                                result = true;
        //                                break;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("Merchant domains", registeredUrl);
        //                ex.Data.SafeAdd("inputUrl", inputUrl);
        //                logger.LogError(ex, "CheckWebSiteUrl");
        //            }

        //            logger.LogInformation(string.Format("CheckWebSiteUrl finished. result is :{0}", result));
        //            return result;
        //        }

        //        private bool CheckWebsiteUrlByUriHost(string registeredUrl, string inputUrl)
        //        {
        //            bool result = false, inputUrlIsValid = false;

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to CheckWebsiteUrlByUriHost. registeredUrl:{0}, inputUrl:{1}", registeredUrl, inputUrl));

        //                Uri inputUriResult;
        //                string inputHost = "";
        //                if (Uri.TryCreate(inputUrl, UriKind.Absolute, out inputUriResult) &&
        //                    (inputUriResult.Scheme == Uri.UriSchemeHttp || inputUriResult.Scheme == Uri.UriSchemeHttps))
        //                {
        //                    inputHost = inputUriResult.Host;
        //                    inputUrlIsValid = true;
        //                }
        //                else
        //                    logger.LogInformation("inputUrl is not a valid uri.");

        //                if (inputUrlIsValid && registeredUrl.ToSafeString() != string.Empty)
        //                {
        //                    var registeredDomains = registeredUrl.ToSafeString().Split(',');

        //                    for (int i = 0; i < registeredDomains.Length; i++)
        //                    {
        //                        Uri domainUriResult;
        //                        string domainHost = "";

        //                        if (Uri.TryCreate(registeredDomains[i], UriKind.Absolute, out domainUriResult) && (domainUriResult.Scheme == Uri.UriSchemeHttp || domainUriResult.Scheme == Uri.UriSchemeHttps))
        //                            domainHost = domainUriResult.Host;
        //                        else
        //                        {
        //                            logger.LogInformation(string.Format("domain with index of {0} for this merchant is not a valid uri. domain is :{1}", i, registeredDomains[i]));
        //                            continue;
        //                        }

        //                        inputHost = inputHost.Replace("www.", "");
        //                        domainHost = domainHost.Replace("www.", "");

        //                        if (inputHost == domainHost)
        //                        {
        //                            logger.LogInformation(string.Format("inputHost and domainHost are equal(by omitting www.). values are:{0}", inputHost));
        //                            result = true;
        //                            break;
        //                        }
        //                        else if (inputHost.EndsWith(domainHost)) //sub.xyz.co.com  and  xyz.co.com
        //                        {
        //                            logger.LogInformation(string.Format("inputHost is subdomain of merchant domain(by omitting www.). inputHost:{0} , domainHost:{1}", inputHost, domainHost));
        //                            result = true;
        //                            break;
        //                        }
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("registeredUrl", registeredUrl);
        //                ex.Data.SafeAdd("inputUrl", inputUrl);
        //                logger.LogError(ex, "CheckWebsiteUrlByUriHost");
        //            }

        //            logger.LogInformation(string.Format("CheckWebsiteUrlByUriHost finished. the result is:{0}", result));
        //            return result;
        //        }

        //        private static string PrepareUrlToCompare(string url)
        //        {
        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PrepareUrlToCompare. url:{0}", url));
        //                url = url.ToSafeString().ToLower();

        //                url = url.Replace("http://", "");
        //                url = url.Replace("https://", "");
        //                url = url.Replace("www.", "");

        //                //removing from last back slash to end (abc.ir/xyz , com/index.php , ...)
        //                var backSlashIndex = url.IndexOf('/');
        //                if (backSlashIndex != -1)
        //                    url = url.Substring(0, backSlashIndex);

        //                //removing domain suffix (.ir , .com , ...)
        //                var lastDotIndex = url.LastIndexOf('.');
        //                if (lastDotIndex != -1)
        //                    url = url.Substring(0, lastDotIndex);

        //                //removing sub domains (removing a and b in a.b.test.com)
        //                lastDotIndex = url.LastIndexOf('.');
        //                if (lastDotIndex != -1)
        //                    url = url.Substring(lastDotIndex + 1, url.Length - lastDotIndex - 1);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("url", url);
        //                logger.LogError(ex, "PrepareUrlToCompare");
        //            }
        //            return url;
        //        }

        //        public ActionResult GetTelInvoice(string phoneNumber, long invoiceUID, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation(string.Format("GetTelInvoice Function is started,phoneNumber:{0}, ModernTerminal:{1}", phoneNumber, mTerminal));
        //            ActionResult result = new ActionResult();
        //            resultObj resultObj = new resultObj();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            Invoice invoice = null;
        //            TelInvoice telInvoice = null;

        //            try
        //            {
        //                ClientAuth();

        //                int telInvoiceExpireTime = Settings.TelInvoiceExpireTime;

        //                if (string.IsNullOrEmpty(phoneNumber))
        //                    telInvoice = db.TelInvoices.FirstOrDefault(p => p.InvoiceUID == invoiceUID);
        //                else
        //                    telInvoice = db.TelInvoices.Where(p => p.Phone == phoneNumber).OrderByDescending(p => p.RequestDate).FirstOrDefault();

        //                if (telInvoice == null) throw new LocalException("cannot find any phone in DB", "NO PhoneINVOICE", "phoneNumber", phoneNumber, "invoiceUID", invoiceUID);
        //                if ((DateTime.Now - telInvoice.RequestDate).TotalMinutes > telInvoiceExpireTime) throw new LocalException("expire PhoneInvoice", "expire PhoneInvoice Time", "phoneNumber", phoneNumber, "invoiceUID", invoiceUID);

        //                invoice = db.Invoices.FirstOrDefault(i => i.InvoiceUID == telInvoice.InvoiceUID);

        //                ActionResult actionResult = CheckInvoiceState(invoice);
        //                if (!actionResult.IsSuccess) throw new LocalException("Invoice is not ok", actionResult.Message, MessageResult.InternalError);

        //                resultObj.transactionReferenceID = invoice.InvoiceUID.ToString();
        //                resultObj.amount = decimal.Parse(string.Format("{0:0.##}", invoice.Amount));
        //                resultObj.invoiceDate = invoice.InvoiceDate;
        //                resultObj.invoiceNumber = invoice.InvoiceNumber;
        //                resultObj.terminalCode = invoice.TermID;
        //                resultObj.merchantCode = invoice.MerchID;
        //                resultObj.resultMessage = telInvoice.Phone;
        //                resultObj.result = true;
        //                result.IsSuccess = true;
        //                result.Result = MessageResult.Success;
        //                result.ResultData = (resultObj)resultObj;

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetTelInvoice");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = MessageResult.InternalError;
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("phoneNumber", phoneNumber);
        //                ex.Data.SafeAdd("invoiceUID", invoiceUID);
        //                logger.LogError(ex, "GetTelInvoice");
        //            }

        //            return result;
        //        }

        //        /// <summary>
        //        /// when DoPayment method for the same invoiceUID is running maybe deadlock accure in Get invoiceResult. 
        //        /// in this state we return result in 1205 sqlException number.
        //        /// </summary>
        //        /// <param name="invoiceUID"></param>
        //        /// <param name="terminal"></param>
        //        /// <param name="parentLogId"></param>
        //        /// <returns></returns>

        //        public ActionResult GetInvoiceResult(long invoiceUID, ModernTerminal terminal, long parentLogId)
        //        {
        //            logger.LogInformation(string.Format("GetInvoiceResult Function is started for invoiceUID: {0}, ModernTerminal: {1}", invoiceUID, terminal));

        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            Invoice invoice = null;
        //            resultObj resultObj = new resultObj();
        //            int transKind = 0;
        //            //bool isBillResult = false;
        //            try
        //            {
        //                ClientAuth();

        //                if (invoiceUID == 0) throw new LocalException("invoiceUID is Zero", "NOINVOICE", "invoiceUID", invoiceUID);

        //                invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);

        //                if (invoice == null) throw new LocalException("Invoice not found", "NOINVOICE", "invoiceUID", invoiceUID);
        //                if (!invoice.IsChecked.HasValue || !invoice.IsChecked.Value)
        //                {
        //                    invoice.IsChecked = true;
        //                    db.SubmitChanges();
        //                }
        //                Transaction transaction = null;
        //                ArcTransaction arcTransaction = null;

        //                bool isSuccess = false;
        //                int seqNumber = 0;
        //                long unqRefrenceNumber = 0; //Undoing UnqRefNo
        //                long refrenceNumber = 0;
        //                int? company = 0;

        //                DateTime transactionDate;
        //                switch ((int)invoice.VerificationState)
        //                {
        //                    case (int)PaymentVerification.Verified:
        //                    case (int)PaymentVerification.VerifySuspend:
        //                        {
        //                            transaction = (from trans in db.Transactions
        //                                           where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == true)
        //                                           && (trans.TransKind == (int)MessageCode.EPayment ||
        //                                           trans.TransKind == (int)MessageCode.BillPayment ||
        //                                               trans.TransKind == (int)MessageCode.ChargeCard ||
        //                                               trans.TransKind == (int)MessageCode.MCITopup)
        //                                           orderby trans.TransactionDate descending
        //                                           select trans).FirstOrDefault();
        //                            if (transaction == null)
        //                            {
        //                                arcTransaction = (from trans in db.ArcTransactions
        //                                                  where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == true)
        //                                                        && (trans.TransKind == (int)MessageCode.EPayment ||
        //                                                            trans.TransKind == (int)MessageCode.BillPayment || trans.TransKind == (int)MessageCode.ChargeCard)
        //                                                  orderby trans.TransactionDate descending
        //                                                  select trans).FirstOrDefault();
        //                            }
        //                        }
        //                        break;
        //                    case (int)PaymentVerification.FailedPayment:
        //                        {
        //                            transaction = (from trans in db.Transactions
        //                                           where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == false)
        //                                           && (trans.TransKind == (int)MessageCode.EPayment ||
        //                                           trans.TransKind == (int)MessageCode.BillPayment || trans.TransKind == (int)MessageCode.ChargeCard)
        //                                           orderby trans.TransactionDate descending
        //                                           select trans).FirstOrDefault();
        //                            if (transaction == null)
        //                            {
        //                                arcTransaction = (from trans in db.ArcTransactions
        //                                                  where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == false)
        //                                                  && (trans.TransKind == (int)MessageCode.EPayment ||
        //                                                  trans.TransKind == (int)MessageCode.BillPayment || trans.TransKind == (int)MessageCode.ChargeCard)
        //                                                  orderby trans.TransactionDate descending
        //                                                  select trans).FirstOrDefault();
        //                            }
        //                        }
        //                        break;
        //                    case (int)PaymentVerification.Reversed:
        //                        {
        //                            transaction = (from trans in db.Transactions
        //                                           where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == true)
        //                                           && (trans.TransKind == (int)MessageCode.Refund || trans.TransKind == (int)MessageCode.EPaymentReverse ||
        //                                           trans.TransKind == (int)MessageCode.BillPaymentReverse || trans.TransKind == (int)MessageCode.ChargeCardReverse)
        //                                           orderby trans.TransactionDate descending
        //                                           select trans).FirstOrDefault();
        //                            if (transaction == null)
        //                            {
        //                                arcTransaction = (from trans in db.ArcTransactions
        //                                                  where (trans.InvoiceUID == invoiceUID) && (trans.IsSuccess == true)
        //                                                  && (trans.TransKind == (int)MessageCode.Refund || trans.TransKind == (int)MessageCode.EPaymentReverse ||
        //                                                  trans.TransKind == (int)MessageCode.BillPaymentReverse || trans.TransKind == (int)MessageCode.ChargeCardReverse)
        //                                                  orderby trans.TransactionDate descending
        //                                                  select trans).FirstOrDefault();
        //                            }
        //                        }
        //                        break;
        //                    default:
        //                        throw new LocalException("Transaction not found", "NOTRANSACTON", "invoiceUID", invoiceUID);

        //                }
        //                if (transaction == null && arcTransaction == null)
        //                    throw new LocalException("Transaction not found", "NOTRANSACTON", "invoiceUID", invoiceUID);

        //                if (transaction != null)
        //                {
        //                    isSuccess = (bool)transaction.IsSuccess;
        //                    seqNumber = transaction.SeqCounter;
        //                    refrenceNumber = transaction.ReferenceNumber;
        //                    unqRefrenceNumber = transaction.UnqReferenceNumber.UnqIsNullOrEmpty(transaction.ReferenceNumber); //Undoing UnqRefNo
        //                    transKind = (int)transaction.TransKind;
        //                    transactionDate = transaction.TransactionDate;

        //                    if (transaction.TransKind == (int)MessageCode.MCITopup)
        //                        company = (from c in db.ChargeCardPays
        //                                   where c.ReferenceNumber == refrenceNumber && c.TransactionDate == transactionDate
        //                                   select c).FirstOrDefault()?.Company;
        //                }
        //                else
        //                {
        //                    isSuccess = (bool)arcTransaction.IsSuccess;
        //                    seqNumber = arcTransaction.SeqCounter;
        //                    refrenceNumber = arcTransaction.ReferenceNumber;
        //                    unqRefrenceNumber = arcTransaction.UnqReferenceNumber.UnqIsNullOrEmpty(arcTransaction.ReferenceNumber); //Undoing UnqRefNo
        //                    transKind = (int)arcTransaction.TransKind;
        //                    transactionDate = arcTransaction.TransactionDate;

        //                    if (arcTransaction.TransKind == (int)MessageCode.MCITopup)
        //                        company = (from c in db.ArcChargeCardPays
        //                                   where c.ReferenceNumber == refrenceNumber && c.TransactionDate == transactionDate
        //                                   select c).FirstOrDefault()?.Company;
        //                }

        //                resultObj.merchantCode = invoice.MerchID;
        //                resultObj.terminalCode = invoice.TermID;
        //                resultObj.invoiceNumber = invoice.InvoiceNumber;
        //                resultObj.invoiceDate = invoice.InvoiceDate;
        //                resultObj.transactionReferenceID = invoiceUID.ToString();
        //                resultObj.action = transKind.ToString();
        //                resultObj.amount = decimal.Parse(string.Format("{0:0.##}", invoice.Amount));
        //                resultObj.company = company.ToSafeInt();

        //                switch (transKind)
        //                {
        //                    case (int)MessageCode.EPayment:
        //                    case (int)MessageCode.Refund:
        //                        resultObj.result = (bool)isSuccess;
        //                        resultObj.transactionDate = Utility.ToFormatedString(transactionDate);
        //                        resultObj.traceNumber = seqNumber;
        //                        resultObj.referenceNumber = (long)unqRefrenceNumber; //Undoing UnqRefNo
        //                        //resultObj.referenceNumber = (int)refrenceNumber; //Undoing UnqRefNo
        //                        IrPrRecord irPr = db.IrPrRecords.FirstOrDefault(ir => ir.InvoiceUID == invoiceUID);
        //                        if (irPr != null)
        //                        {
        //                            resultObj.irPrRecordRs = transKind == (int)MessageCode.EPayment ? irPr.IrPrResponse : irPr.IrPrRefundResponse;
        //                        }

        //                        break;
        //                    case (int)MessageCode.EPaymentReverse:
        //                        if ((bool)isSuccess)
        //                        {
        //                            resultObj.result = false;
        //                            resultObj.action = ((int)MessageCode.EPayment).ToString();//success reverse = unsuccess payment
        //                        }
        //                        else
        //                        {
        //                            resultObj.result = isSuccess;
        //                            resultObj.action = ((int)MessageCode.Refund).ToString();
        //                        }
        //                        resultObj.transactionDate = Utility.ToFormatedString(transactionDate);
        //                        resultObj.traceNumber = seqNumber;
        //                        resultObj.referenceNumber = (long)unqRefrenceNumber; //Undoing UnqRefNo
        //                        //resultObj.referenceNumber = (int)refrenceNumber; //Undoing UnqRefNo
        //                        break;
        //                    case (int)MessageCode.BillPayment:
        //                    case (int)MessageCode.BillPaymentReverse:
        //                        {
        //                            resultObj.action = ((int)MessageCode.BillPayment).ToString();
        //                            //resultObj.batchBillNumber = transaction.BillPay.BatchNumber;

        //                            //result.ObjArray = new object[] { transaction.BillPay.BatchNumber };

        //                            List<billResult> billResults = new List<billResult>();
        //                            billResult billResult;

        //                            if (!Utility.TerminalAllowedToThisAction((int)MessageCode.BillPayment, invoice.Terminal))
        //                                throw new LocalException("Not allowd opration", MessageText.NOT_ALLOWED_OPERATION, "terminal", invoice.Terminal.TermID);

        //                            #region Old

        //                            //var billTrans = invoice.Transactions;
        //                            //if (billTrans != null)
        //                            //{
        //                            //    foreach (var trans in billTrans)
        //                            //    {
        //                            //        billResult = new billResult
        //                            //        {
        //                            //            billID = trans.BillPay.BillIdentification,
        //                            //            paymentID = trans.BillPay.PaymentIdentification,
        //                            //            referenceNumber = trans.ReferenceNumber,
        //                            //            traceNumber = trans.SeqCounter,
        //                            //            result = (bool)trans.IsSuccess,
        //                            //            message =
        //                            //                trans.Result != -1
        //                            //                    ? .AppSettings[
        //                            //                        "M" + ((int)trans.Result).ToString("0#")]
        //                            //                    : MessageText.SWITCH_DOSE_NOT_ANSWER,
        //                            //            transactionDate = Utility.ToFormatedString(trans.TransactionDate)
        //                            //        };
        //                            //        billResults.Add(billResult);
        //                            //        if ((bool)trans.IsSuccess)
        //                            //            resultObj.result = true;
        //                            //    }
        //                            //}

        //                            #endregion

        //                            #region First Solution by TVF

        //                            var billTrans = db.GetLastBillPayTransaction(invoice.InvoiceUID).OrderBy(a => a.TransactionDate).ToList();

        //                            #endregion

        //                            #region Second Solution by Linq

        //                            //var tr = from t in db.Transactions
        //                            //    join b in db.BillPays on new {t.ReferenceNumber, t.TransactionDate} equals
        //                            //        new {b.ReferenceNumber, b.TransactionDate}
        //                            //    where t.InvoiceUID == invoice.InvoiceUID
        //                            //    select
        //                            //        new
        //                            //        {
        //                            //            b.BillIdentification,
        //                            //            b.PaymentIdentification,
        //                            //            b.ReferenceNumber,
        //                            //            b.TransactionDate,
        //                            //            t.IsSuccess,
        //                            //            t.Result,
        //                            //            t.SeqCounter
        //                            //        };

        //                            //var res = from t in tr
        //                            //    select new
        //                            //    {
        //                            //        t.BillIdentification,
        //                            //        t.PaymentIdentification,
        //                            //        t.TransactionDate,
        //                            //        LastDate =
        //                            //            tr.Where(
        //                            //                a =>
        //                            //                    a.BillIdentification == t.BillIdentification &&
        //                            //                    a.PaymentIdentification == t.PaymentIdentification)
        //                            //                .Max(a => a.TransactionDate),
        //                            //        t.ReferenceNumber,
        //                            //        t.IsSuccess,
        //                            //        t.SeqCounter,
        //                            //        t.Result

        //                            //    };

        //                            //var billTrans = from r in res
        //                            //    where r.TransactionDate == r.LastDate
        //                            //    orderby r.TransactionDate
        //                            //    select r;

        //                            #endregion

        //                            if (billTrans.Any())
        //                            {
        //                                foreach (var trans in billTrans)
        //                                {
        //                                    billResult = GetBillResultByBillTran(trans);

        //                                    billResults.Add(billResult);

        //                                    if (trans.TransKind == (int)MessageCode.BillPayment && (bool)trans.IsSuccess)
        //                                        resultObj.result = true;
        //                                }
        //                            }
        //                            else
        //                            {

        //                                #region Old

        //                                //var arcBillTrans = db.ArcTransactions.Where(trans => trans.InvoiceUID == invoice.InvoiceUID).ToList();
        //                                //foreach (var trans in arcBillTrans)
        //                                //{
        //                                //    ArcBillPay arcBillPay = db.ArcBillPays.Where(bill =>bill.ReferenceNumber == trans.ReferenceNumber &&bill.TransactionDate == trans.TransactionDate).FirstOrDefault();
        //                                //    billResult = new billResult
        //                                //        {
        //                                //            billID = arcBillPay.BillIdentification,
        //                                //            paymentID = arcBillPay.PaymentIdentification,
        //                                //            referenceNumber = trans.ReferenceNumber,
        //                                //            traceNumber = trans.SeqCounter,
        //                                //            result = (bool)trans.IsSuccess,
        //                                //            message =
        //                                //                trans.Result != -1
        //                                //                        "M" + ((int)trans.Result).ToString("0#")]
        //                                //                    : MessageText.SWITCH_DOSE_NOT_ANSWER,
        //                                //            transactionDate = Utility.ToFormatedString(trans.TransactionDate)
        //                                //        };
        //                                //    billResults.Add(billResult);
        //                                //    if ((bool)trans.IsSuccess)
        //                                //        resultObj.result = true;
        //                                //}

        //                                #endregion

        //                                #region First Solution by TVF

        //                                var arcBillTrans = db.GetArcLastBillPayTransaction(invoice.InvoiceUID).OrderBy(a => a.TransactionDate).ToList();

        //                                #endregion

        //                                #region Second Solution by Linq

        //                                //var arcTr = from t in db.ArcTransactions
        //                                //         join b in db.ArcBillPays on new { t.ReferenceNumber, t.TransactionDate } equals
        //                                //             new { b.ReferenceNumber, b.TransactionDate }
        //                                //         where t.InvoiceUID == invoice.InvoiceUID
        //                                //         select new { b.BillIdentification, b.PaymentIdentification, b.ReferenceNumber, b.TransactionDate, t.IsSuccess, t.Result, t.SeqCounter };

        //                                //var arcRes = from t in arcTr
        //                                //          select new
        //                                //          {
        //                                //              t.BillIdentification,
        //                                //              t.PaymentIdentification,
        //                                //              t.TransactionDate,
        //                                //              LastDate = tr.Where(a => a.BillIdentification == t.BillIdentification && a.PaymentIdentification == t.PaymentIdentification).Max(a => a.TransactionDate),
        //                                //              t.ReferenceNumber,
        //                                //              t.IsSuccess,
        //                                //              t.SeqCounter,
        //                                //              t.Result
        //                                //          };

        //                                //var arcBillTrans = from r in arcRes
        //                                //                where r.TransactionDate == r.LastDate
        //                                //                orderby r.TransactionDate
        //                                //                select r;

        //                                #endregion

        //                                foreach (var trans in arcBillTrans)
        //                                {
        //                                    billResult = GetBillResultByArcBillTran(trans);

        //                                    billResults.Add(billResult);

        //                                    if (trans.TransKind == (int)MessageCode.BillPayment && (bool)trans.IsSuccess)
        //                                        resultObj.result = true;
        //                                }
        //                            }

        //                            resultObj.billResults = billResults;
        //                        }
        //                        break;
        //                    case (int)MessageCode.ChargeCard:
        //                        {
        //                            resultObj.result = isSuccess;
        //                            resultObj.transactionDate = Utility.ToFormatedString(transactionDate);
        //                            resultObj.traceNumber = seqNumber;
        //                            resultObj.referenceNumber = (long)unqRefrenceNumber; //Undoing UnqRefNo
        //                            //resultObj.referenceNumber = (int)refrenceNumber; //Undoing UnqRefNo

        //                            if (isSuccess)
        //                            {
        //                                ChargeCardPay chargeCard = db.ChargeCardPays.SingleOrDefault(c => c.ReferenceNumber == refrenceNumber && c.TransactionDate == transactionDate);

        //                                if (chargeCard != null)
        //                                {
        //                                    Terminal thisTerm = db.Terminals.FirstOrDefault(t => t.TermID == invoice.TermID && t.MerchID == invoice.MerchID);
        //                                    string xmlKey = "<RSAKeyValue><Modulus>" + thisTerm.PublicKey + "</Modulus><Exponent>" + thisTerm.Exponent + "</Exponent></RSAKeyValue>";
        //                                    chargeCard card = new chargeCard
        //                                    {
        //                                        cardPin = Utility.RsaEncrypt(chargeCard.CardPin, xmlKey),
        //                                        cardSerial = Utility.RsaEncrypt(chargeCard.CardSerial, xmlKey),
        //                                        cardRealAmount = Convert.ToDecimal(chargeCard.CardRealAmount)
        //                                    };
        //                                    resultObj.chargeCard = card;
        //                                }
        //                                else
        //                                {
        //                                    ArcChargeCardPay chargeCardArchive = db.ArcChargeCardPays.SingleOrDefault(c => c.ReferenceNumber == refrenceNumber && c.TransactionDate == transactionDate);

        //                                    if (chargeCardArchive != null)
        //                                    {
        //                                        Terminal thisTerm = db.Terminals.FirstOrDefault(t => t.TermID == invoice.TermID && t.MerchID == invoice.MerchID);
        //                                        string xmlKey = "<RSAKeyValue><Modulus>" + thisTerm.PublicKey + "</Modulus><Exponent>" + thisTerm.Exponent + "</Exponent></RSAKeyValue>";
        //                                        chargeCard card = new chargeCard
        //                                        {
        //                                            cardPin = Utility.RsaEncrypt(chargeCardArchive.CardPin, xmlKey),
        //                                            cardSerial = Utility.RsaEncrypt(chargeCardArchive.CardSerial, xmlKey),
        //                                            cardRealAmount = Convert.ToDecimal(chargeCardArchive.CardRealAmount)
        //                                        };
        //                                        resultObj.chargeCard = card;
        //                                    }
        //                                    else
        //                                        logger.LogError(string.Format("chargeCard transaction is success but there is not any related record in chargeCard table. referencenumber {0},transactionDate:{1}", unqRefrenceNumber  /*refrenceNumber //Undoing UnqRefNo*/, transactionDate));
        //                                }
        //                            }
        //                        }
        //                        break;
        //                    case (int)MessageCode.ChargeCardReverse:
        //                        {
        //                            if (isSuccess)
        //                            {
        //                                resultObj.result = false;
        //                                resultObj.action = ((int)MessageCode.ChargeCard).ToString();
        //                            }
        //                            else
        //                            {
        //                                resultObj.result = isSuccess;
        //                            }

        //                            resultObj.transactionDate = Utility.ToFormatedString(transactionDate);
        //                            resultObj.traceNumber = seqNumber;
        //                            resultObj.referenceNumber = (long)unqRefrenceNumber; //Undoing UnqRefNo
        //                            //resultObj.referenceNumber = (int)refrenceNumber; //Undoing UnqRefNo
        //                        }
        //                        break;
        //                    case (int)MessageCode.MCITopup:
        //                        {
        //                            resultObj.result = isSuccess;
        //                            resultObj.transactionDate = Utility.ToFormatedString(transactionDate);
        //                            resultObj.traceNumber = seqNumber;
        //                            resultObj.referenceNumber = (long)unqRefrenceNumber;
        //                            resultObj.company = company.ToSafeInt();
        //                            //resultObj.referenceNumber = (int)refrenceNumber; //Undoing UnqRefNo
        //                            break;
        //                        }
        //                    default:
        //                        logger.LogError("Detect an undefined successfull transaction kind:" + transaction.TransKind + " invoiceUID:" + invoiceUID, true, LogActivityType.CheckTransactionResult, parentLogId);
        //                        //resultObj.Result = (bool)transaction.IsSuccess;
        //                        //resultObj.TransactionDate = Utility.ToFormatedString(transaction.TransactionDate);
        //                        //resultObj.TraceNumber = transaction.SeqCounter;
        //                        //resultObj.RefrenceNumber = transaction.ReferenceNumber;
        //                        break;
        //                }
        //                resultObj.resultMessage = MessageText.END_OF_OPERATION;
        //            }
        //            catch (LocalException ex)
        //            {
        //                if (invoice == null)
        //                {
        //                    resultObj.invoiceDate = "";
        //                    resultObj.invoiceNumber = "";
        //                    resultObj.merchantCode = 0;
        //                    resultObj.terminalCode = 0;
        //                    resultObj.action = ex.ResultMessage;
        //                    resultObj.amount = 0;
        //                }
        //                else
        //                {
        //                    resultObj.invoiceDate = invoice.InvoiceDate;
        //                    resultObj.invoiceNumber = invoice.InvoiceNumber;
        //                    resultObj.merchantCode = invoice.MerchID;
        //                    resultObj.terminalCode = invoice.TermID;
        //                    resultObj.action = ex.ResultMessage;
        //                    resultObj.amount = decimal.Parse(string.Format("{0:0.##}", invoice.Amount));
        //                }
        //                resultObj.result = false;
        //                resultObj.resultMessage = ex.ResultMessage;
        //                resultObj.transactionDate = "0000/00/00 00:00:00";
        //                resultObj.traceNumber = 0;
        //                resultObj.referenceNumber = 0;
        //                resultObj.transactionReferenceID = invoiceUID.ToString();

        //                int mid = 0, tid = 0;

        //                if (invoice != null)
        //                {
        //                    mid = invoice.MerchID.ToSafeInt();
        //                    tid = invoice.TermID.ToSafeInt();
        //                }

        //                if (invoiceUID != 0)
        //                    logger.LogWarning(ex, "GetInvoiceResult", LogActivityType.CheckTransactionResult, true, mid, tid, parentLogId);

        //            }
        //            //catch (SqlException ex)
        //            //{
        //            //    ex.Data.SafeAdd("invoiceUID", invoiceUID);
        //            //    logger.LogError(ex, "GetInvoiceResult");
        //            //    result.IsSuccess = false;
        //            //    if (ex.Number == 1205)
        //            //    {
        //            //        result = GetInvoiceResult(invoiceUID, terminal);
        //            //        return result;
        //            //    }
        //            //    result.Message = MessageText.UNKNOWN_ERROR;
        //            //}
        //            catch (Exception ex)
        //            {
        //                SqlException sqlException = ex as SqlException;
        //                if ((sqlException != null && sqlException.Number == 1205) || ex is ChangeConflictException)
        //                {
        //                    result = GetInvoiceResult(invoiceUID, terminal, parentLogId);
        //                    return result;
        //                }
        //                if (invoice == null)
        //                {
        //                    resultObj.invoiceDate = "";
        //                    resultObj.invoiceNumber = "";
        //                    resultObj.merchantCode = 0;
        //                    resultObj.terminalCode = 0;
        //                    resultObj.action = "";
        //                    resultObj.amount = 0;
        //                }
        //                else
        //                {
        //                    resultObj.invoiceDate = invoice.InvoiceDate;
        //                    resultObj.invoiceNumber = invoice.InvoiceNumber;
        //                    resultObj.merchantCode = invoice.MerchID;
        //                    resultObj.terminalCode = invoice.TermID;
        //                    resultObj.action = "";
        //                    resultObj.amount = decimal.Parse(string.Format("{0:0.##}", invoice.Amount));
        //                }
        //                resultObj.result = false;
        //                resultObj.transactionDate = "0000/00/00 00:00:00";
        //                resultObj.traceNumber = 0;
        //                resultObj.referenceNumber = 0;
        //                resultObj.resultMessage = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "GetInvoiceResult", true, LogActivityType.CheckTransactionResult, parentLogId);

        //            }
        //            result.IsSuccess = true;
        //            result.ResultData = (resultObj)resultObj;
        //            result.Message = ((resultObj.action == "NOTRANSACTON") || (resultObj.action == "NOINVOICE")) ? resultObj.ToXML((MessageCode)int.Parse("0")) : resultObj.ToXML((MessageCode)int.Parse(resultObj.action));
        //            logger.LogInformation(string.Format("GetInvoiceResult Function is finished for invoiceUID: {0}, ModernTerminal: {1}", invoiceUID, terminal));
        //            return result;

        //        }

        //        private static billResult GetBillResultByBillTran(GetLastBillPayTransactionResult trans)
        //        {
        //            billResult billResult = new billResult();

        //            billResult.billID = trans.BillIdentification;
        //            billResult.paymentID = trans.PaymentIdentification;
        //            billResult.referenceNumber = trans.UnqReferenceNumber.UnqIsNullOrEmpty(trans.ReferenceNumber); //Undoing UnqRefNo
        //            //billResult.referenceNumber = trans.ReferenceNumber; //Undoing UnqRefNo
        //            billResult.traceNumber = trans.SeqCounter;
        //            billResult.result = (bool)(trans.SuccessReverse ? false : trans.IsSuccess);
        //            billResult.transactionDate = Utility.ToFormatedString(trans.TransactionDate);

        //            if (trans.SuccessReverse)
        //                billResult.message = MessageText.UNSUCCESS_PAYMENT;
        //            else if (trans.Result != -1 && trans.Result != -2)
        //                billResult.message = Messages.GetIPGMessageByRsCode(trans.Result.Value).Message;
        //            else
        //                billResult.message = MessageText.SWITCH_DOSE_NOT_ANSWER;

        //            return billResult;
        //        }

        //        private static billResult GetBillResultByArcBillTran(GetArcLastBillPayTransactionResult trans)
        //        {
        //            billResult billResult = new billResult();

        //            billResult.billID = trans.BillIdentification;
        //            billResult.paymentID = trans.PaymentIdentification;
        //            billResult.referenceNumber = trans.UnqReferenceNumber.UnqIsNullOrEmpty(trans.ReferenceNumber); //Undoing UnqRefNo
        //            //billResult.referenceNumber = trans.ReferenceNumber; //Undoing UnqRefNo
        //            billResult.traceNumber = trans.SeqCounter;
        //            billResult.result = (bool)(trans.SuccessReverse ? false : trans.IsSuccess);
        //            billResult.transactionDate = Utility.ToFormatedString(trans.TransactionDate);

        //            if (trans.SuccessReverse)
        //                billResult.message = MessageText.UNSUCCESS_PAYMENT;
        //            else if (trans.Result != -1)
        //                billResult.message = Messages.GetIPGMessageByRsCode((int)trans.Result).Message;
        //            else
        //                billResult.message = MessageText.SWITCH_DOSE_NOT_ANSWER;

        //            return billResult;
        //        }

        //        public ActionResult GetInvoiceUID(string invoiceNumber, string invoiceDate, int merchantCode, int terminalCode, string clintIP, ModernTerminal terminal, long parentLogId)
        //        {
        //            logger.LogInformation(string.Format("GetInvoiceUID Function is started for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3} ,with request of clintIP: {4}, ModernTerminal: {5}" + clintIP + "", merchantCode, terminalCode, invoiceNumber, invoiceDate, clintIP, terminal));
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                ClientAuth();
        //                Invoice invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceNumber == invoiceNumber &&
        //                                                           inv.InvoiceDate == invoiceDate && inv.MerchID == merchantCode &&
        //                                                           inv.TermID == terminalCode);
        //                if (invoice == null) throw new LocalException("Invoice does not exists in DB", Messages.InvoiceNotFind, MessageResult.InternalError, terminalCode, merchantCode, "invoiceNumber", invoiceNumber, "invoiceDate", invoiceDate, "merchantCode", merchantCode, "terminalCode", terminalCode);

        //                result.ResultData = invoice.InvoiceUID;
        //                result.IsSuccess = true;

        //                IrPrRecord irPr = db.IrPrRecords.FirstOrDefault(irP => irP.InvoiceUID == invoice.InvoiceUID);
        //                if (irPr != null)
        //                {
        //                    result.Message = irPr.IrPr;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "GetInvoiceUID", LogActivityType.CheckTransactionResult, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("terminalCode", terminalCode);
        //                logger.LogError(ex, "GetInvoiceUID", true, parentLogId);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            logger.LogInformation(string.Format("GetInvoiceUID Function is finished for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3} ,with request of clintIP: {4}, ModernTerminal: {5}" + clintIP + "", merchantCode, terminalCode, invoiceNumber, invoiceDate, clintIP, terminal));
        //            return result;
        //        }

        //        private ActionResult GenerateValidInvoice(int merchantCode, int terminalCode, string keyContainerName, decimal amount, string clientIP, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation(string.Format("Try to get invoiceUID for {0} merchantCode with request of {1} clientIP", merchantCode, clientIP));
        //            ActionResult result;
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        //            string invoiceDate = Utility.ToFaDate(DateTime.Now);
        //            string redirectAddress = "";
        //            string invoiceNmber = GenerateInvoiceNumber();
        //            string data = "#" + merchantCode + "#" + terminalCode + "#" + invoiceNmber + "#" + invoiceDate + "#" + amount + "#" + redirectAddress + "#" + (int)MessageCode.EPayment + "#" + timeStamp + "#";
        //            string sign = SignData(data, keyContainerName);

        //            try
        //            {
        //                result = RegisterInvoice(invoiceNmber, invoiceDate, long.Parse(amount.ToString()), merchantCode, terminalCode, "", "1003"
        //                    , timeStamp, sign, clientIP, mTerminal, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty, string.Empty, "");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("MerchantCode", merchantCode);
        //                ex.Data.SafeAdd("TerminalCode", terminalCode);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                logger.LogError(ex, "GetInvoiceUID");
        //            }
        //            logger.LogInformation(string.Format("Get invoiceUID for {0} merchantCode with request of {1} clientIP if finished", merchantCode, clientIP));
        //            return result;
        //        }

        //        public ActionResult GetIPGVerifyPaymentData(string invoiceNumber, string invoiceDate, decimal amount, bool isSamsungTv)
        //        {
        //            logger.LogInformation(string.Format("Try to GetIPGVerifyPaymentData.invoiceNumber:{0} , invoiceDate:{1}", invoiceNumber, invoiceDate));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        //            int merchantCode, terminalCode;
        //            string keyContainerName = string.Empty;

        //            try
        //            {
        //                ClientAuth();

        //                if (isSamsungTv)
        //                {
        //                    merchantCode = Settings.SamsungMerchID;
        //                    terminalCode = Settings.SamsungTermID;
        //                    keyContainerName = Settings.SamsungContainerName;
        //                }
        //                else
        //                {
        //                    merchantCode = Settings.EpaymentMerchID;
        //                    terminalCode = Settings.EpaymentTermID;
        //                    keyContainerName = Settings.EpaymentContainerName;
        //                }

        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#", merchantCode, terminalCode, invoiceNumber, invoiceDate, amount, timeStamp);

        //                string sign = SignData(data, keyContainerName);

        //                string finalData = "InvoiceNumber=" + invoiceNumber + "&InvoiceDate=" + invoiceDate + "&MerchantCode=" +
        //                               merchantCode + "&TerminalCode=" + terminalCode + "&Amount=" + amount + "&TimeStamp=" + timeStamp + "&Sign=" + sign;

        //                logger.LogInformation(string.Format("Final data for verify is :{0}", finalData));
        //                result.ResultData = finalData;
        //                result.IsSuccess = true;

        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GetIPGVerifyPaymentData");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("isSamsungTv", isSamsungTv);
        //                logger.LogError(ex, "GetIPGVerifyPaymentData");
        //            }

        //            logger.LogInformation(string.Format("GetIPGVerifyPaymentData finished"));
        //            return result;
        //        }

        //        public ActionResult GetIPGVerifyExternalChargePaymentData(string invoiceNumber, string invoiceDate, decimal amount)
        //        {
        //            logger.LogInformation(string.Format("Try to GetIPGVerifyExternalChargePaymentData.invoiceNumber:{0} , invoiceDate:{1}", invoiceNumber, invoiceDate));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        //            try
        //            {
        //                ClientAuth();

        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#", Settings.ExternalChargeCardMerchID, Settings.ExternalChargeCardTermID, invoiceNumber, invoiceDate, amount, timeStamp);

        //                string sign = SignData(data, Settings.ExternalChargeCardContainerName);

        //                string finalData = "InvoiceNumber=" + invoiceNumber + "&InvoiceDate=" + invoiceDate + "&MerchantCode=" +
        //                               Settings.ExternalChargeCardMerchID + "&TerminalCode=" + Settings.ExternalChargeCardTermID + "&Amount=" + amount + "&TimeStamp=" + timeStamp + "&Sign=" + sign;

        //                logger.LogInformation(string.Format("Final data for externalChargePaymentData is :{0}", finalData));
        //                result.ResultData = finalData;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GetIPGVerifyExternalChargePaymentData");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("amount", amount);
        //                logger.LogError(ex, "GetIPGVerifyExternalChargePaymentData");
        //            }

        //            logger.LogInformation(string.Format("GetIPGVerifyExternalChargePaymentData finished"));
        //            return result;
        //        }

        //        public ActionResult GetIPGDoRefundExternalChargePaymentData(string invoiceNumber, string invoiceDate, decimal amount)
        //        {
        //            logger.LogInformation(string.Format("Try to GetIPGDoRefundExternalChargePaymentData.invoiceNumber:{0} , invoiceDate:{1}", invoiceNumber, invoiceDate));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        //            try
        //            {
        //                ClientAuth();

        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#{6}#", Settings.ExternalChargeCardMerchID, Settings.ExternalChargeCardTermID, invoiceNumber, invoiceDate, amount, (int)MessageCode.Refund, timeStamp);

        //                string sign = SignData(data, Settings.ExternalChargeCardContainerName);

        //                string finalData = "InvoiceNumber=" + invoiceNumber + "&InvoiceDate=" + invoiceDate + "&MerchantCode=" +
        //                               Settings.ExternalChargeCardMerchID + "&TerminalCode=" + Settings.ExternalChargeCardTermID + "&Amount=" + amount + "&TimeStamp=" + timeStamp + "&Action=" + (int)MessageCode.Refund + "&Sign=" + sign;

        //                logger.LogInformation(string.Format("Final data for verify is :{0}", finalData));
        //                result.ResultData = finalData;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GetIPGVerifyExternalChargePaymentData");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                ex.Data.SafeAdd("amount", amount);
        //                logger.LogError(ex, "GetIPGVerifyExternalChargePaymentData");
        //            }

        //            logger.LogInformation(string.Format("GetIPGVerifyExternalChargePaymentData finished"));
        //            return result;
        //        }

        //        public ActionResult GenerateValidPaymentRequestFromIPG(InvoiceDetail invoice, string clientIP, bool isSamsungTv, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation(string.Format("Try to GenerateValidPaymentRequestFromIPG"));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        //            string invoiceDate = DateTime.Now.ToFaDateTime();
        //            string invoiceNmber = GenerateInvoiceNumber();
        //            int merchantCode = 0;
        //            int terminalCode = 0;
        //            string keyContainerName = string.Empty;
        //            try
        //            {
        //                if (isSamsungTv)
        //                {
        //                    merchantCode = Settings.SamsungMerchID;
        //                    terminalCode = Settings.SamsungTermID;
        //                    keyContainerName = Settings.SamsungContainerName;
        //                }
        //                else
        //                {
        //                    merchantCode = Settings.EpaymentMerchID;
        //                    terminalCode = Settings.EpaymentTermID;
        //                    keyContainerName = Settings.EpaymentContainerName;

        //                }
        //                logger.LogInformation(string.Format("generated data is : merchID:{0},TermID:{1},invoiceNumber{2},invoiceDate:{3},Amount:{4},RedirectAddress:{5},Action:{6},TimeStamp:{7}", merchantCode, terminalCode, invoiceNmber, invoiceDate, invoice.Amount, invoice.RedirectAddress, int.Parse(invoice.Action), timeStamp));
        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#{6}#{7}#", merchantCode, terminalCode, invoiceNmber, invoiceDate, invoice.Amount, invoice.RedirectAddress, int.Parse(invoice.Action), timeStamp);

        //                switch (int.Parse(invoice.Action))
        //                {
        //                    case (int)MessageCode.BillPayment:
        //                        if (invoice.BillList.ToSafeString() == "")
        //                            data += string.Format("{0}#{1}#", invoice.BillId, invoice.PaymentId);
        //                        else
        //                            data += string.Format("{0}#", invoice.BillList);
        //                        break;

        //                    case (int)MessageCode.ChargeCard:
        //                        data += string.Format("{0}#", invoice.ChargeCompany);
        //                        break;
        //                }

        //                string sign = SignData(data, keyContainerName);
        //                invoice.MerchantCode = merchantCode.ToString();
        //                invoice.TerminalCode = terminalCode.ToString();
        //                invoice.InvoiceNumber = invoiceNmber;
        //                invoice.InvoiceDate = invoiceDate;
        //                invoice.Sign = sign;
        //                invoice.TimeStamp = timeStamp;
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                PaymentRequest paymentRequest = new PaymentRequest
        //                {
        //                    MerchID = merchantCode,
        //                    TermID = terminalCode,
        //                    InvoiceNumber = invoiceNmber,
        //                    InvoiceDate = invoiceDate,
        //                    Action = int.Parse(invoice.Action),
        //                    TimeStamp = timeStamp,
        //                    RedirectAddress = invoice.RedirectAddress,
        //                    Amount = decimal.Parse(invoice.Amount),
        //                    IsChecked = false,
        //                };

        //                if (int.Parse(invoice.Action) == (int)MessageCode.BillPayment || int.Parse(invoice.Action) == (int)MessageCode.ChargeCard)
        //                {
        //                    var setPaymentRequestDetailsResult = SetPaymentRequestDetails(paymentRequest, invoice);
        //                    if (!setPaymentRequestDetailsResult.IsSuccess) throw new LocalException("SetPaymentRequestDetails was not successful.", setPaymentRequestDetailsResult.Message);
        //                }

        //                db.PaymentRequests.InsertOnSubmit(paymentRequest);
        //                db.SubmitChanges();

        //                result.ResultData = invoice;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GenerateValidPaymentRequestFromIPG");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("amount", invoice.Amount);
        //                ex.Data.SafeAdd("redirectAddress", invoice.RedirectAddress);
        //                ex.Data.SafeAdd("isSamsungTv", isSamsungTv);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                logger.LogError(ex, "GenerateValidPaymentRequestFromIPG");
        //            }
        //            logger.LogInformation(string.Format("GenerateValidPaymentRequestFromIPG is finished"));
        //            return result;
        //        }

        //        public ActionResult GenerateValidExternalChargeCardRequestFromIPG(InvoiceDetail invoice, string clientIP, ModernTerminal mTerminal, int cardAmount)
        //        {
        //            logger.LogInformation(string.Format("Try to GenerateValidExternalChargeCardRequestFromIPG"));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        //            string invoiceDate = DateTime.Now.ToFaDateTime();
        //            string invoiceNmber = GenerateInvoiceNumber();

        //            try
        //            {
        //                logger.LogInformation(string.Format("generated data is : merchID:{0},TermID:{1},invoiceNumber{2},invoiceDate:{3},Amount:{4},RedirectAddress:{5},Action:{6},TimeStamp:{7}", Settings.ExternalChargeCardMerchID, Settings.ExternalChargeCardTermID, invoiceNmber, invoiceDate, invoice.Amount, invoice.RedirectAddress, int.Parse(invoice.Action), timeStamp));
        //                string data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#{6}#{7}#", Settings.ExternalChargeCardMerchID, Settings.ExternalChargeCardTermID, invoiceNmber, invoiceDate, invoice.Amount, invoice.RedirectAddress, int.Parse(invoice.Action), timeStamp);

        //                data += string.Format("{0}#", invoice.ChargeCompany);

        //                string sign = SignData(data, Settings.ExternalChargeCardContainerName);
        //                invoice.MerchantCode = Settings.ExternalChargeCardMerchID.ToString();
        //                invoice.TerminalCode = Settings.ExternalChargeCardTermID.ToString();
        //                invoice.InvoiceNumber = invoiceNmber;
        //                invoice.InvoiceDate = invoiceDate;
        //                invoice.Sign = sign;
        //                invoice.TimeStamp = timeStamp;
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                var conversionResult = GetConversionRate((int)Currency.Dinar, (int)Currency.Rial, clientIP);
        //                if (!conversionResult.IsSuccess) throw new LocalException("error in converting currencies", MessageText.INVALID_DATA);

        //                ExternalChargeCardRequest extChargeCardRequest = new ExternalChargeCardRequest
        //                {
        //                    MerchID = Settings.ExternalChargeCardMerchID,
        //                    TermID = Settings.ExternalChargeCardTermID,
        //                    InvoiceNumber = invoiceNmber,
        //                    InvoiceDate = invoiceDate,
        //                    Action = int.Parse(invoice.Action),
        //                    TimeStamp = timeStamp,
        //                    RedirectAddress = invoice.RedirectAddress,
        //                    Amount = decimal.Parse(invoice.Amount),
        //                    IsChecked = false,
        //                    CardSerial = invoice.CardSerial,
        //                    CurrencyRate = conversionResult.ResultData.ToSafeDecimal(),
        //                    ActionDate = DateTime.Now,
        //                    CardAmount = cardAmount
        //                };

        //                var setPaymentRequestDetailsResult = SetExternalChargeCardRequestDetails(extChargeCardRequest, invoice);
        //                if (!setPaymentRequestDetailsResult.IsSuccess) throw new LocalException("SetPaymentRequestDetails was not successful.", setPaymentRequestDetailsResult.Message);


        //                db.ExternalChargeCardRequests.InsertOnSubmit(extChargeCardRequest);
        //                db.SubmitChanges();

        //                result.ResultData = invoice;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GenerateValidExternalChargeCardRequestFromIPG");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("amount", invoice.Amount);
        //                ex.Data.SafeAdd("redirectAddress", invoice.RedirectAddress);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                logger.LogError(ex, "GenerateValidExternalChargeCardRequestFromIPG");
        //            }

        //            logger.LogInformation(string.Format("GenerateValidExternalChargeCardRequestFromIPG finished"));
        //            return result;
        //        }

        //        public ActionResult GenerateValidTopupRequestFromIPG(InvoiceDetail invoice, string clientIP, ModernTerminal mTerminal, int cardAmount)
        //        {
        //            logger.LogInformation(string.Format("Try to GenerateValidTopupRequestFromIPG"));
        //            ActionResult result = new ActionResult();
        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        //            string invoiceDate = DateTime.Now.ToFaDateTime();
        //            string invoiceNmber = GenerateInvoiceNumber();

        //            try
        //            {
        //                logger.LogInformation(string.Format("generated data is : merchID:{0},TermID:{1},invoiceNumber{2},invoiceDate:{3},Amount:{4},RedirectAddress:{5},Action:{6},TimeStamp:{7},topupNumber:{8}", Settings.EpaymentTopupMerchantID, Settings.EpaymentTopupTerminalID, invoiceNmber, invoiceDate, invoice.Amount, invoice.RedirectAddress, int.Parse(invoice.Action), timeStamp, invoice.TopupNumber));
        //                string data = $"#{Settings.EpaymentTopupMerchantID}#{Settings.EpaymentTopupTerminalID}#{invoiceNmber}#{invoiceDate}#{invoice.Amount}#{invoice.RedirectAddress}#{int.Parse(invoice.Action)}#{timeStamp}#{invoice.ChargeCompany}#{invoice.TopupNumber}#";
        //                string sign = SignData(data, Settings.EpaymentTopupContainerName);
        //                invoice.MerchantCode = Settings.EpaymentTopupMerchantID.ToString();
        //                invoice.TerminalCode = Settings.EpaymentTopupTerminalID.ToString();
        //                invoice.InvoiceNumber = invoiceNmber;
        //                invoice.InvoiceDate = invoiceDate;
        //                invoice.Sign = sign;
        //                invoice.TimeStamp = timeStamp;
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                PaymentRequest paymentRequest = new PaymentRequest
        //                {
        //                    MerchID = Settings.EpaymentTopupMerchantID.ToSafeInt(),
        //                    TermID = Settings.EpaymentTopupTerminalID.ToSafeInt(),
        //                    InvoiceNumber = invoiceNmber,
        //                    InvoiceDate = invoiceDate,
        //                    Action = int.Parse(invoice.Action),
        //                    TimeStamp = timeStamp,
        //                    RedirectAddress = invoice.RedirectAddress,
        //                    Amount = decimal.Parse(invoice.Amount),
        //                    IsChecked = false,

        //                };

        //                if (int.Parse(invoice.Action) == (int)MessageCode.MCITopup)
        //                {
        //                    var setPaymentRequestDetailsResult = SetPaymentRequestDetails(paymentRequest, invoice);
        //                    if (!setPaymentRequestDetailsResult.IsSuccess) throw new LocalException("SetPaymentRequestDetails was not successful.", setPaymentRequestDetailsResult.Message);
        //                }

        //                db.PaymentRequests.InsertOnSubmit(paymentRequest);
        //                db.SubmitChanges();

        //                result.ResultData = invoice;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "GenerateValidTopupRequestFromIPG");
        //            }
        //            catch (Exception ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = MessageText.UNKNOWN_ERROR };
        //                ex.Data.SafeAdd("amount", invoice.Amount);
        //                ex.Data.SafeAdd("redirectAddress", invoice.RedirectAddress);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                logger.LogError(ex);
        //            }

        //            logger.LogInformation("GenerateValidTopupRequestFromIPG finished");
        //            return result;
        //        }

        //        private ActionResult SetPaymentRequestDetails(PaymentRequest paymentRequest, InvoiceDetail invoiceDetail)
        //        {
        //            logger.LogInformation("Try to SetPaymentRequestDetails.");
        //            var result = new ActionResult();

        //            try
        //            {
        //                if (int.Parse(invoiceDetail.Action) == (int)MessageCode.BillPayment)
        //                {
        //                    List<BillInfo> billList = new List<BillInfo>();

        //                    if (invoiceDetail.BillList.ToSafeString() != "")
        //                    {
        //                        string billPaymentXml = Encoding.UTF8.GetString(Convert.FromBase64String(invoiceDetail.BillList));
        //                        billList = Serializer.DeserializeObject<List<BillInfo>>(billPaymentXml.Replace("BillPaymentList", "ArrayOfBillInfo"));
        //                    }
        //                    else
        //                        billList.Add(new BillInfo() { BillId = invoiceDetail.BillId, PaymentId = invoiceDetail.PaymentId });

        //                    foreach (BillInfo billInfo in billList)
        //                    {
        //                        var detail = new PaymentRequestDetail();

        //                        detail.BillId = billInfo.BillId;
        //                        detail.PaymentId = billInfo.PaymentId;
        //                        detail.PaymentRequest = paymentRequest;
        //                        detail.Amount = Utility.GetBillCost(billInfo.PaymentId);
        //                    }
        //                }
        //                else if (int.Parse(invoiceDetail.Action) == (int)MessageCode.ChargeCard)//ChargeCard 
        //                {
        //                    var detail = new PaymentRequestDetail();

        //                    detail.PaymentRequest = paymentRequest;
        //                    detail.ChargeCompany = invoiceDetail.ChargeCompany;
        //                }
        //                else if (int.Parse(invoiceDetail.Action) == (int)MessageCode.MCITopup)//ChargeCard 
        //                {
        //                    var detail = new PaymentRequestDetail();

        //                    detail.PaymentRequest = paymentRequest;
        //                    detail.ChargeCompany = invoiceDetail.ChargeCompany;
        //                    detail.TopupNumber = invoiceDetail.TopupNumber;
        //                }

        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        private ActionResult SetExternalChargeCardRequestDetails(ExternalChargeCardRequest extChargeCardRequest, InvoiceDetail invoiceDetail)
        //        {
        //            logger.LogInformation("Try to SetExternalChargeCardRequestDetails.");
        //            var result = new ActionResult();

        //            try
        //            {
        //                var detail = new ExternalChargeCardRequestDetail();

        //                detail.ExternalChargeCardRequest = extChargeCardRequest;
        //                detail.ChargeCompany = invoiceDetail.ChargeCompany;
        //                detail.ChargeStatus = (int)ChargeCardStatus.Dedicated;
        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "SetExternalChargeCardRequestDetails");
        //            }

        //            return result;
        //        }      

        //        public ActionResult RsaDecrypt(string encryptedText, bool isSamsung)
        //        {
        //            ActionResult result = new ActionResult();
        //            ClientAuth();

        //            try
        //            {
        //                if (isSamsung)
        //                    result.ResultData = Utility.RsaDecrypt(encryptedText, Settings.SamsungContainerName);
        //                else
        //                {
        //                    result.ResultData = Utility.RsaDecrypt(encryptedText, Settings.EpaymentContainerName);
        //                }
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "PaymentServiceRsaDecrypt");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("EncryptedTex", encryptedText);
        //                ex.Data.SafeAdd("isSamsung", isSamsung);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "PaymentServiceRsaDecrypt");
        //            }
        //            return result;
        //        }

        //        public ActionResult UpdatePaymentRequestByeResult(resultObj resultObj, bool isVerified, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            var repService = GWConnectionFactory.GetShaparakRepServiceCon();
        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to UpdatePaymentRequestByeResult. merchID:{0},termId:{1},invoicenumber:{2},invoicedate:{3},invoiceUID:{4}", resultObj.merchantCode, resultObj.terminalCode, resultObj.invoiceNumber, resultObj.invoiceDate, resultObj.transactionReferenceID));
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                PaymentRequest paymentReq = db.PaymentRequests.FirstOrDefault(pay => pay.MerchID == resultObj.merchantCode && pay.TermID == resultObj.terminalCode &&
        //                                                                                     pay.InvoiceNumber == resultObj.invoiceNumber && pay.InvoiceDate == resultObj.invoiceDate);

        //                if (paymentReq == null) throw new LocalException("PaymentRequest not found", MessageText.INVOICE_NOT_FIND, "invoiceNumber", resultObj.invoiceNumber);

        //                if ((resultObj.action != "NOINVOICE" && resultObj.action != "NOTRANSACTON") && paymentReq.Action.ToString() != resultObj.action) throw new LocalException("Paymentrequest action is different from resultObject action", MessageText.BAD_ARGUMENT_SENDED, "requestAction", paymentReq.Action, "checkResultAction", resultObj.action);
        //                if (paymentReq.Amount != resultObj.amount) throw new LocalException("PaymentRequest amount is different from resultObject action", MessageText.BAD_ARGUMENT_SENDED, "reqestAmount", paymentReq.Amount, "resultObjAmount", resultObj.amount);

        //                if (!Convert.ToBoolean(paymentReq.IsChecked))
        //                {
        //                    if (!paymentReq.IsVerified.ToSafeBool())
        //                        paymentReq.IsVerified = isVerified;

        //                    if (Settings.HasBatchBill && resultObj.billResults != null && resultObj.billResults.Any())
        //                        if (resultObj.billResults.Count > 1)
        //                        {
        //                            try
        //                            {
        //                                logger.LogInformation($"Try to GetShaparakBatchNumber. referenceNumber:{resultObj.billResults.FirstOrDefault().referenceNumber},transactionDate:{Convert.ToDateTime(resultObj.billResults.FirstOrDefault().transactionDate)}");
        //                                var batchNumberResult = repService.GetShaparakBatchNumber(resultObj.billResults.FirstOrDefault().referenceNumber, Convert.ToDateTime(resultObj.billResults.FirstOrDefault().transactionDate));
        //                                logger.LogInformation($"GetShaparakBatchNumber finished.IsSuccess:{batchNumberResult.IsSuccess.ToString()} , BatchNumber:{batchNumberResult.ResultData.ToSafeString()}");
        //                                if (batchNumberResult.IsSuccess)
        //                                    paymentReq.BatchBillNumber = (long?)batchNumberResult.ResultData;
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                logger.LogError(ex);
        //                            }
        //                        }
        //                    paymentReq.IsChecked = true;
        //                    paymentReq.InvoiceUID = long.Parse(resultObj.transactionReferenceID);

        //                    if (resultObj.billResults.Count > 0)
        //                    {
        //                        var payReqDetails = db.PaymentRequestDetails.Where(a => a.PaymentRequestID == paymentReq.ID);

        //                        foreach (PaymentRequestDetail detail in payReqDetails)
        //                        {
        //                            var relatedBillResult = resultObj.billResults.SingleOrDefault(a => a.billID == detail.BillId && a.paymentID == detail.PaymentId);

        //                            if (relatedBillResult != null)
        //                            {
        //                                detail.ReferenceNumber = (int)relatedBillResult.referenceNumber;
        //                                detail.TransactionDate = Convert.ToDateTime(relatedBillResult.transactionDate);
        //                                detail.SeqCounter = relatedBillResult.traceNumber;
        //                                detail.IsSuccess = relatedBillResult.result;
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        foreach (PaymentRequestDetail detail in paymentReq.PaymentRequestDetails)
        //                        {
        //                            detail.ReferenceNumber = resultObj.referenceNumber;

        //                            DateTime dateValue;
        //                            if (DateTime.TryParse(resultObj.transactionDate, out dateValue))
        //                                detail.TransactionDate = dateValue;
        //                            else
        //                                detail.TransactionDate = DateTime.Now;

        //                            detail.SeqCounter = resultObj.traceNumber;
        //                            detail.IsSuccess = resultObj.result;
        //                            detail.Amount = resultObj.amount;

        //                            if (resultObj.chargeCard != null)
        //                            {
        //                                ActionResult paymentDecryptRes = RsaDecrypt(resultObj.chargeCard.cardPin, false);
        //                                if (!paymentDecryptRes.IsSuccess) logger.LogError(string.Format("Attention: error in pin rsaDecrypt from payment servic. merchID:{0}, invoiceUID:{1}", resultObj.merchantCode, resultObj.transactionReferenceID));
        //                                detail.CardPin = paymentDecryptRes.ResultData.ToString();

        //                                paymentDecryptRes = RsaDecrypt(resultObj.chargeCard.cardSerial, false);
        //                                if (!paymentDecryptRes.IsSuccess) logger.LogError(string.Format("Attention: error in cardSerial rsaDecrypt from payment servic. merchID:{0}, invoiceUID:{1}", resultObj.merchantCode, resultObj.transactionReferenceID));
        //                                detail.CardSerial = paymentDecryptRes.ResultData.ToString();
        //                            }
        //                        }
        //                    }
        //                    db.SubmitChanges();
        //                }

        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogError(ex, "UpdatePaymentRequestByeResult");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceUID", resultObj.transactionReferenceID);
        //                ex.Data.SafeAdd("merchantCode", resultObj.merchantCode);
        //                ex.Data.SafeAdd("terminalCode", resultObj.terminalCode);
        //                logger.LogError(ex, "UpdatePaymentRequestByeResult");
        //            }
        //            logger.LogInformation("UpdatePaymentRequestByeResult function is finished");
        //            return result;
        //        }

        //        public ActionResult UpdateExternalChargeRequestByeResult(resultObj resultObj, bool isVerified, ModernTerminal mTerminal, string serial, string pin, bool isReversed, int releaseStatus)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                logger.LogInformation($"Start of UpdateExternalChargeRequestByeResult: ChargePin:{pin} , ChargeSerial:{serial}");
        //                logger.LogInformation($"Try to UpdateExternalChargeRequestByeResult. merchID:{resultObj.merchantCode},termId:{resultObj.terminalCode},invoicenumber:{resultObj.invoiceNumber},invoicedate:{resultObj.invoiceDate},invoiceUID:{resultObj.transactionReferenceID}");
        //                ClientAuth();
        //                var db = ConnectionFactory.GetDBCon();

        //                var extChargeReq = db.ExternalChargeCardRequests.FirstOrDefault(pay => pay.MerchID == resultObj.merchantCode && pay.TermID == resultObj.terminalCode &&
        //                                                                                     pay.InvoiceNumber == resultObj.invoiceNumber && pay.InvoiceDate == resultObj.invoiceDate);

        //                if (extChargeReq == null) throw new LocalException("extChargeReq not found", MessageText.INVOICE_NOT_FIND, "invoiceNumber", resultObj.invoiceNumber);

        //                if ((resultObj.action != "NOINVOICE" && resultObj.action != "NOTRANSACTON") && extChargeReq.Action.ToString() != resultObj.action) throw new LocalException("extChargeReq action is different from resultObject action", MessageText.BAD_ARGUMENT_SENDED, "requestAction", extChargeReq.Action, "checkResultAction", resultObj.action);
        //                if (extChargeReq.Amount != resultObj.amount) throw new LocalException("extChargeReq amount is different from resultObject action", MessageText.BAD_ARGUMENT_SENDED, "reqestAmount", extChargeReq.Amount, "resultObjAmount", resultObj.amount);

        //                //if (!Convert.ToBoolean(extChargeReq.IsChecked))
        //                //{
        //                if (!extChargeReq.IsVerified.ToSafeBool())
        //                    extChargeReq.IsVerified = isVerified;

        //                extChargeReq.IsChecked = true;
        //                extChargeReq.InvoiceUID = long.Parse(resultObj.transactionReferenceID);

        //                foreach (ExternalChargeCardRequestDetail detail in extChargeReq.ExternalChargeCardRequestDetails)
        //                {
        //                    detail.ReferenceNumber = resultObj.referenceNumber;

        //                    DateTime dateValue;
        //                    if (DateTime.TryParse(resultObj.transactionDate, out dateValue))
        //                        detail.TransactionDate = dateValue;
        //                    else
        //                        detail.TransactionDate = DateTime.Now;

        //                    detail.SeqCounter = resultObj.traceNumber;
        //                    detail.IsSuccessPayment = resultObj.result;
        //                    detail.Amount = resultObj.amount;
        //                    detail.CardSerial = serial;
        //                    detail.CardPin = pin;
        //                    detail.IsReversed = isReversed;
        //                    detail.ChargeStatus = releaseStatus;
        //                }

        //                db.SubmitChanges();
        //                //}

        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogError(ex, "UpdateExternalChargeRequestByeResult");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceUID", resultObj.transactionReferenceID);
        //                ex.Data.SafeAdd("merchantCode", resultObj.merchantCode);
        //                ex.Data.SafeAdd("terminalCode", resultObj.terminalCode);
        //                logger.LogError(ex, "UpdateExternalChargeRequestByeResult");
        //            }
        //            logger.LogInformation("UpdateExternalChargeRequestByeResult function finished");
        //            return result;
        //        }

        //        private static string GenerateInvoiceNumber() //s must check the result of this change
        //        {
        //            string invoiceNmber = "";
        //            invoiceNmber = (DateTime.Now.Hour * 3600 + DateTime.Now.Minute * 60 + DateTime.Now.Second).ToString() + _rd.Next(1, 1000000);
        //            return invoiceNmber;
        //        }

        //        private static Random _rd = new Random();

        //        private static int _timeoutCounter = 0;
        //        private static int _timeoutCountToSMS = Settings.TimeOutCountToSMS;
        //        private static string[] _timeOutMobiles = Settings.TimeOutMobiles.ToSafeString().Split(',');

        //        public ActionResult DoPayment(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, long invoiceUID, ulong loadCard, string clientIP, ModernTerminal terminal, long parentLogId, string irprRecord, string transactionId, string docDescription, string cardHolderMobileNo = null)
        //        {
        //            return DoPaymentByLanguage(cardnumber, pin2, cvv2, expireMonth, expireYear, invoiceUID, loadCard, clientIP, terminal, parentLogId, irprRecord, UiLanguages.Fa, transactionId, "", "", 0, docDescription, cardHolderMobileNo: cardHolderMobileNo);
        //        }

        //        public ActionResult DoPaymentByLanguage(string cardnumber, string pin2, string cvv2, int expireMonth,
        //            int expireYear, long invoiceUID, ulong loadCard, string clientIP, ModernTerminal terminal, long parentLogId,
        //            string irprRecord, UiLanguages language, string transactionId, string multiPaymentData,
        //            string transactionDate, int seqCounter, string docDescription, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation(string.Format("DoPayment Function is started for cardnumber: {0}, with request of clientIP: {1}, invoiceUID: {2}, ModernTerminal: {3}, loadCard: {4}, irprRecord:{5} , transactionId:{6}, multiPaymentData:{7}, transactionDate:{8},seqCounter:{9} , cardHolderMobileNo:{10}", cardnumber.ToCardNumDisplayFormat(), clientIP, invoiceUID, terminal, loadCard, irprRecord, transactionId, multiPaymentData, transactionDate, seqCounter, cardHolderMobileNo));
        //            ActionResult result = new ActionResult();
        //            EPaymentMessage ePaymentMessage = null;
        //            Invoice invoice = null;
        //            bool loadCardResult;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            Transaction transaction = null;
        //            IrPrRecord irPr = null;
        //            try
        //            {
        //                language.Set();
        //                ClientAuth(transactionId);

        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(language, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message);
        //                    }
        //                }


        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }
        //                //using (SysTransaction.TransactionScope transactionScope = new SysTransaction.TransactionScope())
        //                //{
        //                //    db.ExecuteCommand("set deadlock_priority HIGH"); 
        //                invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);

        //                if (!string.IsNullOrEmpty(irprRecord))
        //                    irPr = db.IrPrRecords.FirstOrDefault(i => i.InvoiceUID == invoiceUID);

        //                ActionResult actionResult = CheckInvoiceState(invoice, parentLogId, language);
        //                if (!actionResult.IsSuccess) throw new LocalException("Invoice is not ok", actionResult.Message, MessageResult.InternalError);

        //                actionResult = CheckTerminalRestrictTime(invoice.Terminal, parentLogId, language);
        //                if (!actionResult.IsSuccess) throw new LocalException("DoPayment is on RestrictTime of Terminal", actionResult.Message, MessageResult.InternalError);


        //                ePaymentMessage = new EPaymentMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    MerchantCode = invoice.MerchID,
        //                    TerminalCode = invoice.TermID,
        //                    InvoiceNumber = invoice.InvoiceNumber,
        //                    InvoiceDate = invoice.InvoiceDate,
        //                    Amount = (long)invoice.Amount,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    InvoiceUID = invoiceUID,
        //                    IrPrRecord = irprRecord,
        //                    MultiPaymentData = multiPaymentData,
        //                    DocDescription = docDescription,
        //                    AppName = appName,
        //                    PIDN = Settings.HasPIDN ? invoice.PIDN : null,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                if (Settings.SetSeqNumberTranDateByCaller)
        //                {
        //                    if (!string.IsNullOrEmpty(transactionDate) && seqCounter != 0)
        //                    {
        //                        ValidateCustomTrxDate(transactionDate, language);

        //                        ePaymentMessage.TransactionDate = Utility.ToFormatedString(Convert.ToDateTime(transactionDate));
        //                        ePaymentMessage.SeqCounter = seqCounter;
        //                    }
        //                }

        //                EPaymentRM responseMessage = (EPaymentRM)MessageManager.Send(ePaymentMessage);
        //                result.SeqNumber = ePaymentMessage.SeqCounter;
        //                result.TransDate = ePaymentMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(ePaymentMessage.ReferenceNumber)) : ePaymentMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(ePaymentMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;
        //                if (responseMessage != null)
        //                    result.ResultData = responseMessage.UnqReferenceNumber;

        //                if (responseMessage == null)
        //                {
        //                    invoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                    throw new LocalException("no response from switch", MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language), MessageResult.NoResponse);
        //                }

        //                if (!string.IsNullOrEmpty(responseMessage.IrPrRecordRS) && irPr != null)
        //                {
        //                    irPr.IrPrResponse = responseMessage.IrPrRecordRS;
        //                    result.ObjArray = new object[1];
        //                    result.ObjArray[0] = responseMessage.IrPrRecordRS;
        //                }

        //#if (Test)
        //                responseMessage.XrmInfo = "|20|1|2|3|4|5|6|";
        //#endif

        //                if (!string.IsNullOrEmpty(responseMessage.XrmInfo))
        //                {
        //                    logger.LogInformation(string.Format("responseMessage.XrmInfo is not empty :{0}", responseMessage.XrmInfo));

        //                    var dt = new DataTable();
        //                    result.ResultLists = new DataSet();
        //                    result.ResultLists.Tables.Add(dt);

        //                    dt.Columns.Add("Xrminfo", typeof(string));
        //                    DataRow dr = dt.NewRow();
        //                    dr["Xrminfo"] = responseMessage.XrmInfo.ToSafeString();
        //                    dt.Rows.Add(dr);
        //                }

        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = ePaymentMessage.SeqCounter;
        //                    result.TransDate = ePaymentMessage.TransactionDate;
        //                    //result.RefrenceNumber = ePaymentMessage.ReferenceNumber;
        //                    invoice.TransactionDate = Convert.ToDateTime(ePaymentMessage.TransactionDate);
        //                    if (invoice.Terminal.TwoStep)
        //                        invoice.VerificationState = (int)PaymentVerification.VerifySuspend;
        //                    else
        //                    {
        //                        invoice.VerificationState = (int)PaymentVerification.Verified;
        //                        var subPayments = invoice.InvoiceSubPayments;
        //                        foreach (InvoiceSubPayment subPay in subPayments)
        //                        {
        //                            subPay.Status = (int)SubPayStatus.Active;
        //                        }
        //                    }

        //                    if (Settings.QrCodeEnabled)
        //                    {
        //                        try
        //                        {
        //                            var updateThread = new Thread(() => UpdateClientUI(invoiceUID, (new
        //                            {
        //                                invoiceUID = invoiceUID.ToString(),
        //                                CardNumber = cardnumber.ToLangString().ToCardNumDisplayFormat(),
        //                                SeqCounter = ePaymentMessage.SeqCounter,
        //                                TransactionDate = ePaymentMessage.TransactionDate,
        //                                RN = ePaymentMessage.ReferenceNumber,
        //                                Issuer = BanksManagement.GetBankByBin(cardnumber.Substring(0, 6).ToSafeInt())?.Name
        //                            }).ToJson()));
        //                            updateThread.Start();
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            logger.LogError(ex);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    result.Message = responseMessage.ResultMessage;
        //                    invoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                }
        //                transaction = new Transaction(cardnumber)
        //                {
        //                    ReferenceNumber = (int)ePaymentMessage.ReferenceNumber,
        //                    TransactionDate = (string.IsNullOrEmpty(ePaymentMessage.TransactionDate))
        //                            ? DateTime.Now
        //                            : Convert.ToDateTime(ePaymentMessage.TransactionDate),
        //                    SeqCounter = ePaymentMessage.SeqCounter,
        //                    InvoiceUID = invoice.InvoiceUID,
        //                    CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                    IsSuccess = result.IsSuccess,
        //                    TransKind = (int)ePaymentMessage.Code,
        //                    Amount = invoice.Amount,
        //                    ClientIP = clientIP,
        //                    Result = (short?)responseMessage.Result,
        //                    MTerminalTyp = (byte?)terminal,
        //                    TermID = invoice.TermID,
        //                    UnqReferenceNumber = responseMessage.UnqReferenceNumber,
        //                    TransactionId = transactionId == "" ? null : transactionId,
        //                };

        //                if (!string.IsNullOrEmpty(transactionId))
        //                    db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    MerchantCode = invoice.MerchID,
        //                    TerminalCode = invoice.TermID,
        //                    AppName = ePaymentMessage.AppName,
        //                    PhoneNumber = ePaymentMessage.CardHolderMobileNo,
        //                };

        //                db.TransactionDetails.InsertOnSubmit(transDetail);
        //                db.Transactions.InsertOnSubmit(transaction);


        //                db.SubmitChanges();
        //                //TODO TransactionRedis
        //                _timeoutCounter = 0;
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "DoPayment", LogActivityType.DoPayment, true, parentLogId);
        //                if (ex.ResultMessage == MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language) && ePaymentMessage != null)
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)ePaymentMessage.ReferenceNumber,
        //                        TransactionDate = (string.IsNullOrEmpty(ePaymentMessage.TransactionDate))
        //                                ? DateTime.Now
        //                                : Convert.ToDateTime(ePaymentMessage.TransactionDate),
        //                        SeqCounter = ePaymentMessage.SeqCounter,
        //                        Invoice = invoice,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)ePaymentMessage.Code,
        //                        Amount = invoice.Amount,
        //                        ClientIP = clientIP,
        //                        Result = (short?)((string.IsNullOrEmpty(ePaymentMessage.TransactionDate)) ? -2 : -1),
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = invoice.TermID,
        //                        TransactionId = transactionId == "" ? null : transactionId,
        //                    };
        //                    if (!string.IsNullOrEmpty(transactionId))
        //                        db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                    var transDetail = new TransactionDetail(transaction)
        //                    {
        //                        MerchantCode = invoice.MerchID,
        //                        TerminalCode = invoice.TermID,
        //                        AppName = ePaymentMessage.AppName,
        //                        PhoneNumber = ePaymentMessage.CardHolderMobileNo,
        //                    };

        //                    db.TransactionDetails.InsertOnSubmit(transDetail);
        //                    db.Transactions.InsertOnSubmit(transaction);
        //                    try
        //                    {
        //                        db.SubmitChanges();
        //                        //TODO TransactionRedis
        //                    }
        //                    catch (Exception exc)
        //                    {
        //                        int mid = 0, tid = 0;
        //                        if (invoice != null)
        //                        {
        //                            mid = invoice.MerchID.ToSafeInt();
        //                            tid = invoice.TermID.ToSafeInt();
        //                        }
        //                        logger.LogWarning(exc, "DoPayment --> LocalException", LogActivityType.DoPayment, true, mid, tid, parentLogId);

        //                        SqlException sqlException = exc as SqlException;
        //                        if ((sqlException != null && (sqlException.Number == 1205 || sqlException.Number == 2627)) || exc is ChangeConflictException)
        //                        //2627 is unique constraint (includes primary key),1205 is deadlock.
        //                        {
        //                            logger.LogWarning(string.Format("{0} occured. Retrying to insert transaction again.invoiceUID:{1}", sqlException != null ? "sqlException" : "ChangeConflictException", invoice.InvoiceUID));

        //                            GatewayDBDataContext dataContext = ConnectionFactory.GetDBCon();
        //                            Invoice thisInvoice = dataContext.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);

        //                            transaction = new Transaction(cardnumber)
        //                            {
        //                                ReferenceNumber = (int)ePaymentMessage.ReferenceNumber,
        //                                TransactionDate = (string.IsNullOrEmpty(ePaymentMessage.TransactionDate))
        //                                        ? DateTime.Now
        //                                        : Convert.ToDateTime(ePaymentMessage.TransactionDate),
        //                                SeqCounter = ePaymentMessage.SeqCounter,
        //                                Invoice = thisInvoice,
        //                                CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                                IsSuccess = false,
        //                                TransKind = (int)ePaymentMessage.Code,
        //                                Amount = thisInvoice.Amount,
        //                                ClientIP = clientIP,
        //                                Result = (short?)((string.IsNullOrEmpty(ePaymentMessage.TransactionDate)) ? -2 : -1),
        //                                MTerminalTyp = (byte?)terminal,
        //                                TermID = thisInvoice.TermID,
        //                                TransactionId = transactionId == "" ? null : transactionId,
        //                            };

        //                            if (!string.IsNullOrEmpty(transactionId))
        //                                dataContext.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                            dataContext.Transactions.InsertOnSubmit(transaction);
        //                            dataContext.SubmitChanges();
        //                            //TODO TransactionRedis
        //                        }

        //                    }
        //                }
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("IsSuccess", result.IsSuccess);
        //                ex.Data.SafeAdd("terminal", terminal);
        //                ex.Data.SafeAdd("RefrenceNumber", result.RefrenceNumber);
        //                ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                logger.LogError(ex, "DoPayment Function", true, LogActivityType.DoPayment, parentLogId);

        //                SendTimeOutSMS();
        //                if (result.IsSuccess)
        //                {
        //                    if (ex is ChangeConflictException)
        //                    {
        //                        logger.LogError("ChangeConflictException occured in DoPaymnentByLanguage. Trying to resolve ...");
        //                        LogChangeConflictExceptions(db.ChangeConflicts, ex);
        //                        db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
        //                    }

        //                    try
        //                    {// if exception is sqlException
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("Retry Insert Done successfully InvoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                    }
        //                    catch (Exception exception)
        //                    {
        //                        logger.LogError(exception, "DoPayment Function --> Retry to Insert TimeOutPayment Transaction");
        //                        ActionResult reverseResult = SendReverse(transaction.ReferenceNumber, transaction.SeqCounter,
        //                                                                 transaction.TransactionDate, transaction.CardNumber,
        //                                                                 (ModernTerminal)transaction.MTerminalTyp, (int)transaction.TransKind,
        //                                                                 transaction.Invoice.MerchID, transaction.Invoice.TermID,
        //                                                                 clientIP, transaction.Amount, invoiceUID, string.Empty, parentLogId);

        //                        if (reverseResult.IsSuccess)
        //                        {
        //                            logger.LogInformation(string.Format("OnException --> Payment successfully reversed. invoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                            try
        //                            {
        //                                GatewayDBDataContext dataContext = ConnectionFactory.GetDBCon();
        //                                Invoice thisInvoice = dataContext.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                                thisInvoice.VerificationState = (int)PaymentVerification.SystemError;
        //                                dataContext.SubmitChanges();
        //                                logger.LogInformation(string.Format("Update PaymentVerification.SystemError Done successfully InvoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                            }
        //                            catch (Exception exc)
        //                            {
        //                                logger.LogError(exc, "!!!!!!! NotInsertedPayment, Error in update PaymentVerification.SystemError on invoice why?????!!!!!!");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            logger.LogError(string.Format("!!!!!!!!!!!!!! NotInsertedPayment, Reverse Payment was not successfull .invoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                            MessageManager.PrepareTransactionForReverse(transaction.ReferenceNumber, transaction.TransactionDate, null, null);
        //                        }

        //                        result.IsSuccess = !reverseResult.IsSuccess;
        //                        result.Message = MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language);
        //                    }
        //                }
        //            }
        //            logger.LogInformation(string.Format("DoPayment Function is finished for cardnumber: {0}, with request of clientIP: {1}, invoiceUID: {2}, ModernTerminal: {3}", cardnumber.ToCardNumDisplayFormat(), clientIP, invoiceUID, terminal));
        //            return result;
        //        }

        //        private void UpdateClientUI(long invoiceUID, string data)
        //        {
        //            try
        //            {
        //                logger.LogInformation($"try to UpdateClientUI,uid:{invoiceUID},data:{data}");
        //                //var srv = new NotificationService.NotifyService();
        //                //srv.Notify(invoiceUID.ToString(), data);

        //                //string endpoint = Settings.SignalRServerPath + "/api/notify/NotifyClient";
        //                string parameters = $"invoiceUID={invoiceUID}&data={data}";

        //                //using (WebClient wc = new WebClient())
        //                //{
        //                //    wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
        //                //    string HtmlResult = wc.UploadString(endpoint, parameters);
        //                //}
        //                PostData(Settings.SignalRServerPath + "/api/notify/NotifyClient", parameters);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }
        //        }

        //        private static HttpWebResponse PostData(string address, string data)
        //        {
        //            var request = (HttpWebRequest)WebRequest.Create(address);

        //            var textArray = Encoding.UTF8.GetBytes(data);
        //            request.Method = "POST";
        //            request.ContentType = "application/x-www-form-urlencoded";
        //            request.ContentLength = textArray.Length;
        //            request.GetRequestStream().Write(textArray, 0, textArray.Length);
        //            var response = (HttpWebResponse)request.GetResponse();
        //            return response;
        //        }

        //        private ActionResult CheckInvoiceState(Invoice invoice, long parentLogId = 0, UiLanguages language = UiLanguages.Fa)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                if (invoice == null) throw new LocalException("Invoice Number not found", Messages.BadArgumentSended, MessageResult.InternalError, 0, 0);
        //                if (invoice.VerificationState == (int)PaymentVerification.SystemError) throw new LocalException("this invoice reversed before because of insert error", Messages.DuplicateInvoice, MessageResult.InternalError, 0, 0, "invoiceUID", invoice.InvoiceUID);
        //                if (invoice.VerificationState == (int)PaymentVerification.Verified || invoice.VerificationState == (int)PaymentVerification.Reversed || invoice.VerificationState == (int)PaymentVerification.VerifySuspend) throw new LocalException("this transaction has been sent before now", Messages.PaymentAlreadyFinished, MessageResult.InternalError, 0, 0, "invoiceUID", invoice.InvoiceUID);
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "CheckInvoiceState", LogActivityType.DoPayment, true, parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = Messages.UnknownError.Message;
        //                logger.LogError(ex, "CheckInvoiceState", true);
        //            }

        //            return result;
        //        }

        //        private void SendTimeOutSMS()
        //        {
        //            logger.LogInformation(string.Format("Try to send timeout sms, timeoutCounter :{0} ,timeoutCountToSMS: {1}", _timeoutCounter, _timeoutCountToSMS));
        //            _timeoutCounter++;
        //            if (_timeoutCounter >= _timeoutCountToSMS)
        //            {
        //                foreach (string mobileNumber in _timeOutMobiles)
        //                {
        //                    (new UserManager()).SendSMSMessage(mobileNumber, Settings.TimeOutSMSText);
        //                }
        //                _timeoutCounter = 0;
        //            }
        //        }

        //        public ActionResult VerifyPayment(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string timeStamp, string signature, string clientIP, ModernTerminal terminal, long parentLogId, string jsonData = null)
        //        {
        //            return VerifyPaymentEx(invoiceNumber, invoiceDate, amount, merchantCode, terminalCode, timeStamp, signature, clientIP, terminal, parentLogId, false, jsonData);
        //        }

        //        public ActionResult VerifyPaymentEx(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string timeStamp, string signature, string clientIP, ModernTerminal terminal, long parentLogId, bool includeCardnumber, string jsonData = null)
        //        {
        //            logger.LogInformation(string.Format("VerifyPayment Function is started for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3}, amount: {4}, clientIP: {5}, ModernTerminal: {6} ", merchantCode, terminalCode, invoiceNumber, invoiceDate, amount, clientIP, terminal));
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                ClientAuth();

        //                string data;
        //                if (string.IsNullOrWhiteSpace(jsonData))
        //                    data = string.Format("#{0}#{1}#{2}#{3}#{4}#{5}#", merchantCode, terminalCode, invoiceNumber, invoiceDate, amount, timeStamp);
        //                else data = jsonData;

        //                var checkSignResult = Utility.CheckChannelSignature(data, merchantCode, terminalCode, signature, terminal, null, LogActivityType.VerifyPayment, parentLogId);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, MessageResult.ErrorTransactionInvalid, "data", data, "signature", signature);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Terminal thisTerm = checkSignResult.ResultData != null ? (Terminal)checkSignResult.ResultData : db.Terminals.SingleOrDefault(term => term.MerchID == merchantCode && term.TermID == terminalCode);
        //                if (thisTerm == null) throw new LocalException("Merchant or Terminal is unrecognized or not allowed", Messages.MerchantDoseNotExists, "MerchantCode", merchantCode.ToSafeString(), "TerminalCode", terminalCode.ToSafeString());

        //                if (!thisTerm.TwoStep) throw new LocalException("TwoStep Payment is not allowed for this merchant", Messages.NotAllowedOperation, MessageResult.InternalError, terminalCode, merchantCode, "TermID", thisTerm.TermID);

        //                Invoice thisInvoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceNumber == invoiceNumber &&
        //                                                           inv.InvoiceDate == invoiceDate && inv.MerchID == merchantCode &&
        //                                                           inv.TermID == terminalCode);

        //                if (thisInvoice == null) throw new LocalException("No invoice found", Messages.InvoiceNotFind, MessageResult.ErrorTransactionInvalid, terminalCode, merchantCode, "merchantCode", merchantCode, "invoiceNumber", invoiceNumber, "invoiceDate", invoiceDate);

        //                if (thisInvoice.Amount != amount) throw new LocalException("Invalid amount for this invoice", Messages.InvalidInvoiceAmount, MessageResult.Unknown, terminalCode, merchantCode, "invoiceAmount", thisInvoice.Amount, "amount", amount);

        //                if (thisInvoice.VerificationState == (int)PaymentVerification.InvoiceRegistered)
        //                    throw new LocalException("No transaction to verify for this invoice", Messages.PaymentNotExists, MessageResult.ErrorTransactionInvalid, terminalCode, merchantCode, "merchantCode", merchantCode, "invoiceNumber", invoiceNumber, "invoiceDate", invoiceDate);

        //                if (thisInvoice.VerificationState == (int)PaymentVerification.Reversed)
        //                    throw new LocalException("the transaction is refunded", Messages.PaymentAlreadyRefunded, MessageResult.ErrorTransactionInvalid, terminalCode, merchantCode, "invoiceUID", thisInvoice.InvoiceUID);

        //                if (thisInvoice.VerificationState == (int)PaymentVerification.FailedPayment || thisInvoice.VerificationState == (int)PaymentVerification.SystemError)
        //                    throw new LocalException("failed transaction can not verify", Messages.InvalidInvoiceToVerify, MessageResult.ErrorTransactionInvalid, terminalCode, merchantCode, "invoiceUID", thisInvoice.InvoiceUID);

        //                if (thisInvoice.VerificationState == (int)PaymentVerification.VerifySuspend && SqlMethods.DateDiffMinute(thisInvoice.TransactionDate.Value, DateTime.Now) >= thisInvoice.Terminal.Timeout)
        //                    throw new LocalException("verify time is over", Messages.InvalidInvoiceToVerify, MessageResult.ErrorTransactionInvalid, terminalCode, merchantCode, "invoiceUID", thisInvoice.InvoiceUID, "transactionDate", thisInvoice.TransactionDate);

        //                if (thisInvoice.VerificationState != (int)PaymentVerification.Verified)
        //                {
        //                    thisInvoice.VerificationState = (int)PaymentVerification.Verified;

        //                    if (thisTerm.HasInstantConfirmation.ToSafeBool())
        //                    {
        //                        if (PrepareTransactionForConfirm(db, thisInvoice.InvoiceUID))
        //                            thisInvoice.IsConfirmed = true;
        //                    }


        //                    var subPayments = thisInvoice.InvoiceSubPayments;
        //                    foreach (InvoiceSubPayment subPay in subPayments)
        //                    {
        //                        subPay.Status = (int)SubPayStatus.Active;
        //                    }
        //                    db.SubmitChanges();

        //                    var remaingTimeUntilTimeout = (thisInvoice.Terminal.Timeout * 60 * 1000) - (DateTime.Now.Subtract(thisInvoice.TransactionDate.Value)).TotalMilliseconds;
        //                    if (remaingTimeUntilTimeout < 1000)
        //                        logger.LogInformation(string.Format("VerifyPayment -> DateTime.Now:{0} ,TransactionDate:{1} , Terminal.Timeout:{2} , remaining Time until time out(in miliseconds):{3}", DateTime.Now, thisInvoice.TransactionDate.Value, thisInvoice.Terminal.Timeout, remaingTimeUntilTimeout));
        //                }
        //                MerchantAction mAction = db.MerchantActions.FirstOrDefault(inv => inv.InvoiceUID == thisInvoice.InvoiceUID && inv.Action == (int)MerchantAct.DoVerify);

        //                if (mAction != null)
        //                {
        //                    mAction.TimeStamp = timeStamp;
        //                    mAction.Signature = signature;
        //                }
        //                else
        //                {
        //                    mAction = new MerchantAction
        //                    {
        //                        InvoiceUID = thisInvoice.InvoiceUID,
        //                        Action = (int)MerchantAct.DoVerify,
        //                        TimeStamp = timeStamp,
        //                        Signature = signature
        //                    };
        //                    db.MerchantActions.InsertOnSubmit(mAction);
        //                }
        //                db.SubmitChanges();

        //                if (includeCardnumber)
        //                {
        //                    var relatedTrx = db.Transactions.Select(a => new { a.HashedCardNumber, a.MaskedCardNumber, a.InvoiceUID, a.IsSuccess, a.UnqReferenceNumber }).FirstOrDefault(a => a.InvoiceUID == thisInvoice.InvoiceUID && a.IsSuccess == true);

        //                    if (relatedTrx != null)
        //                        result.ResultData = relatedTrx.MaskedCardNumber + "#" + relatedTrx.HashedCardNumber + "#" + relatedTrx.UnqReferenceNumber?.Trim();
        //                }

        //                result.IsSuccess = true;
        //                logger.LogInformation(string.Format("VerifyPayment was successfull for merchantCode: {0}, invoiceNumber: {1}", merchantCode, invoiceNumber));
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "VerifyPayment", LogActivityType.VerifyPayment, true, merchantCode, terminalCode, parentLogId);
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                logger.LogError(ex, "VerifyPayment", true, LogActivityType.VerifyPayment, parentLogId);
        //                SqlException sqlException = ex as SqlException;
        //                if ((sqlException != null && (sqlException.Number == 1205 || sqlException.Number == 2627)) || ex is ChangeConflictException)
        //                {
        //                    logger.LogInformation("Recursive verify payment is started");
        //                    result = VerifyPayment(invoiceNumber, invoiceDate, amount, merchantCode, terminalCode, timeStamp, signature, clientIP, terminal, parentLogId);
        //                    return result;
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.IsSuccess = false;
        //            }
        //            logger.LogInformation(string.Format("VerifyPayment Function is finished for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3}, amount: {4}, clientIP: {5}, terminal: {6} ", merchantCode, terminalCode, invoiceNumber, invoiceDate, amount, clientIP, terminal));
        //            return result;
        //        }

        //        private bool PrepareTransactionForConfirm(GatewayDBDataContext db, long invoiceUID)
        //        {
        //            logger.LogInformation($"try to PrepareTransactionForConfirm. invoiceUID:{invoiceUID}");

        //            var result = false;

        //            try
        //            {
        //                var relatedTrx = db.Transactions.FirstOrDefault(a => a.InvoiceUID == invoiceUID && a.IsSuccess == true);
        //                if (relatedTrx != null && relatedTrx.TransKind == (int)MessageCode.EPayment)
        //                {
        //                    var newConfirmationJob = new ConfirmJobInfo()
        //                    {
        //                        ReferenceNumber = relatedTrx.ReferenceNumber,
        //                        TransactionDate = relatedTrx.TransactionDate,
        //                        Counter = 0,
        //                        Deleted = false
        //                    };

        //                    db.ConfirmJobInfos.InsertOnSubmit(newConfirmationJob);
        //                }

        //                result = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }

        //            logger.LogInformation("end of PrepareTransactionForConfirm.");
        //            return result;
        //        }

        //        private ActionResult GetInvoiceSubPayments(string subPayments, long invoiceUID, decimal invoiceAmount, Terminal thisterminal)
        //        {
        //            List<InvoiceSubPayment> subPayInsertList;
        //            string subPaymentXmlText = "";
        //            InvoiceSubPayment invSubPayment;
        //            ActionResult result = new ActionResult();
        //            decimal totalAmount = 0;
        //            ActionResult checkDepositsNameResult = new ActionResult();
        //            KeyValuePair<string, string>[] validDepositsNameStrArray = null;
        //            SubPaymentList subPaymentList = new SubPaymentList();
        //            try
        //            {

        //                try
        //                {
        //                    subPaymentXmlText = Encoding.UTF8.GetString(Convert.FromBase64String(subPayments));
        //                    subPaymentList = Serializer.DeserializeObject<SubPaymentList>(subPaymentXmlText);

        //                }
        //                catch (Exception ex)
        //                {
        //                    throw new LocalException("Could not deserilize object", Messages.IncorrectSubPaymentListFormat);
        //                }

        //                var hasDublicateSubId = subPaymentList.SubPayments.GroupBy(a => a.SubPayID).Select(a => new { Count = a.Count() }).Any(a => a.Count > 1);
        //                if (hasDublicateSubId) throw new LocalException("Invoice has duplicate subpay Id", Messages.IncorrectSubPaymentListFormat);

        //                subPayInsertList = new List<InvoiceSubPayment>();
        //                var depositNumbers = new List<string>();
        //                var shebaNumbers = new List<Pair>();

        //                for (int i = 0; i < subPaymentList.SubPayments.Count; i++)
        //                {
        //                    var acc = subPaymentList.SubPayments[i].Account;
        //                    MultiPaymentTransferType accType;

        //                    if (Fanap.IPG.Common.CommonUtility.CheckAccountNum(acc)) accType = MultiPaymentTransferType.ToAccount;
        //                    else if (Fanap.IPG.Common.CommonUtility.CheckShebaNum(acc)) accType = MultiPaymentTransferType.ToSheba;
        //                    else throw new LocalException("Account is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT);
        //                    if (!(Settings.AcceptMultiTransferTypeInMultiPayment && thisterminal.MultiPaymentTransferType == (int)MultiPaymentTransferType.ToBoth))
        //                    {
        //                        if (thisterminal.MultiPaymentTransferType != (int)accType)
        //                            throw new LocalException("Terminal TransferType and input TransferType are different.", Messages.IncorrectSubPaymentListFormat, "Account", subPaymentList.SubPayments[i].Account, "thisterminal.MultiPaymentTransferType", thisterminal.MultiPaymentTransferType.ToString());
        //                    }

        //                    if (subPaymentList.SubPayments[i].Amount < 0 || subPaymentList.SubPayments[i].SubPayID < 0)
        //                        throw new LocalException("SubPayment string is not in a valid format", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "Today", DateTime.Now.Date, "SubPayments", subPaymentXmlText);

        //                    DateTime subPaymentDate = new DateTime();
        //                    if (!DateTime.TryParse(subPaymentList.SubPayments[i].Date, out subPaymentDate))
        //                        throw new LocalException("SubPayment date is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "Today", DateTime.Now.Date, "SubPaymentDate", subPaymentList.SubPayments[i].Date);

        //                    if (subPaymentDate.Date < DateTime.Now.Date)
        //                        throw new LocalException("SubPayment date is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "Today", DateTime.Now.Date, "SubPaymentDate", subPaymentList.SubPayments[i].Date);

        //                    if (accType == MultiPaymentTransferType.ToAccount)
        //                        depositNumbers.Add(subPaymentList.SubPayments[i].Account);
        //                    else if (accType == MultiPaymentTransferType.ToSheba)
        //                    {
        //                        var checkShebaResult = MBService.GetShebaInfo(subPaymentList.SubPayments[i].Account);
        //                        if (!checkShebaResult.IsSuccess) throw new LocalException("Error in GetShebaInfo", checkShebaResult.Message, MessageResult.InternalError, "ShebaNumber", subPaymentList.SubPayments[i].Account);

        //                        shebaNumbers.Add(new Pair(subPaymentList.SubPayments[i].Account, checkShebaResult.ResultData.ToString()));
        //                    }

        //                    if (!string.IsNullOrEmpty(thisterminal.ValidAccountList) && !thisterminal.ValidAccountList.ToSafeString().Split(',').Contains(acc))
        //                        throw new LocalException("Invalid Account Number.", Messages.WrongInputAccountInSubPayment, "merchId", thisterminal.MerchID.ToSafeString(), "termId", thisterminal.TermID.ToSafeString(), "subpayAccount", acc);

        //                    totalAmount += subPaymentList.SubPayments[i].Amount;
        //                }

        //                if (totalAmount > invoiceAmount)
        //                    throw new LocalException("SubPayments total amount is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "SubPaymentsTotalAmount", totalAmount, "InvoiceAmount", invoiceAmount);

        //                if (depositNumbers.Any())
        //                {
        //                    checkDepositsNameResult = MBService.GetDepositListFullInfo(depositNumbers.ToArray());
        //                    if (!checkDepositsNameResult.IsSuccess) throw new LocalException("Error in GetDepositListInfo", checkDepositsNameResult.Message, MessageResult.InternalError);

        //                    validDepositsNameStrArray = (KeyValuePair<string, string>[])checkDepositsNameResult.ResultData;

        //                    foreach (string acc in depositNumbers)
        //                        if (validDepositsNameStrArray.FirstOrDefault(d => d.Key == acc).Key == null)
        //                            throw new LocalException("InvalidDepositNumber", MessageText.INVALID_DEPOSITNUMBER, MessageResult.InternalError, "depositNumber", acc);
        //                }

        //                for (int i = 0; i < subPaymentList.SubPayments.Count; i++)
        //                {
        //                    var transferType = GetAccountTransferType(subPaymentList.SubPayments[i].Account);
        //                    if (transferType == null) throw new LocalException("Account transfer type is not valid", Messages.InvalidDepositNumber);

        //                    invSubPayment = new InvoiceSubPayment
        //                    {
        //                        SubPayID = subPaymentList.SubPayments[i].SubPayID,
        //                        Account = subPaymentList.SubPayments[i].Account,
        //                        Amount = subPaymentList.SubPayments[i].Amount,
        //                        Description = subPaymentList.SubPayments[i].Description.ReplaceInvalidCharsInDescWithWhiteSpace(),
        //                        Date = Convert.ToDateTime(subPaymentList.SubPayments[i].Date).Date,
        //                        InvoiceUID = invoiceUID,
        //                        SendingState = (int)SubPaySendingState.NotSent,
        //                        Status = (int)SubPayStatus.Inactive,
        //                        TransferType = (byte)transferType
        //                    };

        //                    if (transferType == (int)MultiPaymentTransferType.ToAccount)
        //                        invSubPayment.DepositName = validDepositsNameStrArray.FirstOrDefault(d => d.Key == subPaymentList.SubPayments[i].Account).Value;
        //                    else if (transferType == (int)MultiPaymentTransferType.ToSheba)
        //                    {
        //                        invSubPayment.BankName = shebaNumbers.FirstOrDefault(a => a.First == subPaymentList.SubPayments[i].Account).Second.ToString();
        //                        invSubPayment.PayaStatus = (short?)PayaStatus.Unknown;
        //                    }

        //                    subPayInsertList.Add(invSubPayment);
        //                }

        //                result.IsSuccess = true;
        //                result.ResultData = subPayInsertList;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "Get Invoice SubPayments Function", true);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT;
        //                ex.Data.SafeAdd("base64SubPays", subPayments);
        //                ex.Data.SafeAdd("SubPaymentXml", subPaymentXmlText);
        //                logger.LogError(ex, "GetInvoiceSubPayments Function(DeserializeObject)", true);
        //            }
        //            return result;

        //            #region Previous 
        //            //List<InvoiceSubPayment> subPayInsertList;
        //            //string subPaymentXml = "";
        //            //InvoiceSubPayment invSubPayment;
        //            //ActionResult result = new ActionResult(), checkDepositsResult;
        //            //decimal totalAmount = 0;
        //            //string[] depositNumbers;
        //            //try
        //            //{
        //            //    subPaymentXml = Encoding.UTF8.GetString(Convert.FromBase64String(subPayments));
        //            //    SubPaymentList subPaymentList = Serializer.DeserializeObject<SubPaymentList>(subPaymentXml);
        //            //    subPayInsertList = new List<InvoiceSubPayment>();
        //            //    depositNumbers = new string[subPaymentList.SubPayments.Count];
        //            //    for (int i = 0; i < subPaymentList.SubPayments.Count; i++)
        //            //    {
        //            //        if (Convert.ToDateTime(subPaymentList.SubPayments[i].Date).Date < DateTime.Now.Date)
        //            //            throw new LocalException("SubPayment date is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "Today", DateTime.Now.Date, "SubPaymentDate", subPaymentList.SubPayments[i].Date);
        //            //        totalAmount += subPaymentList.SubPayments[i].Amount;
        //            //        depositNumbers[i] = subPaymentList.SubPayments[i].Account;
        //            //    }
        //            //    if (totalAmount > invoiceAmount)
        //            //        throw new LocalException("SubPayments total amount is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, MessageResult.InternalError, "SubPaymentsTotalAmount", totalAmount, "InvoiceAmount", invoiceAmount);

        //            //    checkDepositsResult = MBService.GetDepositListInfo(depositNumbers);
        //            //    if (!checkDepositsResult.IsSuccess) throw new LocalException("Error in GetDepositListInfo", checkDepositsResult.Message, MessageResult.InternalError);

        //            //    string[] validDepositStrArray = (string[])checkDepositsResult.ResultData;

        //            //    foreach (string acc in depositNumbers)
        //            //    {
        //            //        if (!validDepositStrArray.Contains(acc))
        //            //            throw new LocalException("InvalidDepositNumber", MessageText.INVALID_DEPOSITNUMBER, MessageResult.InternalError,
        //            //                                     "depositNumber", acc);
        //            //    }
        //            //    for (int i = 0; i < subPaymentList.SubPayments.Count; i++)
        //            //    {
        //            //        invSubPayment = new InvoiceSubPayment
        //            //        {
        //            //            SubPayID = subPaymentList.SubPayments[i].SubPayID,
        //            //            Account = subPaymentList.SubPayments[i].Account,
        //            //            Amount = subPaymentList.SubPayments[i].Amount,
        //            //            Description = subPaymentList.SubPayments[i].Description,
        //            //            Date = Convert.ToDateTime(subPaymentList.SubPayments[i].Date).Date,
        //            //            InvoiceUID = invoiceUID,
        //            //            SendingState = (int)SubPaySendingState.NotSent,
        //            //            Status = (int)SubPayStatus.Inactive
        //            //        };

        //            //        subPayInsertList.Add(invSubPayment);
        //            //    }
        //            //    result.IsSuccess = true;
        //            //    result.ResultData = subPayInsertList;
        //            //}
        //            //catch (LocalException ex)
        //            //{
        //            //    result.IsSuccess = false;
        //            //    result.Result = ex.ResultCode;
        //            //    result.Message = ex.ResultMessage;
        //            //     logger.LogWarning(ex, "Get Invoice SubPayments Function", true);
        //            //}
        //            //catch (Exception ex)
        //            //{
        //            //    result.IsSuccess = false;
        //            //    result.Message = MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT;
        //            //    ex.Data.SafeAdd("base64SubPays", subPayments);
        //            //    ex.Data.SafeAdd("SubPaymentXml", subPaymentXml);
        //            //    logger.LogError(ex, "GetInvoiceSubPayments Function(DeserializeObject)", true);
        //            //}
        //            //return result;
        //            #endregion
        //        }

        //        private byte? GetAccountTransferType(string account)
        //        {
        //            if (Fanap.IPG.Common.CommonUtility.CheckAccountNum(account))
        //                return (int)MultiPaymentTransferType.ToAccount;

        //            if (Fanap.IPG.Common.CommonUtility.CheckShebaNum(account))
        //                return (int)MultiPaymentTransferType.ToSheba;

        //            return null;
        //        }

        //        public ActionResult InterGatewayCheckMerchantSignature(int merchantCode, int terminalCode, string data, string sign, ModernTerminal modernTerminal, LogActivityType activityType, long parentLogId = 0)
        //        {
        //            logger.LogInformation(string.Format("Try to CheckMerchantSignature is started for merchantCode: {0},terminalCode: {1},modernTerminal: {2} ", merchantCode, terminalCode, modernTerminal));
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                ClientAuth();
        //                byte[] hashData = Cryptography.ToSHA1Main(data);
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Terminal thisTerm = db.Terminals.SingleOrDefault(term => term.MerchID == merchantCode && term.TermID == terminalCode);
        //                if (thisTerm == null) throw new LocalException("Merchant Or terminal is unrecognized", Messages.MerchantDoseNotExists, MessageResult.Unknown, terminalCode, merchantCode, "MerchantCode", merchantCode, "TerminalCode", terminalCode);
        //                if (thisTerm.Merchant.ContractEndDate < DateTime.Now) throw new LocalException("Merchant ContractEndDate is out of date", Messages.MerchantIsOutOfDate, MessageResult.Unknown, terminalCode, merchantCode, "MerchantCode", merchantCode);
        //                result.IsSuccess = Cryptography.ValidateSignature(thisTerm.PublicKey, thisTerm.Exponent, hashData, sign);

        //                if (!result.IsSuccess)
        //                    throw new LocalException("Merchat is not valid", Messages.MerchantNotValid, MessageResult.Unknown, terminalCode, merchantCode);

        //                logger.LogInformation(string.Format("new valid merchant data is :{0} and sign is : {1}", data, sign));
        //                result.ResultData = thisTerm;

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "CheckMerchantSignature", activityType, true, merchantCode, terminalCode, parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("MerchantCode", merchantCode);
        //                ex.Data.SafeAdd("data", data);
        //                ex.Data.SafeAdd("signature", sign);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "CheckMerchantSignature", true);
        //            }
        //            logger.LogInformation(string.Format("CheckMerchantSignature finished for merchantCode: {0},terminalCode: {1},modernTerminal: {2} is started", merchantCode, terminalCode, modernTerminal));
        //            return result;
        //        }

        //        public ActionResult GatewayCheckMerchantSignature(int merchantCode, int terminalCode, string data, string sign, ModernTerminal modernTerminal, LogActivityType activityType, long parentLogId = 0)
        //        {
        //            ActionResult result = InterGatewayCheckMerchantSignature(merchantCode, terminalCode, data, sign, modernTerminal, activityType, parentLogId);
        //            if (result.IsSuccess)
        //                result.ResultData = ((Terminal)result.ResultData).Merchant.Name;
        //            return result;
        //        }

        //        private ActionResult CheckTerminalRestrictTime(Terminal terminal, long parentLogId = 0, UiLanguages language = UiLanguages.Fa)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                language.Set();
        //                if (terminal.TwoStep && !terminal.EnableTransactionInCutOff)
        //                {
        //                    logger.LogInformation(string.Format("Try to CheckTerminalRestrictTime for TwoStep merchantCode: {0},terminalCode: {1}", terminal.MerchID, terminal.TermID));
        //                    if (!terminal.Timeout.HasValue)
        //                        throw new LocalException("TwoStep terminal doesnt have timeout", Messages.TerminalIncompleteInfo, MessageResult.Unknown, terminal.TermID, terminal.MerchID, "terminal.MerchID", terminal.MerchID, "terminal.TermID", terminal.TermID);
        //                    int restrictMin = terminal.Timeout.Value + Settings.ReverseTimerInterval + 1;

        //                    var now = DateTime.Now;
        //                    var currentDate = now.Date;
        //                    var cutOff = DateTime.Parse(currentDate.Year + "/" + currentDate.Month + "/" + currentDate.Day + " " + Settings.CutOffTime);
        //                    var transDateTime = now;

        //                    var beforeCutoffDuration = cutOff.Subtract(transDateTime).TotalMinutes;
        //                    var afterCutOffDuration = transDateTime.Subtract(cutOff).TotalMinutes;

        //                    logger.LogInformation(string.Format("CheckTerminalRestrictTime variables=> transDateTime:{0},beforeCutoffDuration:{1} ,afterCutOffDuration:{2}", transDateTime, beforeCutoffDuration, afterCutOffDuration));

        //                    if ((beforeCutoffDuration > 0 && beforeCutoffDuration <= restrictMin) || (afterCutOffDuration >= 0 && afterCutOffDuration <= Settings.AfterCutOffRestrictMins))
        //                        throw new LocalException("Now is on restrict time of terminal", Messages.TerminalRestrictTime, MessageResult.Unknown, terminal.TermID, terminal.MerchID, "Now", DateTime.Now, "restrictMin", restrictMin);
        //                }

        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;

        //                logger.LogWarning(ex, "CheckTerminalRestrictTime", LogActivityType.DoPayment, true, terminal.MerchID, terminal.TermID, parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("MerchantCode", terminal.MerchID);
        //                ex.Data.SafeAdd("TerminalCode", terminal.TermID);
        //                ex.Data.SafeAdd("TwoStep", terminal.TwoStep);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "CheckTerminalRestrictTime");
        //            }
        //            return result;
        //        }

        //        public ActionResult UpdateInvoiceSubPays(int merchantCode, int terminalCode, string invoiceUpdateList, string timeStamp, string signature, string clientIP, ModernTerminal terminal, long parentLogId, string jsonData = null)
        //        {
        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            string updateListXml = "";
        //            ActionResult validationListOfTerminalAccounts = new ActionResult();

        //            logger.LogInformation(string.Format("UpdateInvoiceSubPays function for {0} merchantCode with request of {1} clientIP is started", merchantCode, clientIP));
        //            try
        //            {
        //                ClientAuth();
        //                string data = !string.IsNullOrWhiteSpace(jsonData) ? jsonData : string.Format("#{0}#{1}#{2}#{3}#", merchantCode, terminalCode, invoiceUpdateList, timeStamp);
        //                var checkSignResult = InterGatewayCheckMerchantSignature(merchantCode, terminalCode, data, signature, terminal, LogActivityType.UpdateInvoiceSubpayment, parentLogId);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, "data", data, "signature", signature);
        //                logger.LogInformation(string.Format("new valid merchant data for update subPayments is :{0} and sign is : {1}", data, signature));

        //                var thisTerminal = (Terminal)checkSignResult.ResultData;

        //                updateListXml = Encoding.UTF8.GetString(Convert.FromBase64String(invoiceUpdateList));
        //                XmlDocument xmlDoc = new XmlDocument();
        //                xmlDoc.LoadXml(updateListXml);
        //                XmlNode xmlNode = xmlDoc.SelectNodes("invoiceUpdateList")[0].ChildNodes[0];

        //                long invoiceUID = long.Parse(xmlNode.Attributes["invoiceUID"].Value);
        //                Invoice invoice = (from inv in db.Invoices
        //                                   where inv.InvoiceUID == invoiceUID
        //                                   select inv).FirstOrDefault();

        //                if (invoice == null) throw new LocalException("Invoice not found", Messages.InvoiceNotFind, MessageResult.Unknown, terminalCode, merchantCode, "merchantCode", merchantCode);
        //                if (!(bool)invoice.Terminal.AllowedMultiPayment) throw new LocalException("MultiPayment invoice not allowed", Messages.NotAllowedOperation, MessageResult.Unknown, terminalCode, merchantCode, "merchantCode", merchantCode);
        //                List<InvoiceSubPayment> invoiceSubPays = invoice.InvoiceSubPayments.ToList();

        //                for (int i = 0; i < xmlNode.ChildNodes.Count; i++)
        //                {
        //                    SubPayAction action = (SubPayAction)Enum.Parse(typeof(SubPayAction), xmlNode.ChildNodes[i].Attributes["type"].Value);
        //                    int subPayId = Convert.ToInt32(xmlNode.ChildNodes[i].Attributes["subPayID"].Value);
        //                    string account = xmlNode.ChildNodes[i].Attributes["account"].Value;
        //                    string date = xmlNode.ChildNodes[i].Attributes["date"].Value;
        //                    decimal amount = decimal.Parse(xmlNode.ChildNodes[i].Attributes["amount"].Value);

        //                    InvoiceSubPayment thisSubPay = null;

        //                    if (action == SubPayAction.Add)
        //                    {
        //                        if (Convert.ToDateTime(date).Date < DateTime.Now.Date) throw new LocalException("SubPayment date is not valid", Messages.IncorrectSubPaymentListFormat, MessageResult.Unknown, terminalCode, merchantCode, "invoiceUID", invoiceUID, "subPayID", subPayId, "date", date);
        //                        if (invoice.VerificationState != (int)PaymentVerification.Verified && invoice.VerificationState != (int)PaymentVerification.VerifySuspend) throw new LocalException("invoice state is not verified or verifySuspend.", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT);
        //                    }
        //                    else
        //                    {
        //                        thisSubPay = invoiceSubPays.Find(subPay => subPay.SubPayID == subPayId && subPay.Status == (int)SubPayStatus.Active);
        //                        if (thisSubPay == null) throw new LocalException("SubPayment not exist or is not active", Messages.SubPaymentNotExist, MessageResult.Unknown, terminalCode, merchantCode, "invoiceUID", invoiceUID, "subPayID", subPayId);
        //                    }

        //                    MultiPaymentTransferType accType = MultiPaymentTransferType.ToAccount;

        //                    if (action == SubPayAction.Add || action == SubPayAction.Edit)
        //                    {
        //                        if (Fanap.IPG.Common.CommonUtility.CheckAccountNum(account)) accType = MultiPaymentTransferType.ToAccount;
        //                        else if (Fanap.IPG.Common.CommonUtility.CheckShebaNum(account)) accType = MultiPaymentTransferType.ToSheba;
        //                        else throw new LocalException("Account is not valid", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT);

        //                        if (!(Settings.AcceptMultiTransferTypeInMultiPayment && thisTerminal.MultiPaymentTransferType == (int)MultiPaymentTransferType.ToBoth))
        //                        {
        //                            if (thisTerminal.MultiPaymentTransferType != (int)accType)
        //                                throw new LocalException("Terminal TransferType and input TransferType are different.", MessageText.INCORRECT_SUBPAYMENTLIST_FORMAT, "Account", account, "thisterminal.MultiPaymentTransferType", thisTerminal.MultiPaymentTransferType);
        //                        }
        //                        if (!string.IsNullOrEmpty(thisTerminal.ValidAccountList) && !thisTerminal.ValidAccountList.ToSafeString().Split(',').Contains(account))
        //                            throw new LocalException("Invalid Account Number.", MessageText.WRONG_INPUT_ACCOUNT_IN_SUBPAYMENT, "merchId", thisTerminal.MerchID, "termId", thisTerminal.TermID, "subpayAccount", account);
        //                    }

        //                    switch (action)
        //                    {
        //                        case SubPayAction.Add:
        //                            InvoiceSubPayment subPayment = new InvoiceSubPayment
        //                            {
        //                                InvoiceUID = invoiceUID,
        //                                SubPayID = subPayId,
        //                                Amount = amount,
        //                                Date = Convert.ToDateTime(date),
        //                                Account = account,
        //                                SendingState = (int)SubPaySendingState.NotSent,
        //                                Status = (int)SubPayStatus.Active,
        //                                TransferType = (byte)accType
        //                            };

        //                            if (subPayment.TransferType == (int)MultiPaymentTransferType.ToSheba)
        //                            {
        //                                subPayment.PayaStatus = (short)PayaStatus.Unknown;

        //                                var checkShebaResult = MBService.GetShebaInfo(account);
        //                                if (!checkShebaResult.IsSuccess) throw new LocalException("Error in GetShebaInfo", checkShebaResult.Message, MessageResult.InternalError, "ShebaNumber", account);
        //                                subPayment.BankName = checkShebaResult.ResultData.ToString();
        //                            }

        //                            invoiceSubPays.Add(subPayment);
        //                            db.InvoiceSubPayments.InsertOnSubmit(subPayment);
        //                            break;

        //                        case SubPayAction.Delete:
        //                            invoiceSubPays.Remove(thisSubPay);
        //                            db.InvoiceSubPayments.DeleteOnSubmit(thisSubPay);
        //                            break;

        //                        case SubPayAction.Edit:
        //                            thisSubPay.Amount = amount;
        //                            thisSubPay.Date = Convert.ToDateTime(date);
        //                            thisSubPay.Account = account;
        //                            thisSubPay.TransferType = (byte)accType;
        //                            break;
        //                    }
        //                }
        //                decimal totalAmount = 0;
        //                foreach (InvoiceSubPayment subPay in invoiceSubPays)
        //                    totalAmount += subPay.Amount;

        //                if (totalAmount > invoice.Amount) throw new LocalException("Invalid subPayment totalAmount", Messages.InvalidInvoiceAmount, MessageResult.Unknown, terminalCode, merchantCode, "invoiceAmount", invoice.Amount, "totalAmount", totalAmount);

        //                MerchantAction mAction = db.MerchantActions.FirstOrDefault(inv => inv.InvoiceUID == invoice.InvoiceUID && inv.Action == (int)MerchantAct.UpdateInvoice);
        //                if (mAction != null)
        //                {
        //                    mAction.TimeStamp = timeStamp;
        //                    mAction.Signature = signature;
        //                }
        //                else
        //                {
        //                    mAction = new MerchantAction
        //                    {
        //                        InvoiceUID = (long)invoice.InvoiceUID,
        //                        Action = (int)MerchantAct.UpdateInvoice,
        //                        TimeStamp = timeStamp,
        //                        Signature = signature,
        //                        Data = invoiceUpdateList
        //                    };
        //                    db.MerchantActions.InsertOnSubmit(mAction);
        //                }
        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "UpdateInvoiceSubPays", LogActivityType.UpdateInvoiceSubpayment, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("updateListXml", updateListXml);
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("terminalCode", terminalCode);
        //                logger.LogError(ex, "UpdateInvoiceSubPays", true, LogActivityType.UpdateInvoiceSubpayment, parentLogId);
        //            }
        //            logger.LogInformation(string.Format("UpdateInvoiceSubPays function for {0} merchantCode is finished", merchantCode));
        //            return result;
        //        }
        //        //**** ------  Reverses Methods ------ ****//

        //        public ActionResult ReversePayment(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string signature, string clientIP, ModernTerminal terminal, long parentLogId, string jsonData)
        //        {
        //            logger.LogInformation(string.Format("ReversePayment Function is started for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3}, with request of clientIP: {4}, action: {5}, ModernTerminal: {6}", merchantCode, terminalCode, invoiceNumber, invoiceDate, clientIP, action, terminal));
        //            ActionResult result = new ActionResult();
        //            RefundMessage refundMessage = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //            try
        //            {
        //                ClientAuth();
        //                if (action != "1004") throw new LocalException("Incorrect action : " + action, MessageText.ACTION_NOT_RECOGNIZE, "terminalCode", terminalCode, "merchantCode", merchantCode); //s get from enum

        //                string data;
        //                if (string.IsNullOrWhiteSpace(jsonData))
        //                {
        //                    data = "#" + merchantCode + "#" + terminalCode + "#" + invoiceNumber + "#" + invoiceDate + "#" + amount + "#";
        //                    if (redirectAddress != "")
        //                        data += redirectAddress + "#";
        //                    data += action + "#" + timeStamp + "#";
        //                }
        //                else data = jsonData;

        //                var checkSignResult = Utility.CheckChannelSignature(data, merchantCode, terminalCode, signature, terminal, null, LogActivityType.DoRefund, parentLogId);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, "data", data, "signature", signature);

        //                Invoice invoice = (from inv in db.Invoices
        //                                   where inv.MerchID == merchantCode && inv.TermID == terminalCode &&
        //                                   inv.InvoiceNumber == invoiceNumber && inv.InvoiceDate == invoiceDate
        //                                   select inv).FirstOrDefault();

        //                if (invoice == null) throw new LocalException("Invoice not found", Messages.InvoiceNotFind, MessageResult.Unknown, terminalCode, merchantCode, "merchantCode", merchantCode, "invoiceNumber", invoiceNumber, "invoiceDate", invoiceDate);


        //                //if ((bool)invoice.Terminal.TwoStep && invoice.VerificationState == (int)PaymentVerification.Verified)
        //                //    throw new LocalException("Refund does not allowed for verified transaction ", MessageText.REFUND_NOT_ALLOWED, "invoiceUID", invoice.InvoiceUID);

        //                result = ReversePaymentAction((long)invoice.InvoiceUID, clientIP, terminal);

        //                MerchantAction mAction = db.MerchantActions.Where(inv => inv.InvoiceUID == invoice.InvoiceUID && inv.Action == (int)MerchantAct.DoRefund).FirstOrDefault();
        //                if (mAction != null)
        //                {
        //                    mAction.TimeStamp = timeStamp;
        //                    mAction.Signature = signature;
        //                    mAction.Data = (redirectAddress != "") ? ("redirectAddress=" + redirectAddress) : "";
        //                }
        //                else
        //                {
        //                    mAction = new MerchantAction
        //                    {
        //                        InvoiceUID = invoice.InvoiceUID,
        //                        Action = (int)MerchantAct.DoRefund,
        //                        TimeStamp = timeStamp,
        //                        Signature = signature,
        //                        Data = (redirectAddress != "") ? ("redirectAddress=" + redirectAddress) : ""
        //                    };
        //                    db.MerchantActions.InsertOnSubmit(mAction);
        //                }
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ReversePayment", LogActivityType.DoRefund, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                logger.LogError(ex, "ReversePayment Function", true, LogActivityType.DoRefund, parentLogId);
        //                if (!result.IsSuccess)
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            logger.LogInformation(string.Format("ReversePayment Function is finished for merchantCode: {0}, terminalCode: {1}, invoiceNumber: {2}, invoiceDate: {3}, with request of clientIP: {4}, action: {5}, ModernTerminal: {6}", merchantCode, terminalCode, invoiceNumber, invoiceDate, clientIP, action, terminal));
        //            return result;
        //        }

        //        //remove this after test
        //        public ActionResult ReversePaymentAction(long invoiceUID, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            bool alreadyReversed = false;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            logger.LogInformation(string.Format("ReversePaymentAction is started for invoiceUID: {0}, clientIP: {1}, ModernTerminal: {2}", invoiceUID, clientIP, mTerminal));
        //            try
        //            {
        //                ClientAuth();
        //                var transactions = (from tran in db.Transactions
        //                                    where (tran.InvoiceUID == invoiceUID) && (tran.IsSuccess == true)
        //                                    orderby tran.TransactionDate descending
        //                                    select tran).ToList();

        //                if (!transactions.Any()) throw new LocalException("No transaction to refuand for this invoice or is in arcTransaction", MessageText.PAYMENT_NOT_EXISTS, "invoiceUID", invoiceUID);

        //                Invoice thisInvoice = transactions[0].Invoice;

        //                if (thisInvoice.VerificationState == (int)PaymentVerification.Reversed)
        //                {
        //                    alreadyReversed = true;
        //                    throw new LocalException("The transaction has been already refunded", MessageText.PAYMENT_ALREADY_REFUNDED, "invoiceUID", invoiceUID);
        //                }

        //                if (thisInvoice.IsConfirmed == true)
        //                    throw new LocalException("Confirmed invoice cannot be reversed.", MessageText.CONFIRMED_INVOICE_IS_NOT_ALLOWED, "invoiceUID", invoiceUID);

        //                //if ((bool)thisInvoice.Terminal.TwoStep && thisInvoice.VerificationState == (int)PaymentVerification.Verified)
        //                //    throw new LocalException("Refund does not allowed for verified transaction ", MessageText.REFUND_NOT_ALLOWED, "invoiceUID", invoiceUID);


        //                if (thisInvoice.isMultiPayment.HasValue && (bool)thisInvoice.isMultiPayment)
        //                {
        //                    var subPay = thisInvoice.InvoiceSubPayments.FirstOrDefault(inv => inv.Status == (int)SubPayStatus.Done);
        //                    if (subPay != null) throw new LocalException("could not refund invoice,some subPays are done", MessageText.REFUND_NOT_ALLOWED, "invoiceUID", invoiceUID, "subPayID", subPay.SubPayID);
        //                }

        //                var failedReverseds = new List<String>();

        //                bool reverseIsSuccess = false;

        //                var threadName = Debuging.JobReqId;
        //                int counter = 0;
        //                foreach (Transaction tr in transactions)
        //                {
        //                    if (!string.IsNullOrEmpty(threadName))
        //                        Debuging.JobReqId = $@"{threadName}_{counter++}";

        //                    logger.LogInformation(string.Format("ReversePaymentAction -> Try to SendReverse for RN:{0} , TranDate:{1}", tr.ReferenceNumber, tr.TransactionDate));
        //                    if (tr.TransKind != (int)MessageCode.EPayment && tr.TransKind != (int)MessageCode.BillPayment && tr.TransKind != (int)MessageCode.ChargeCard)
        //                    {
        //                        logger.LogWarning(string.Format("The transaction has already been refunded or TransKind is not Epayment,ChargeCard or BillPayment. invoiceUID:{0} , ReferenceNumber:{1},  TransactionDate:{2}", invoiceUID, tr.ReferenceNumber, tr.TransactionDate));
        //                        continue;
        //                    }

        //                    ModernTerminal termType;
        //                    if (tr.MTerminalTyp == null)
        //                    {
        //                        logger.LogError(string.Format("ReversePaymentAction -> transaction.MTerminalTyp is null. invoiceUID:{0}, tr.ReferenceNumber:{1},tr.TransactionDate:{2}", invoiceUID, tr.ReferenceNumber, tr.TransactionDate));
        //                        termType = mTerminal;
        //                    }
        //                    else
        //                        termType = (ModernTerminal)tr.MTerminalTyp;

        //                    result = SendReverse(tr.ReferenceNumber, tr.SeqCounter, tr.TransactionDate, tr.CardNumber, termType, (int)tr.TransKind, tr.Invoice.MerchID, tr.Invoice.TermID, clientIP, tr.Amount, invoiceUID, string.Empty, 0);

        //                    if (result.IsSuccess)
        //                        reverseIsSuccess = true;
        //                    else
        //                        failedReverseds.Add(string.Format("RN:{0} , TranDate:{1}", tr.ReferenceNumber, tr.TransactionDate));
        //                }

        //                if (transactions.Count == failedReverseds.Count) throw new LocalException("none of the SendReverse(s) was successful.", MessageText.UNKNOWN_ERROR, "invoiceUID", invoiceUID, "transactions.Count", transactions.Count, "failedReverseds.Count", failedReverseds.Count);

        //                if (transactions.Count > 1 && failedReverseds.Any() && transactions.Count != failedReverseds.Count)
        //                {
        //                    logger.LogError(string.Format("In batch bill payment at least one of the SendReverse's results was unsuccessful. list of failedReverseds:{0}", failedReverseds.ToArray().ToSeparatedStr()));
        //                }

        //                if (reverseIsSuccess)
        //                {
        //                    thisInvoice.VerificationState = (int)PaymentVerification.Reversed;
        //                    logger.LogInformation(string.Format("VerificationState changed to PaymentVerification.Reversed. invoiceUID:{0}", thisInvoice.InvoiceUID));

        //                    if (thisInvoice.isMultiPayment.HasValue && (bool)thisInvoice.isMultiPayment)
        //                    {
        //                        logger.LogInformation("Trying to cancel invoice subpayments.");
        //                        var subPayments = thisInvoice.InvoiceSubPayments;
        //                        foreach (InvoiceSubPayment subPayment in subPayments)
        //                            subPayment.Status = (int)SubPayStatus.Canceled;
        //                    }
        //                }

        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                if (alreadyReversed)
        //                    result.IsSuccess = true;
        //                else
        //                    result.IsSuccess = false;

        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ReversePaymentAction");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("mTerminal", mTerminal);
        //                logger.LogError(ex, "ReversePaymentAction");
        //                SqlException sqlException = ex as SqlException;
        //                if ((sqlException != null && (sqlException.Number == 1205 || sqlException.Number == 2627)) || ex is ChangeConflictException)
        //                {
        //                    if (result.IsSuccess)
        //                    {
        //                        if (ex is ChangeConflictException)
        //                            LogChangeConflictExceptions(db.ChangeConflicts, ex);

        //                        logger.LogInformation("retry to update verificationState.Reversed");
        //                        GatewayDBDataContext dataContext = ConnectionFactory.GetDBCon();
        //                        Invoice invoice = dataContext.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                        invoice.VerificationState = (int)PaymentVerification.Reversed;
        //                        if (invoice.isMultiPayment.HasValue && (bool)invoice.isMultiPayment)
        //                        {
        //                            var subPayments = invoice.InvoiceSubPayments;
        //                            foreach (InvoiceSubPayment inv in subPayments)
        //                                inv.Status = (int)SubPayStatus.Canceled;

        //                        }
        //                        dataContext.SubmitChanges();
        //                    }
        //                }
        //            }
        //            logger.LogInformation(string.Format("ReversePaymentAction finished for invoiceUID: {0}, clientIP: {1}, ModernTerminal: {2}", invoiceUID, clientIP, mTerminal));
        //            return result;
        //        }

        //        public ActionResult ReverseTransaction(long omReferenceNumber, DateTime omTransactionDate, int merchantId, int terminalId, string track2, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            logger.LogInformation(string.Format("ReverseTransaction is started for orgRefrenceNumber: {0},orgTransactionDate:{1}, clientIP: {2}, ModernTerminal: {3}", omReferenceNumber, omTransactionDate, clientIP, mTerminal));
        //            try
        //            {
        //                ClientAuth();
        //                Transaction transaction = (from tran in db.Transactions
        //                                           where (tran.ReferenceNumber == omReferenceNumber &&
        //                                           tran.TransactionDate == Convert.ToDateTime(omTransactionDate) &&
        //                                           tran.IsSuccess == true)
        //                                           select tran).FirstOrDefault();

        //                if (transaction == null)
        //                {
        //                    transaction = (from tran in db.Transactions
        //                                   where tran.UnqReferenceNumber == omReferenceNumber.ToSafeString()
        //                                   select tran).FirstOrDefault();

        //                    if (transaction != null && transaction.TransactionDate != omTransactionDate)
        //                        throw new LocalException("transaction by unqRN was found but tran date is not equal", MessageText.PAYMENT_NOT_EXISTS, "refrenceNum", omReferenceNumber);
        //                }

        //                if (transaction == null) throw new LocalException("No success transaction to refuand", MessageText.PAYMENT_NOT_EXISTS, "refrenceNum", omReferenceNumber);
        //                if (!transaction.TermID.HasValue || transaction.TermID != terminalId) throw new LocalException("Invalid terminal to reverse transaction", MessageText.BAD_ARGUMENT_SENDED, "transaction terminalID", transaction.TermID, "clientTermID", terminalId);
        //                if (transaction.TransKind != (int)MessageCode.EPayment && transaction.TransKind != (int)MessageCode.BillPayment && transaction.TransKind != (int)MessageCode.ThirdPartyPayment) throw new LocalException("the transaction is alredy refunded", MessageText.PAYMENT_ALREADY_REFUNDED, "refrenceNum", omReferenceNumber);

        //                ModernTerminal termType;
        //                if (transaction.MTerminalTyp == null)
        //                {
        //                    logger.LogError(string.Format("ReverseTransaction -> transaction.MTerminalTyp is null. ReferenceNumber:{0},TransactionDate:{1}", transaction.ReferenceNumber, transaction.TransactionDate));
        //                    termType = mTerminal;
        //                }
        //                else
        //                    termType = (ModernTerminal)transaction.MTerminalTyp;

        //                result = SendReverse(transaction.ReferenceNumber, transaction.SeqCounter, transaction.TransactionDate, transaction.CardNumber, termType, (int)transaction.TransKind, merchantId, terminalId, clientIP, transaction.Amount, 0, track2, 0);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ReverseTransaction");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("refrenceNumber", omReferenceNumber);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("mTerminal", mTerminal);
        //                logger.LogError(ex, "ReverseTransaction");
        //            }
        //            logger.LogInformation(string.Format("ReverseTransaction is finished for refrenceNumber: {0}, transactionDate: {1}, ModernTerminal: {2}", omReferenceNumber, omTransactionDate, mTerminal));
        //            return result;
        //        }

        //        public ActionResult SendReverse(long omReferenceNumber, int omSeqNumber, DateTime omTransactionDate, string cardNumber, ModernTerminal terminal, int transKind, int merchantCode, int terminalCode, string clientIP, decimal amount, long invoiceUID, string track2, long parentLogId)
        //        {
        //            logger.LogInformation(string.Format("SendReverse is started, refrencenumber:{0} , merchantID :{1} , terminalID:{2}", omReferenceNumber, merchantCode, terminalCode));
        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            string transactionDate = "";
        //            int seqCounter = 0;
        //            string reverseMessage = null;
        //            long? invUID = invoiceUID == 0 ? (long?)null : invoiceUID;

        //            Transaction trans;
        //            try
        //            {
        //                cardNumber = cardNumber.ToClearCardNumber();
        //                Thread.Sleep(1000);
        //                ReturnMessage responseMessage;
        //                switch (transKind)
        //                {
        //                    case (int)MessageCode.EPayment:
        //                        {
        //                            EPaymentReverse epayRevMessage = new EPaymentReverse()
        //                            {
        //                                ReferenceNumber = omReferenceNumber,
        //                                OMTransactionDate = Utility.ToFormatedString(omTransactionDate),
        //                                OMReferenceNumber = omReferenceNumber,
        //                                OMSeqCounter = omSeqNumber,
        //                                CardNumber = cardNumber,
        //                                TerminalCode = terminalCode,
        //                                MerchantCode = merchantCode,
        //                                ModernTerminalType = terminal
        //                            };
        //                            responseMessage = MessageManager.SendReverseMSGByRepeat(epayRevMessage);
        //                            transactionDate = epayRevMessage.TransactionDate;
        //                            seqCounter = epayRevMessage.SeqCounter;
        //                            reverseMessage = epayRevMessage.ToString();
        //                        }
        //                        break;
        //                    case (int)MessageCode.BillPayment:
        //                        {
        //                            BillPaymentReverse billPayRevMessage = new BillPaymentReverse()
        //                            {
        //                                ReferenceNumber = omReferenceNumber,
        //                                OMTransactionDate = Utility.ToFormatedString(omTransactionDate),
        //                                OMReferenceNumber = omReferenceNumber,
        //                                OMSeqCounter = omSeqNumber,
        //                                CardNumber = cardNumber,
        //                                //Track2 = track2,
        //                                TerminalCode = terminalCode,
        //                                MerchantCode = merchantCode,
        //                                ModernTerminalType = terminal,
        //                            };
        //                            responseMessage = MessageManager.SendReverseMSGByRepeat(billPayRevMessage);
        //                            transactionDate = billPayRevMessage.TransactionDate;
        //                            seqCounter = billPayRevMessage.SeqCounter;
        //                            reverseMessage = billPayRevMessage.ToString();
        //                        }
        //                        break;
        //                    case (int)MessageCode.ChargeCard:
        //                        {
        //                            ChargeCardReverse chargeCardRevMessage = new ChargeCardReverse()
        //                            {
        //                                ReferenceNumber = omReferenceNumber,
        //                                OMTransactionDate = Utility.ToFormatedString(omTransactionDate),
        //                                OMReferenceNumber = omReferenceNumber,
        //                                OMSeqCounter = omSeqNumber,
        //                                CardNumber = cardNumber,
        //                                //Track2 = track2,
        //                                TerminalCode = terminalCode,
        //                                MerchantCode = merchantCode,
        //                                ModernTerminalType = terminal,
        //                            };
        //                            responseMessage = MessageManager.SendReverseMSGByRepeat(chargeCardRevMessage);
        //                            transactionDate = chargeCardRevMessage.TransactionDate;
        //                            seqCounter = chargeCardRevMessage.SeqCounter;
        //                            reverseMessage = chargeCardRevMessage.ToString();
        //                        }
        //                        break;
        //                    case (int)MessageCode.ThirdPartyPayment:
        //                        {
        //                            ThirdPartyPaymentReverse thirdPartyPaymentReverse = new ThirdPartyPaymentReverse()
        //                            {
        //                                ReferenceNumber = omReferenceNumber,
        //                                OMTransactionDate = Utility.ToFormatedString(omTransactionDate),
        //                                OMReferenceNumber = omReferenceNumber,
        //                                OMSeqCounter = omSeqNumber,
        //                                CardNumber = cardNumber,
        //                                TerminalCode = terminalCode,
        //                                MerchantCode = merchantCode,
        //                                ModernTerminalType = terminal,
        //                            };
        //                            responseMessage = MessageManager.SendReverseMSGByRepeat(thirdPartyPaymentReverse);
        //                            transactionDate = thirdPartyPaymentReverse.TransactionDate;
        //                            seqCounter = thirdPartyPaymentReverse.SeqCounter;
        //                            reverseMessage = thirdPartyPaymentReverse.ToString();
        //                        }
        //                        break;
        //                    default:
        //                        {
        //                            logger.LogError("sendReverse=> Message code Not Define!!!!!!!");
        //                            throw new LocalException("!!!!!!!!!! Message code Not Define !!!!!!!!!!!!!", MessageText.ACTION_NOT_RECOGNIZE, "MessageCode", transKind);
        //                        }
        //                }

        //                if (!string.IsNullOrEmpty(track2)) cardNumber = track2.ToSafeString().Split('=')[0].ToClearCardNumber();
        //                result.SeqNumber = seqCounter;
        //                result.TransDate = transactionDate;
        //                result.RefrenceNumber = omReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                    ? responseMessage.MainResult
        //                    : string.IsNullOrEmpty(transactionDate)
        //                          ? MessageResult.NotSend
        //                          : MessageResult.Null;
        //                if (responseMessage != null)
        //                    result.ResultData = responseMessage.UnqReferenceNumber;

        //                if (responseMessage == null) throw new LocalException("no response from switch", MessageText.SWITCH_DOSE_NOT_ANSWER);
        //                if (responseMessage.MainResult == MessageResult.Success || responseMessage.MainResult == MessageResult.AlreadyReversed)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //                trans = new Transaction(cardNumber)
        //                {
        //                    ReferenceNumber = (int)omReferenceNumber,
        //                    TransactionDate = (string.IsNullOrEmpty(transactionDate)) ? DateTime.Now : Convert.ToDateTime(transactionDate),
        //                    SeqCounter = seqCounter,
        //                    InvoiceUID = invUID,
        //                    CardNumber = CCrypto.EncryptTDES(cardNumber),
        //                    IsSuccess = result.IsSuccess,
        //                    TransKind = (transKind + 1000),
        //                    Amount = amount,
        //                    ClientIP = clientIP,
        //                    Result = (short?)responseMessage.Result,
        //                    MTerminalTyp = (byte?)terminal,
        //                    TermID = terminalCode,
        //                    UnqReferenceNumber = responseMessage.UnqReferenceNumber,
        //                };
        //                db.Transactions.InsertOnSubmit(trans);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "SendReverse", LogActivityType.DoPayment, true, merchantCode.ToSafeInt(), terminalCode.ToSafeInt(), parentLogId);
        //                if (ex.ResultMessage == MessageText.SWITCH_DOSE_NOT_ANSWER && !string.IsNullOrEmpty(reverseMessage))
        //                {
        //                    trans = new Transaction(cardNumber)
        //                    {
        //                        ReferenceNumber = (int)omReferenceNumber,
        //                        TransactionDate = (string.IsNullOrEmpty(transactionDate))
        //                                ? DateTime.Now
        //                                : Convert.ToDateTime(transactionDate),
        //                        SeqCounter = seqCounter,
        //                        InvoiceUID = invUID,
        //                        CardNumber = CCrypto.EncryptTDES(cardNumber),
        //                        IsSuccess = false,
        //                        TransKind = (transKind + 1000),
        //                        Amount = amount,
        //                        ClientIP = clientIP,
        //                        Result = (short?)((string.IsNullOrEmpty(transactionDate)) ? -2 : -1), //s get from enum 
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = terminalCode,
        //                    };
        //                    db.Transactions.InsertOnSubmit(trans);
        //                    db.SubmitChanges();
        //                }
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("refrenceNumber", omReferenceNumber);
        //                ex.Data.SafeAdd("cardnumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("merchantID", merchantCode);
        //                ex.Data.SafeAdd("terminalID", terminalCode);
        //                logger.LogError(ex, "SendReverse", true, LogActivityType.DoPayment, parentLogId);

        //                if (!result.IsSuccess)
        //                    result.Message = MessageText.UNKNOWN_ERROR;

        //                //ex.Data.SafeAdd("SendReverseInsertCommand", GetSendReverseInsertCommand(???));

        //            }
        //            logger.LogInformation(string.Format("SendReverse is finished, refrencenumber:{0} , merchantID :{1} , terminalID:{2}", omReferenceNumber, merchantCode, terminalCode));
        //            return result;
        //        }
        //        //**** ------  Refunds Methods ------ ****//

        //        public ActionResult DoRefund(string cardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string signature, string clientIP, ModernTerminal terminal, long parentLogId)
        //        {
        //            logger.LogInformation(string.Format("Do Refund Function for {0} merchantCode with request of {1} clientIP is started", merchantCode, clientIP));

        //            ActionResult result = new ActionResult();
        //            RefundMessage refundMessage = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //            try
        //            {
        //                ClientAuth();
        //                if (action != "1004") throw new LocalException("Incorrect action : " + action, Messages.ActionNotRecognize, MessageResult.Unknown, terminalCode, merchantCode);

        //                string data = "#" + merchantCode + "#" + terminalCode + "#" + invoiceNumber + "#" + invoiceDate + "#" + amount + "#";
        //                if (redirectAddress != "")
        //                    data += redirectAddress + "#";
        //                data += action + "#" + timeStamp + "#";

        //                var checkSignResult = InterGatewayCheckMerchantSignature(merchantCode, terminalCode, data, signature, terminal, LogActivityType.DoRefund, parentLogId);
        //                if (!checkSignResult.IsSuccess) throw new LocalException("Invalid Signature", checkSignResult.Message, "data", data, "signature", signature);

        //                Invoice invoice = (from inv in db.Invoices
        //                                   where inv.MerchID == merchantCode && inv.TermID == terminalCode &&
        //                                   inv.InvoiceNumber == invoiceNumber && inv.InvoiceDate == invoiceDate
        //                                   select inv).FirstOrDefault();

        //                if (invoice == null) throw new LocalException("Invoice not found", Messages.InvoiceNotFind, "merchantCode", merchantCode.ToSafeString(), "invoiceNumber", invoiceNumber, "invoiceDate", invoiceDate);

        //                result = DoRefundAction((long)invoice.InvoiceUID, cardNumber, pin2, cvv2, expYear, expMonth, loadCard, string.Empty, clientIP, terminal);

        //                MerchantAction mAction = db.MerchantActions.Where(inv => inv.InvoiceUID == invoice.InvoiceUID && inv.Action == (int)MerchantAct.DoRefund).FirstOrDefault();
        //                if (mAction != null)
        //                {
        //                    mAction.TimeStamp = timeStamp;
        //                    mAction.Signature = signature;
        //                    mAction.Data = (redirectAddress != "") ? ("redirectAddress=" + redirectAddress) : "";
        //                }
        //                else
        //                {
        //                    mAction = new MerchantAction
        //                    {
        //                        InvoiceUID = invoice.InvoiceUID,
        //                        Action = (int)MerchantAct.DoRefund,
        //                        TimeStamp = timeStamp,
        //                        Signature = signature,
        //                        Data = (redirectAddress != "") ? ("redirectAddress=" + redirectAddress) : ""
        //                    };
        //                    db.MerchantActions.InsertOnSubmit(mAction);
        //                }
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "DoRefund", LogActivityType.DoRefund, true, parentLogId);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("merchantCode", merchantCode);
        //                ex.Data.SafeAdd("invoiceNumber", invoiceNumber);
        //                ex.Data.SafeAdd("invoiceDate", invoiceDate);
        //                logger.LogError(ex, "DoRefuand Function", true, parentLogId);
        //                if (!result.IsSuccess)
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            logger.LogInformation(string.Format("Do Refund Function for {0} merchantCode with request of {1} clientIP is finished", merchantCode, clientIP));
        //            return result;
        //        }

        //        public ActionResult DoRefundAction(long invoiceUID, string cardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, string irPrRecordRefund, string clientIP, ModernTerminal terminal)
        //        {
        //            logger.LogInformation($"DoRefundAction for { invoiceUID } invoiceUID is started");
        //            ActionResult result = new ActionResult();
        //            RefundMessage refundMessage = null;
        //            Transaction transaction = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            decimal finalAmount = 0;

        //            try
        //            {
        //                ClientAuth();
        //                transaction = (from tran in db.Transactions
        //                               where (tran.InvoiceUID == invoiceUID) && (tran.IsSuccess == true)
        //                               orderby tran.TransactionDate descending
        //                               select tran).FirstOrDefault();

        //                if (transaction == null) throw new LocalException("No transaction to refuand for this invoice", MessageText.PAYMENT_NOT_EXISTS, "invoiceUID", invoiceUID);
        //                if (transaction.TransKind != (int)MessageCode.EPayment) throw new LocalException("the transaction is alredy refunded", MessageText.PAYMENT_ALREADY_REFUNDED, "invoiceUID", invoiceUID);

        //                IrPrRecord irPr = db.IrPrRecords.FirstOrDefault(i => i.InvoiceUID == invoiceUID);
        //                if (irPr == null) throw new LocalException("IRPrRecord does not exist", MessageText.INVOICE_NOT_FIND, "invoiceUID", invoiceUID, "IRPRRecord", irPrRecordRefund);

        //                if (string.IsNullOrEmpty(irPrRecordRefund))
        //                    irPr.IrPrRefund = irPr.IrPr;
        //                else
        //                {
        //                    irPr.IrPrRefund = irPrRecordRefund;

        //                    var goodsData = irPrRecordRefund.Substring(4);
        //                    //var totalGoodsCount = irPrRecordRefund.Substring(0, 4).ToSafeInt();

        //                    var goodsList = Enumerable.Range(0, goodsData.Length / 25).Select(i => goodsData.Substring(i * 25, 25));


        //                    foreach (string goodsDetail in goodsList)
        //                        finalAmount += goodsDetail.Substring(15).ToSafeDecimal();

        //                }

        //                Invoice thisInvoice = transaction.Invoice;
        //                //if (thisInvoice.Terminal.TwoStep && thisInvoice.VerificationState == (int)PaymentVerification.Verified) throw new LocalException("The invoice is verified and could not be refund", MessageText.PAYMENT_ALREADY_VERIFIED, "invoiceUID", invoiceUID);
        //                if (string.IsNullOrEmpty(irPrRecordRefund))
        //                    finalAmount = (long)thisInvoice.Amount;

        //                if ((bool)thisInvoice.isMultiPayment)
        //                {
        //                    var subPay = thisInvoice.InvoiceSubPayments.FirstOrDefault(inv => inv.Status == (int)SubPayStatus.Done);
        //                    if (subPay != null) throw new LocalException("could not refund invoice,some subPays are done", MessageText.REFUND_NOT_ALLOWED, "invoiceUID", invoiceUID, "subPayID", subPay.SubPayID);
        //                }

        //                refundMessage = new RefundMessage(transaction.ReferenceNumber)
        //                {
        //                    MerchantCode = thisInvoice.MerchID,
        //                    TerminalCode = thisInvoice.TermID,
        //                    InvoiceNumber = thisInvoice.InvoiceNumber.ToString(),
        //                    InvoiceDate = thisInvoice.InvoiceDate,
        //                    Amount = (long)finalAmount,
        //                    OMTransactionDate = Utility.ToFormatedString(transaction.TransactionDate),
        //                    OMReferenceNumber = transaction.ReferenceNumber,
        //                    OMSeqCounter = transaction.SeqCounter,
        //                    CardNumber = transaction.CardNumber.ToClearCardNumber(),
        //                    Pin2 = pin2,
        //                    Cvv2 = cvv2,
        //                    ExpireMonth = expMonth.ToString(),
        //                    ExpireYear = expYear.ToString(),
        //                    IrPrRecord = irPrRecordRefund,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    UnqReferenceNumber = transaction.UnqReferenceNumber
        //                };
        //                RefundRM responseMessage = (RefundRM)MessageManager.Send(refundMessage);
        //                result.SeqNumber = refundMessage.SeqCounter;
        //                result.TransDate = refundMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(refundMessage.ReferenceNumber)) : refundMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                    ? responseMessage.MainResult
        //                    : string.IsNullOrEmpty(refundMessage.TransactionDate)
        //                          ? MessageResult.NotSend
        //                          : MessageResult.Null;

        //                if (responseMessage == null) throw new LocalException("no response from switch", MessageText.SWITCH_DOSE_NOT_ANSWER);
        //                result.ResultData = responseMessage.UnqReferenceNumber;

        //                if (!string.IsNullOrEmpty(responseMessage.IrPrRecordRS))
        //                {
        //                    irPr.IrPrRefundResponse = responseMessage.IrPrRecordRS;
        //                    result.ObjArray = new object[1];
        //                    result.ObjArray[0] = responseMessage.IrPrRecordRS;
        //                }


        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = refundMessage.SeqCounter;
        //                    result.TransDate = refundMessage.TransactionDate;
        //                    //result.RefrenceNumber = refundMessage.ReferenceNumber;
        //                    //if (thisInvoice.Terminal.TwoStep)
        //                    //{
        //                    transaction.Invoice.VerificationState = (int)PaymentVerification.Reversed;
        //                    db.SubmitChanges();
        //                    //}
        //                    if ((bool)thisInvoice.isMultiPayment)
        //                    {
        //                        var subPayments = thisInvoice.InvoiceSubPayments;
        //                        foreach (InvoiceSubPayment inv in subPayments)
        //                            inv.Status = (int)SubPayStatus.Canceled;
        //                        db.SubmitChanges();
        //                    }
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;

        //                Transaction trans = new Transaction(transaction.CardNumber.ToClearCardNumber())
        //                {
        //                    ReferenceNumber = (int)refundMessage.ReferenceNumber,
        //                    TransactionDate = string.IsNullOrEmpty(refundMessage.TransactionDate) ? DateTime.Now : Convert.ToDateTime(refundMessage.TransactionDate),
        //                    SeqCounter = refundMessage.SeqCounter,
        //                    Invoice = transaction.Invoice,
        //                    CardNumber = CCrypto.EncryptTDES(transaction.CardNumber.ToClearCardNumber()),
        //                    IsSuccess = result.IsSuccess,
        //                    TransKind = (int)refundMessage.Code,
        //                    Amount = finalAmount,
        //                    ClientIP = clientIP,
        //                    Result = (short?)responseMessage.Result,
        //                    MTerminalTyp = (byte?)terminal,
        //                    UnqReferenceNumber = responseMessage.UnqReferenceNumber,
        //                };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    MerchantCode = refundMessage.MerchantCode,
        //                    TerminalCode = refundMessage.TerminalCode
        //                };

        //                db.Transactions.InsertOnSubmit(trans);
        //                db.TransactionDetails.InsertOnSubmit(transDetail);
        //                db.SubmitChanges();
        //                //TODO TransactionRedis
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "Do Refound Action");
        //                if (ex.ResultMessage == MessageText.SWITCH_DOSE_NOT_ANSWER && refundMessage != null && transaction != null)
        //                {
        //                    Transaction trans = new Transaction(transaction.CardNumber.ToClearCardNumber())
        //                    {
        //                        ReferenceNumber = (int)refundMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            (string.IsNullOrEmpty(refundMessage.TransactionDate))
        //                                ? DateTime.Now
        //                                : Convert.ToDateTime(refundMessage.TransactionDate),
        //                        SeqCounter = refundMessage.SeqCounter,
        //                        Invoice = transaction.Invoice,
        //                        CardNumber = CCrypto.EncryptTDES(transaction.CardNumber.ToClearCardNumber()),
        //                        IsSuccess = false,
        //                        TransKind = (int)refundMessage.Code,
        //                        Amount = finalAmount,
        //                        ClientIP = clientIP,
        //                        Result = (short?)((string.IsNullOrEmpty(refundMessage.TransactionDate)) ? -2 : -1),
        //                        MTerminalTyp = (byte?)terminal,
        //                    };
        //                    db.Transactions.InsertOnSubmit(trans);
        //                    db.SubmitChanges();

        //                }
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("invoiceUID", invoiceUID);
        //                logger.LogError(ex, "in Function doRefuand action");
        //                if (!result.IsSuccess)
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //            }
        //            logger.LogInformation("Do Refund Action Function for " + invoiceUID + " invoiceUID is finished");
        //            return result;
        //        }
        //        //**** ------  CardChargs Methods ------ ****//

        //        public ActionResult GetVoucher(int merchantCode, int terminalCode, long invoiceUID, int voucherType, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, decimal cardAmount, string email, string mobile, string clientIP, ulong loadCard, int count, ModernTerminal terminal, string transactionId, string transactionDate, int seqCounter, int destCommandID, string appName = null)
        //        {
        //            return GetVoucherByLanguage(merchantCode, terminalCode, invoiceUID, voucherType, cardnumber, pin2, cvv2, expireMonth, expireYear, cardAmount, email, mobile, clientIP, loadCard, count, terminal, UiLanguages.Fa, transactionId, transactionDate, seqCounter, destCommandID, appName);
        //        }

        //        public ActionResult GetVoucherByLanguage(int merchantCode, int terminalCode, long invoiceUID, int voucherType, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, decimal cardAmount, string email, string mobile, string clientIP, ulong loadCard, int count, ModernTerminal terminal, UiLanguages language, string transactionId, string transactionDate, int seqCounter, int destCommandID, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("GetVoucher Function is started voucherType: {0}, cardNumber: {1}, clientIP: {2}, cardAmount: {3}, loadCard: {4}, terminal: {5} , merchantCode:{6} , terminalCode:{7} , invoiceUID : {8} , transactionId :{9}, transactionDate:{10} , seqCounter:{11}, destCommandID : {12} , mobile:{13}", voucherType, cardnumber.ToSafeString().ToCardNumDisplayFormat(), clientIP, cardAmount, loadCard, terminal, merchantCode, terminalCode, invoiceUID, transactionId, transactionDate, seqCounter, destCommandID, mobile));
        //            ActionResult result = new ActionResult();
        //            ActionResult reverseResult = new ActionResult();
        //            bool loadCardResult;

        //            voucherType = GetVoucherType(voucherType, cardAmount);

        //            DataTable dt = new DataTable();
        //            DataRow dr;
        //            dt.Columns.Add("ReferenceNumber", typeof(long));
        //            dt.Columns.Add("SeqCounter", typeof(int));
        //            dt.Columns.Add("TransactionDate", typeof(string));
        //            dt.Columns.Add("CardPin", typeof(string));
        //            dt.Columns.Add("CardSerial", typeof(string));
        //            dt.Columns.Add("CardAmount", typeof(int));
        //            dt.Columns.Add("CardRealAmount", typeof(decimal));
        //            dt.Columns.Add("IsSuccess", typeof(bool));
        //            dt.Columns.Add("Message", typeof(string));
        //            dt.Columns.Add("CardNumber", typeof(string));
        //            dt.Columns.Add("Result", typeof(string));
        //            try
        //            {
        //                language.Set();
        //                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
        //                {
        //                    merchantCode = Settings.MobileMerchantId;
        //                    terminalCode = Settings.MobileTerminalId;
        //                }

        //                ClientAuth(transactionId);

        //                if (!string.IsNullOrEmpty(transactionId))
        //                {
        //                    var valildationRes = Utility.ValidateTransactionId(language, transactionId);
        //                    if (!valildationRes.IsSuccess)
        //                    {
        //                        result.ResultData = valildationRes.ResultData;
        //                        throw new LocalException("transactionId is not valid", valildationRes.Message);
        //                    }
        //                }

        //                if (cardnumber.IsShetabCard())
        //                {
        //                    string[] validList = Settings.GetVoucherAccessList.ToSafeString().Split(',');
        //                    if (!validList.Contains(terminal.ToString()))
        //                        throw new LocalException("GetVoucher does not allowed on this card", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, language), MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, true, cardAmount, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (count > Settings.MaxChargeCount) throw new LocalException("Count of vouchers in invalid", MessageText.GetMessageText(MessageText.NOT_ALLOWED_CHARG_CARD_COUNT_CODE, language), MessageResult.ErrorTransactionInvalid, "count", count);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Invoice thisInvoice = null;
        //                if (invoiceUID != 0)
        //                {
        //                    thisInvoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                    if (thisInvoice == null) throw new LocalException("Invoice not found", MessageText.GetMessageText(MessageText.INVOICE_NOT_FIND_CODE, language), "invoiceUID", invoiceUID);
        //                }

        //                try
        //                {
        //                    var amount = Utility.ConvertToEnum<ChargeCardAmount>(cardAmount);
        //                }
        //                catch
        //                {
        //                    throw new LocalException("Charge amount does not exist in valid list", MessageText.GetMessageText(MessageText.INVALID_CYBERCARD_AMOUNT_CODE, language), MessageResult.InvalidAmount, "Amount", cardAmount.ToString());
        //                }

        //                for (int i = 0; i < count; i++)
        //                {
        //                    logger.LogInformation("The number of GetVoucher message to send is: " + (i + 1));
        //                    ChargeCardMessage chargeCardMessage = new ChargeCardMessage
        //                    {
        //                        CardNumber = cardnumber,
        //                        Cvv2 = cvv2,
        //                        Pin2 = pin2,
        //                        ExpireMonth = expireMonth.ToString(),
        //                        ExpireYear = expireYear.ToString(),
        //                        ChargeCardAmount = Utility.ConvertToEnum<ChargeCardAmount>(cardAmount),
        //                        Email = email,
        //                        IP = clientIP,
        //                        Company = voucherType,
        //                        ModernTerminalType = terminal,
        //                        DestCommandID = destCommandID,
        //                        AppName = appName,
        //                        CardHolderMobileNo = mobile
        //                    };


        //                    if (Settings.SetSeqNumberTranDateByCaller)
        //                    {
        //                        if (!string.IsNullOrEmpty(transactionDate) && seqCounter != 0)
        //                        {
        //                            ValidateCustomTrxDate(transactionDate, language);

        //                            chargeCardMessage.TransactionDate = Utility.ToFormatedString(Convert.ToDateTime(transactionDate));
        //                            chargeCardMessage.SeqCounter = seqCounter;
        //                        }
        //                    }


        //                    if (invoiceUID != 0)
        //                    {
        //                        chargeCardMessage.MerchantCode = thisInvoice.MerchID;
        //                        chargeCardMessage.TerminalCode = thisInvoice.TermID;
        //                    }

        //                    if (merchantCode != 0 && terminalCode != 0)
        //                    {
        //                        chargeCardMessage.MerchantCode = merchantCode;
        //                        chargeCardMessage.TerminalCode = terminalCode;
        //                    }

        //                    ChargeCardRM responseMessage = (ChargeCardRM)MessageManager.Send(chargeCardMessage);

        //                    dr = dt.NewRow();
        //                    dr["ReferenceNumber"] = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(chargeCardMessage.ReferenceNumber)) : chargeCardMessage.ReferenceNumber;
        //                    dr["TransactionDate"] = chargeCardMessage.TransactionDate;
        //                    dr["SeqCounter"] = chargeCardMessage.SeqCounter;
        //                    dr["IsSuccess"] = false;
        //                    dr["Result"] = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(chargeCardMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                    Transaction transaction = null;
        //                    ChargeCardPay chargeCard = null;
        //                    long? invUID = invoiceUID == 0 ? (long?)null : invoiceUID;

        //                    try
        //                    {
        //                        if (!string.IsNullOrEmpty(chargeCardMessage.TransactionDate))
        //                        {
        //                            transaction = new Transaction(cardnumber)
        //                            {
        //                                ReferenceNumber = (int)chargeCardMessage.ReferenceNumber,
        //                                TransactionDate = Convert.ToDateTime(chargeCardMessage.TransactionDate),
        //                                SeqCounter = chargeCardMessage.SeqCounter,
        //                                CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                                IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                                TransKind = (int)chargeCardMessage.Code,
        //                                Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                                Amount = (decimal)chargeCardMessage.ChargeCardAmount,
        //                                ClientIP = clientIP,
        //                                MTerminalTyp = (byte?)terminal,
        //                                InvoiceUID = invUID,
        //                                TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                                UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null,
        //                                TransactionId = transactionId == "" ? null : transactionId,
        //                            };
        //                            if (responseMessage != null && responseMessage.MainResult == MessageResult.Success)
        //                            {
        //                                chargeCard = new ChargeCardPay
        //                                {
        //                                    ReferenceNumber = (int)chargeCardMessage.ReferenceNumber,
        //                                    TransactionDate = Convert.ToDateTime(chargeCardMessage.TransactionDate),
        //                                    CardPin = responseMessage.Card.CardPin,
        //                                    CardSerial = responseMessage.Card.CardSerial,
        //                                    CardRealAmount = responseMessage.Card.CardRealAmount,
        //                                    Company = voucherType,
        //                                    Transaction = transaction
        //                                };
        //                                db.ChargeCardPays.InsertOnSubmit(chargeCard);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            transaction = new Transaction(cardnumber)
        //                            {
        //                                ReferenceNumber = (int)chargeCardMessage.ReferenceNumber,
        //                                TransactionDate = DateTime.Now,
        //                                SeqCounter = chargeCardMessage.SeqCounter,
        //                                CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                                IsSuccess = false,
        //                                TransKind = (int)chargeCardMessage.Code,
        //                                Result = -2,
        //                                Amount = (decimal)chargeCardMessage.ChargeCardAmount,
        //                                ClientIP = clientIP,
        //                                MTerminalTyp = (byte?)terminal,
        //                                InvoiceUID = invUID,
        //                                TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
        //                                UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null,
        //                                TransactionId = transactionId == "" ? null : transactionId,
        //                            };
        //                        }
        //                        transaction.DestCommandID = destCommandID;
        //                        if (!string.IsNullOrEmpty(transactionId))
        //                            db.TransactionIds.InsertOnSubmit(new TransactionId() { TranId = transactionId });

        //                        var transDetail = new TransactionDetail(transaction)
        //                        {
        //                            Email = email,
        //                            MerchantCode = chargeCardMessage.MerchantCode,
        //                            TerminalCode = chargeCardMessage.TerminalCode,
        //                            AppName = chargeCardMessage.AppName,
        //                            PhoneNumber = chargeCardMessage.CardHolderMobileNo
        //                        };
        //                        db.TransactionDetails.InsertOnSubmit(transDetail);
        //                        db.Transactions.InsertOnSubmit(transaction);
        //                        db.SubmitChanges();
        //                        //TODO TransactionRedis
        //                        logger.LogInformation("GetVoucher -> try section finished without exception.");
        //                    }
        //                    catch (Exception ex)
        //                    {


        //                        #region Retry

        //                        if (responseMessage != null && responseMessage.MainResult == MessageResult.Success && ex is SqlException)
        //                        {
        //                            try
        //                            {
        //                                logger.LogInformation("GetVoucher -> Try to retry SubmitChanges.");
        //                                db.SubmitChanges();
        //                                //TODO TransactionRedis
        //                                logger.LogInformation("GetVoucher -> SubmitChanges finished successfuly.");
        //                            }
        //                            catch (Exception exp)
        //                            {
        //                                logger.LogError(exp, "GetVoucher -> An error occured in retrying of saving transaction");

        //                                reverseResult = SendReverse(chargeCardMessage.ReferenceNumber, chargeCardMessage.SeqCounter, Convert.ToDateTime(chargeCardMessage.TransactionDate), cardnumber,
        //                                    terminal, (int)chargeCardMessage.Code, (int)chargeCardMessage.MerchantCode, chargeCardMessage.TerminalCode, clientIP, (decimal)chargeCardMessage.ChargeCardAmount, invoiceUID, string.Empty, 0);

        //                                if (reverseResult.IsSuccess)
        //                                {
        //                                    logger.LogInformation(string.Format("OnException --> charge card successfully reversed. invoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                                    if (thisInvoice != null)
        //                                    {
        //                                        try
        //                                        {
        //                                            GatewayDBDataContext dataContext = ConnectionFactory.GetDBCon();
        //                                            thisInvoice = dataContext.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);
        //                                            thisInvoice.VerificationState = (int)PaymentVerification.SystemError;
        //                                            dataContext.SubmitChanges();
        //                                            logger.LogInformation(string.Format("Update PaymentVerification.SystemError finished successfully InvoiceUID: {0}, Cardnumber: {1}", invoiceUID, cardnumber.ToCardNumDisplayFormat()));
        //                                        }
        //                                        catch (Exception exc)
        //                                        {
        //                                            logger.LogError(exc, "!!!!!!! NotInsertedChargeCardPayment, error in update PaymentVerification.SystemError on invoice why?????!!!!!!");
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    logger.LogError(string.Format("Attention !!!!!! SendReverse was not successful. ReferenceNumber:{0}, TransactionDate:{1} ", chargeCardMessage.ReferenceNumber, chargeCardMessage.TransactionDate));
        //                                    MessageManager.PrepareTransactionForReverse(chargeCardMessage.ReferenceNumber, Convert.ToDateTime(chargeCardMessage.TransactionDate), null, null);
        //                                }

        //                                result.IsSuccess = !reverseResult.IsSuccess;
        //                                result.Message = MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language);
        //                            }
        //                        }

        //                        #endregion

        //                        if (transaction != null)
        //                        {
        //                            ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                            ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                            ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                            ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                            ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                            ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                            ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                            ex.Data.SafeAdd("Amount", transaction.Amount);
        //                            ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                            ex.Data.SafeAdd("DestCommandID", transaction.DestCommandID);
        //                            ex.Data.SafeAdd("TransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                            ex.Data.SafeAdd("ChargeCardPayInsertCommand", GetChargeCardPayInsertCommand(chargeCard));
        //                        }
        //                        else
        //                        {
        //                            ex.Data.SafeAdd("ReferenceNumber", chargeCardMessage.ReferenceNumber);
        //                            ex.Data.SafeAdd("TransactionDate", chargeCardMessage.TransactionDate);
        //                            ex.Data.SafeAdd("SeqCounter", chargeCardMessage.SeqCounter);
        //                            ex.Data.SafeAdd("Data", chargeCardMessage.ToString());
        //                            ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                            ex.Data.SafeAdd("Amount", chargeCardMessage.ChargeCardAmount);
        //                            ex.Data.SafeAdd("ClinetIP", clientIP);
        //                        }
        //                        logger.LogError(ex, "GetVoucher Payment");
        //                    }

        //                    if (responseMessage != null)
        //                    {
        //                        //dr["Message"] = (language == UiLanguages.Fa ? responseMessage.ResultMessage : responseMessage.ResultMessageEN);
        //                        dr["Message"] = responseMessage.ResultMessage;
        //                        if (responseMessage.MainResult == MessageResult.Success)
        //                        {
        //                            logger.LogInformation(string.Format("GetVoucher finished successfully Transaction with number: {0} ,refrenceNumber: {1}", (i + 1), responseMessage.ReferenceNumber));
        //                            dr["CardPin"] = responseMessage.Card.CardPin;
        //                            dr["CardSerial"] = responseMessage.Card.CardSerial;
        //                            dr["CardAmount"] = responseMessage.Card.CardAmount;
        //                            dr["CardRealAmount"] = responseMessage.Card.CardRealAmount;
        //                            dr["CardNumber"] = cardnumber.ToSafeString().ToCardNumDisplayFormat();
        //                            dr["IsSuccess"] = true;
        //                            result.IsSuccess = true;
        //                            if (thisInvoice != null)
        //                            {
        //                                thisInvoice.TransactionDate = transaction.TransactionDate;
        //                                thisInvoice.VerificationState = thisInvoice.Terminal.TwoStep ? (int)PaymentVerification.VerifySuspend : (int)PaymentVerification.Verified;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            logger.LogInformation(string.Format("GetVoucher was not successfull Transaction with number: {0} ,refrenceNumber: {1}", (i + 1), responseMessage.ReferenceNumber));
        //                            if (thisInvoice != null)
        //                                thisInvoice.VerificationState = (int)PaymentVerification.FailedPayment;

        //                            if (!(responseMessage.MainResult == MessageResult.Success && responseMessage.MainResult == MessageResult.NotSend &&
        //                                responseMessage.MainResult == MessageResult.NoResponse && responseMessage.MainResult == MessageResult.Null &&
        //                                responseMessage.MainResult == MessageResult.Unknown && responseMessage.MainResult == MessageResult.InternalError))
        //                            {
        //                                dt.Rows.Add(dr);
        //                                break;
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        dr["Message"] = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);
        //                        if (thisInvoice != null)
        //                            thisInvoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                    }

        //                    dr["TransactionDate"] = transaction.TransactionDate.ToString("yyyy/MM/dd HH:mm:ss");
        //                    dt.Rows.Add(dr);

        //                    try
        //                    {
        //                        db.SubmitChanges();
        //                    }
        //                    catch (ChangeConflictException ex)
        //                    {
        //                        logger.LogError("ChangeConflictException occured in GetVoucher. Trying to resolve ...");
        //                        LogChangeConflictExceptions(db.ChangeConflicts, ex);
        //                        db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
        //                        db.SubmitChanges();
        //                        logger.LogInformation("ChangeConflictException in GetVoucher resolved successfuly.");

        //                    }

        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                dr = dt.NewRow();
        //                dr["Result"] = ex.ResultCode;
        //                dr["Message"] = ex.ResultMessage;
        //                dr["IsSuccess"] = false;
        //                dr["ReferenceNumber"] = 0;
        //                dr["TransactionDate"] = DateTime.Now.ToString();
        //                dr["SeqCounter"] = 0;
        //                dt.Rows.Add(dr);
        //                logger.LogWarning(ex, "GetVoucher Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                dr = dt.NewRow();
        //                dr["Message"] = MessageText.UNKNOWN_ERROR;
        //                dr["IsSuccess"] = false;
        //                dr["ReferenceNumber"] = 0;
        //                dr["TransactionDate"] = DateTime.Now.ToString();
        //                dr["SeqCounter"] = 0;
        //                dt.Rows.Add(dr);
        //                ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("IrancellCardAmount", cardAmount);
        //                ex.Data.SafeAdd("IrancellCardCount", count);
        //                ex.Data.SafeAdd("ClinetIP", clientIP);
        //                ex.Data.SafeAdd("transactionId", transactionId);
        //                logger.LogError(ex, "GetVoucher Function");
        //            }

        //            DataSet ds = new DataSet();
        //            ds.Tables.Add(dt);
        //            result.ResultLists = ds;
        //            logger.LogInformation(string.Format("GetVoucher Function is finished voucherType: {0}, cardNumber: {1} ,clientIP: {2}", voucherType, cardnumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        private void ValidateCustomTrxDate(string transactionDate, UiLanguages language)
        //        {
        //            DateTime dtOutput;
        //            if (!DateTime.TryParse(transactionDate, out dtOutput) || dtOutput.Year < 1900)
        //                throw new LocalException("invalid transaction date format", MessageText.GetMessageText(MessageText.INVALID_DATA, language));
        //        }

        //        int GetVoucherType(int voucherType, decimal cardAmount)
        //        {
        //            int voucherCompany = voucherType;
        //            if (Settings.ChangeCompanyToFanapIC)
        //                if (voucherType == (int)ChargeCompany.Irancell)
        //                    voucherCompany = (int)ChargeCompany.FanapIC;

        //            if (voucherType == (int)ChargeCompany.Mci && cardAmount == (int)ChargeCardAmount.CC1000)
        //            {
        //                if (Settings.ChangeMCI1000Company)
        //                    voucherCompany = (int)ChargeCompany.Jiring1000;//9913
        //            }
        //            return voucherCompany;
        //        }

        //        public ActionResult GetChargeCompany(int merchantcode, int terminalCode, int company, decimal amount)
        //        {
        //            return GetChargeCompanyByLanguage(merchantcode, terminalCode, company, amount, UiLanguages.Fa);
        //        }

        //        public ActionResult GetChargeCompanyByLanguage(int merchantcode, int terminalCode, int company, decimal amount, UiLanguages language)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("try to getchargeCompany. merchId:{0},termId:{1},company:{2},amount:{3}", merchantcode, terminalCode, company, amount));
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                Merchant merchant = db.Merchants.FirstOrDefault(merch => merch.MerchID == merchantcode);
        //                if (merchant == null) throw new LocalException("merchant does not exist", MessageText.GetMessageText(MessageText.MERCHANT_DOSE_NOT_EXISTS_CODE, language), "merchID", merchantcode);

        //                List<BillCompany> billCompanies = (from billCom in db.BillCompanies
        //                                                   where billCom.BankCode == merchant.BankCode && billCom.ComCode == company && billCom.BillKind == (int)ChargeCompanyType.Voucher && billCom.ChargeCompany != null
        //                                                   select billCom).ToList();
        //                if (billCompanies.Count == 0) throw new LocalException("ChargeCompany for this bank not found", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), "ChargeOperator", company);
        //                if (billCompanies.Count != 1)
        //                {
        //                    if (amount != 0)
        //                    {
        //                        BillCompany billCompany = billCompanies.FirstOrDefault(b => b.Amount == amount);

        //                        if (billCompany == null)
        //                        {
        //                            billCompany = billCompanies.FirstOrDefault(b => b.Amount == null);
        //                            if (billCompany == null) throw new LocalException("More than one chargeCompany found. But this amount not found", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), "ChargeOperator", company);
        //                        }
        //                        result.ResultData = billCompany.ChargeCompany.ToSafeInt();
        //                    }
        //                    else
        //                    {
        //                        result.ObjArray = new object[billCompanies.Count];

        //                        for (int i = 0; i < billCompanies.Count; i++)
        //                            result.ObjArray[i] = billCompanies[i].ChargeCompany;
        //                    }
        //                }
        //                else
        //                {
        //                    result.ResultData = billCompanies[0].ChargeCompany.ToSafeInt();
        //                }
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogError(ex, "GetChargeCompany");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("merchantcode", merchantcode);
        //                ex.Data.SafeAdd("company", company);
        //                logger.LogError(ex, "GetChargeCompany");
        //            }
        //            logger.LogInformation("getchargeCompany function is finished");
        //            return result;
        //        }

        //        public ActionResult ChargeTopupPayment(long merchantCode, int terminalCode, int chargeCompany, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, int cardAmount, string email, string phoneNumber, string topupType, string clientIP, ulong loadCard, string additionalData, ModernTerminal terminal, string transactionDate, int seqCounter, int destCommandID, string appName = null, string verifyIndex = "", long invoiceUID = 0, UiLanguages language = UiLanguages.Fa, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation($"Get Start ChargeTopupPayment Function for chargeCompany: {chargeCompany}, cardNumber: {cardnumber.ToCardNumDisplayFormat()}, cardAmount: {cardAmount}, phoneNumber: {phoneNumber}, clinetIP: {clientIP}, merchantCode: {merchantCode}, terminalCode: {terminalCode} , transactionDate:{transactionDate}, seqCounter: {seqCounter}, destCommandID: {destCommandID}, verifyIndex: {verifyIndex}, cardHolderMobileNo: {cardHolderMobileNo}.");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            MCITopupMessage mciMessage = null;
        //            MCITopupRM responseMessage = null;
        //            Invoice invoice = null;
        //            var db = ConnectionFactory.GetDBCon();

        //            try
        //            {
        //                language.Set();

        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, true, cardAmount, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                if (Settings.HasTwoStepTopup)
        //                {
        //                    result = VerifyTopup(merchantCode, terminalCode, cardnumber, pin2, cvv2, expireMonth, expireYear, email, topupType, clientIP, terminal, verifyIndex, phoneNumber, cardAmount, appName);
        //                    if (!result.IsSuccess)
        //                        throw new LocalException("Verify topup was not successfull.", result.Message, result.Result);

        //                    Thread.Sleep(1000);
        //                }

        //                if (!phoneNumber.IsMobileNumber()) throw new LocalException("Phone Number in invalid or null", MessageText.INVALID_DATA, "phoneNember", phoneNumber);

        //                ValidateChargCompany(chargeCompany);

        //                if (cardAmount > Settings.MaxTopupChargeAmount || cardAmount < Settings.MinTopupChargeAmount) throw new LocalException("Invalid Amount", MessageText.INVALID_INPUT_AMOUNT, MessageResult.IncorrectAmount);

        //                if (invoiceUID != 0)
        //                {
        //                    invoice = db.Invoices.FirstOrDefault(inv => inv.InvoiceUID == invoiceUID);

        //                    ActionResult actionResult = CheckInvoiceState(invoice);
        //                    if (!actionResult.IsSuccess) throw new LocalException("Invoice is not ok", actionResult.Message, MessageResult.InternalError);
        //                }
        //                int chargeType = 0;

        //                ITopupProductModel topUptype = null;
        //                if (!string.IsNullOrEmpty(verifyIndex))
        //                {
        //                    topUptype = TopupProductManagement.GetTopupProductByVerifyIndex(verifyIndex);

        //                    if (topUptype == null)
        //                        throw new LocalException("TopUp type not found.", Messages.InternalError, "VerifyIndex", verifyIndex);

        //                    chargeType = topUptype.ChargeType.ToSafeInt();
        //                    cardAmount = (int)Math.Round(cardAmount * ((0.01 * topUptype.Tax) + 1));
        //                }

        //                mciMessage = new MCITopupMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    ChargeCardAmount = cardAmount,
        //                    PhoneNumber = phoneNumber,
        //                    Company = chargeCompany,
        //                    Email = email,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    TopupType = topupType,
        //                    DestCommandID = destCommandID,
        //                    AppName = appName,
        //                    ChargeType = chargeType,
        //                    VerifyIndex = verifyIndex,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                if (Settings.SetSeqNumberTranDateByCaller)
        //                {
        //                    if (!string.IsNullOrEmpty(transactionDate) && seqCounter != 0)
        //                    {
        //                        ValidateCustomTrxDate(transactionDate, UiLanguages.Fa);

        //                        mciMessage.TransactionDate = Utility.ToFormatedString(Convert.ToDateTime(transactionDate));
        //                        mciMessage.SeqCounter = seqCounter;
        //                    }
        //                }

        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    mciMessage.MerchantCode = merchantCode;
        //                    mciMessage.TerminalCode = terminalCode;
        //                }

        //                responseMessage = (MCITopupRM)MessageManager.Send(mciMessage);

        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(mciMessage.ReferenceNumber)) : mciMessage.ReferenceNumber;
        //                result.TransDate = mciMessage.TransactionDate;
        //                result.SeqNumber = mciMessage.SeqCounter;
        //                result.IsSuccess = false;
        //                result.Result = (responseMessage != null)
        //                                ? responseMessage.MainResult
        //                                : string.IsNullOrEmpty(mciMessage.TransactionDate)
        //                                      ? MessageResult.NotSend
        //                                      : MessageResult.TopupUnknownResult;

        //                if (responseMessage != null && responseMessage.UnqReferenceNumber != null)
        //                    result.ResultData = responseMessage.UnqReferenceNumber;

        //                if (invoice != null && responseMessage == null)
        //                {
        //                    invoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                    throw new LocalException("no response from switch", MessageText.GetMessageText(MessageText.TOPUP_UNKNOWN_RESULT_CODE, language), MessageResult.TopupUnknownResult);
        //                }

        //                ChargeCardPay chargeCard;

        //                if (!string.IsNullOrEmpty(mciMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)mciMessage.ReferenceNumber,
        //                        TransactionDate =
        //                                                Convert.ToDateTime(mciMessage.TransactionDate),
        //                        SeqCounter = mciMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                                                ((responseMessage != null) &&
        //                                                 (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)mciMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = (decimal)mciMessage.ChargeCardAmount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.EpaymentTopupTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : null,
        //                        InvoiceUID = invoiceUID != 0 ? invoiceUID : (long?)null
        //                    };

        //                    if (responseMessage != null && responseMessage.MainResult == MessageResult.Success)
        //                    {
        //                        chargeCard = new ChargeCardPay
        //                        {
        //                            ReferenceNumber = (int)mciMessage.ReferenceNumber,
        //                            TransactionDate = Convert.ToDateTime(mciMessage.TransactionDate),
        //                            CardPin = null,
        //                            CardSerial = null,
        //                            CardRealAmount = (decimal)mciMessage.ChargeCardAmount,
        //                            Company = chargeCompany,
        //                            Mobile = phoneNumber,
        //                            Transaction = transaction,
        //                            ChargeType = (short?)chargeType,
        //                            VerifyIndex = verifyIndex
        //                        };
        //                        db.ChargeCardPays.InsertOnSubmit(chargeCard);
        //                    }
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)mciMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = mciMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)mciMessage.Code,
        //                        Result = -2,
        //                        Amount = (decimal)mciMessage.ChargeCardAmount,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.EpaymentTopupTerminalID,
        //                        InvoiceUID = invoiceUID != 0 ? invoiceUID : (long?)null
        //                    };
        //                }
        //                transaction.DestCommandID = destCommandID;

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = (terminalCode != 0) ? terminalCode : Settings.EpaymentTopupTerminalID,
        //                    AppName = mciMessage.AppName,
        //                    PhoneNumber = mciMessage.CardHolderMobileNo
        //                };

        //                db.TransactionDetails.InsertOnSubmit(transDetail);

        //                db.Transactions.InsertOnSubmit(transaction);
        //                db.SubmitChanges();
        //                //TODO TransactionRedis
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("DestCommandID", transaction.DestCommandID);
        //                    ex.Data.SafeAdd("InsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", mciMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", mciMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", mciMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", mciMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", mciMessage.ChargeCardAmount);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "ChargeTopupPayment Payment");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = mciMessage.SeqCounter;
        //                    result.TransDate = mciMessage.TransactionDate;

        //                    if (invoiceUID != 0)
        //                    {
        //                        invoice.TransactionDate = Convert.ToDateTime(responseMessage.TransactionDate);
        //                        if (invoice.Terminal.TwoStep)
        //                            invoice.VerificationState = (int)PaymentVerification.VerifySuspend;
        //                        else
        //                            invoice.VerificationState = (int)PaymentVerification.Verified;
        //                    }


        //                    //result.RefrenceNumber = mciMessage.ReferenceNumber;
        //                }
        //                else
        //                {
        //                    result.Message = responseMessage.ResultMessage;
        //                    if (invoiceUID != 0)
        //                        invoice.VerificationState = (int)PaymentVerification.FailedPayment;
        //                }
        //                db.SubmitChanges();
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("ChargeTopupPayment Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber finished");
        //            return result;
        //        }

        //        private void ValidateChargCompany(int chargeCompany)
        //        {
        //            if (chargeCompany != (int)ChargeCompany.IrancellTopup &&
        //                chargeCompany != (int)ChargeCompany.MciTopup &&
        //                chargeCompany != (int)ChargeCompany.RightelTopup &&
        //                chargeCompany != (int)ChargeCompany.FanapMobileTopup &&
        //                chargeCompany != (int)ChargeCompany.ShuttleTopup)
        //                throw new LocalException("invalid charge company", MessageText.INVALID_DATA);
        //        }

        //        public ActionResult GetTopUpProducts()
        //        {
        //            var result = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation("Try to GetTopUpProducts.");

        //                ClientAuth();

        //                var topupProducts = TopupProductManagement.GetAllTopupProducts(false);
        //                result.ResultData = topupProducts.ToJson();
        //                result.IsSuccess = true;
        //                result.Message = Messages.SuccessResult.Message;
        //                result.Result = MessageResult.Success;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result.IsSuccess = true;
        //                result.Message = Messages.UnknownError.Message;
        //                result.Result = MessageResult.Unknown;
        //            }
        //            return result;
        //        }

        //        private ActionResult VerifyTopup(long merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string topupType, string clientIP, ModernTerminal terminal, string verifyIndex, string phoneNumber, int payAmount, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation($"Start of VerifyTopup merchantCode: {merchantCode}, terminalCode: {terminalCode}, cardnumber: {cardnumber},  pin2:{pin2}, cvv2: {cvv2}, expireMonth: {expireMonth}, expireYear: {expireYear}, topupType:{topupType}, clientIP: {clientIP}, terminal: {terminal}, verifyIndex: {verifyIndex}, phoneNumber: {phoneNumber}, payAmount: {payAmount}, appName:{appName} cardHolderMobileNo:{cardHolderMobileNo}.");
        //            ActionResult result = new ActionResult();

        //            Transaction transaction = null;
        //            VerifyTopupMessage topupMessage = null;
        //            VerifyTopupRM responseMessage = null;

        //            try
        //            {

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, 0, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                int chargeType = 0;

        //                ITopupProductModel topUptype = null;
        //                if (!string.IsNullOrEmpty(verifyIndex))
        //                {
        //                    topUptype = TopupProductManagement.GetTopupProductByVerifyIndex(verifyIndex);

        //                    if (topUptype == null)
        //                        throw new LocalException("TopUp type not found.", Messages.InternalError, "VerifyIndex", verifyIndex);

        //                    chargeType = topUptype.ChargeType.ToSafeInt();
        //                    payAmount = (int)Math.Round(payAmount * ((0.01 * topUptype.Tax) + 1));
        //                }


        //                topupMessage = new VerifyTopupMessage()
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Email = email,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    PhoneNumber = phoneNumber,
        //                    ChargeType = chargeType,
        //                    VerifyIndex = verifyIndex,
        //                    PayAmount = payAmount,
        //                    CardHolderMobileNo = cardHolderMobileNo

        //                };

        //                if (merchantCode != 0 && terminalCode != 0)
        //                {
        //                    topupMessage.MerchantCode = merchantCode;
        //                    topupMessage.TerminalCode = terminalCode;
        //                }

        //                responseMessage = (VerifyTopupRM)MessageManager.Send(topupMessage);

        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(topupMessage.ReferenceNumber)) : topupMessage.ReferenceNumber;
        //                result.TransDate = topupMessage.TransactionDate;
        //                result.SeqNumber = topupMessage.SeqCounter;
        //                result.IsSuccess = false;
        //                result.Result = (responseMessage != null)
        //                                ? responseMessage.MainResult
        //                                : string.IsNullOrEmpty(topupMessage.TransactionDate)
        //                                      ? MessageResult.NotSend
        //                                      : MessageResult.Null;

        //                if (responseMessage != null && responseMessage.UnqReferenceNumber != null)
        //                    result.ResultData = responseMessage.UnqReferenceNumber;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(topupMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)topupMessage.ReferenceNumber,
        //                        TransactionDate =
        //                                                Convert.ToDateTime(topupMessage.TransactionDate),
        //                        SeqCounter = topupMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess =
        //                                                ((responseMessage != null) &&
        //                                                 (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)topupMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : null,
        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)topupMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = topupMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)topupMessage.Code,
        //                        Result = -2,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = (terminalCode != 0) ? terminalCode : Settings.MyTerminalID,
        //                    };
        //                }

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = merchantCode,
        //                    TerminalCode = (terminalCode != 0) ? terminalCode : Settings.MyTerminalID,
        //                    AppName = topupMessage.AppName,
        //                    PhoneNumber = topupMessage.CardHolderMobileNo
        //                };

        //                db.TransactionDetails.InsertOnSubmit(transDetail);

        //                db.Transactions.InsertOnSubmit(transaction);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("DestCommandID", transaction.DestCommandID);
        //                    ex.Data.SafeAdd("InsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", topupMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", topupMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", topupMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", topupMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex);
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = topupMessage.SeqCounter;
        //                    result.TransDate = topupMessage.TransactionDate;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //            logger.LogInformation("VerifyTopup Payment Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber is finished");
        //            return result;
        //        }

        //        public ActionResult IrancellCardPayment(int merchantCode, int terminalCode, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, int cardAmount, int cardRealAmount, string email, string mobile, string clientIP, ChargeCard card, ulong loadCard, int count, ModernTerminal terminal, string appName = null)
        //        {
        //            return GetVoucher(0, 0, 0, (int)ChargeCompany.Irancell, cardnumber, pin2, cvv2, expireMonth, expireYear, cardAmount, email, mobile, clientIP, loadCard, count, terminal, "", "", 0, 0, appName);
        //        }
        //        //**** ------  CyberCard Methods ------ ****//

        //        public ActionResult GetCyberCardCommision(string srcCardNumber, decimal amount, CyberCardAction action, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("try to get cyber card comission. srcCardnumber:{0},amount:{1},action:{2},clientIP:{3},terminal:{4}", srcCardNumber.ToCardNumDisplayFormat(), amount, action, clientIP, mTerminal));
        //            try
        //            {
        //                ClientAuth();
        //                if (mTerminal == ModernTerminal.Finix)
        //                {
        //                    result.ResultData = (decimal)Settings.FinixCyberCardComission;
        //                    result.IsSuccess = true;
        //                }
        //                else if (!srcCardNumber.IsShetabCard() && action == CyberCardAction.Charge)
        //                {
        //                    result.ResultData = (decimal)0;
        //                    result.IsSuccess = true;
        //                }
        //                else
        //                {
        //                    switch (action)
        //                    {
        //                        case CyberCardAction.Issue:
        //                        case CyberCardAction.Extend:
        //                            {
        //                                decimal cyberMaxComission = Settings.CCMaxComission;
        //                                decimal cyberMinComission = Settings.CCMinComission;
        //                                decimal percent = Settings.CCComissionPercent;
        //                                decimal percComission = percent * amount;
        //                                if (percComission > cyberMaxComission)
        //                                    percComission = cyberMaxComission;
        //                                if (percComission < cyberMinComission)
        //                                    percComission = cyberMinComission;

        //                                result.ResultData = Math.Round(percComission);
        //                                result.IsSuccess = true;

        //                            }
        //                            break;
        //                        case CyberCardAction.Charge:
        //                            {
        //                                decimal cyberMaxComission = Settings.ChCCMaxComission;
        //                                decimal cyberMinComission = Settings.ChCCMinComission;
        //                                decimal percent = Settings.ChCCComissionPercent;
        //                                decimal percComission = percent * amount;
        //                                if (percComission > cyberMaxComission)
        //                                    percComission = cyberMaxComission;
        //                                if (percComission < cyberMinComission)
        //                                    percComission = cyberMinComission;

        //                                result.ResultData = Math.Round(percComission);
        //                                result.IsSuccess = true;
        //                            }
        //                            break;
        //                        default:
        //                            {
        //                                throw new Exception("Cyber card action is unrecognized");
        //                            }
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("action", action);
        //                ex.Data.SafeAdd("terminal", mTerminal);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                logger.LogError(ex, "GetCyberCardCommision");
        //            }
        //            logger.LogInformation("CyberCard function is finished");
        //            return result;
        //        }

        //        public ActionResult GetCyberCardSrcInfo(string cyberCardNumber, string clientIP, string email, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetCyberCardSrcInfo function is started cybercardNumber : {0} ,clientIP : {1}", cyberCardNumber.ToCardNumDisplayFormat(), clientIP));
        //                ClientAuth();

        //                if (!Utility.CheckCardNumber(cyberCardNumber)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                var thisCard = (from trans in db.Transactions
        //                                join cyber in db.CyberCards on trans.InvoiceUID equals cyber.InvoiceUID
        //                                where cyber.CardNumber == cyberCardNumber
        //                                && cyber.Action == (int)CyberCardAction.Issue
        //                                orderby trans.TransactionDate descending
        //                                select trans.CardNumber).FirstOrDefault();

        //                if (thisCard == null)
        //                    thisCard = (from trans in db.ArcTransactions
        //                                join cyber in db.CyberCards on trans.InvoiceUID equals cyber.InvoiceUID
        //                                where cyber.CardNumber == cyberCardNumber
        //                                && cyber.Action == (int)CyberCardAction.Issue
        //                                orderby trans.TransactionDate descending
        //                                select trans.CardNumber).FirstOrDefault();

        //                if (thisCard == null) throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, "cybercardnum", cyberCardNumber.ToCardNumDisplayFormat());
        //                result = GetCardInformation(0, 0, cyberCardNumber, thisCard.ToString(), Language.Fa, email, clientIP,
        //                                                    ModernTerminal.Internal);
        //                if (result.IsSuccess)
        //                    result.Message = thisCard;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetCyberCardSrcInfo Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cyberCardNumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("terminal", mTerminal);
        //                logger.LogError(ex, "GetCyberCardSrcInfo");
        //            }
        //            logger.LogInformation(string.Format("GetCyberCardSrcInfo function is finished cybercardNumber : {0} ,clientIP : {1}", cyberCardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult GetCyberCard(string cardNumber, string pin, string cvv2, int expYear, int expMonth, string name, ulong loadCard, decimal amount, string cyberCardPin, int lifeTime, IPG.Gateway.ModernBankingService.IssueCyberCardType issueCyber, string email, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult comissionResult, cardInformationResult, refundResult, cyberResult = new ActionResult(), transferToAccResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetCyberCard function is started cardNumber : {0}, clientIP : {1}, loadCard: {2}, ModernTerminal: {3}", cardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal));
        //                ClientAuth();

        //                if (mTerminal != ModernTerminal.Finix)
        //                {
        //                    var ccMaxAmount = Settings.CyberCardMaxAmount;
        //                    var ccMinAmount = Settings.CyberCardMinAmount;

        //                    if (amount > ccMaxAmount || amount <= 0 || amount < ccMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                }
        //                else
        //                {
        //                    var ccFinixMinAmount = Settings.FinixCyberCardMinAmount;

        //                    if (amount < 0 || amount < ccFinixMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat(), "FinixCyberCardMinAmount", ccFinixMinAmount);
        //                }

        //                comissionResult = GetCyberCardCommision(cardNumber, amount, CyberCardAction.Issue, clientIP, mTerminal);
        //                if (!comissionResult.IsSuccess) throw new LocalException("GetComission was not successfull", comissionResult.Message, MessageResult.InternalError);
        //                decimal comission = (decimal)comissionResult.ResultData;

        //                cardInformationResult = GetCardInformation(0, 0, Settings.cardNumber, cardNumber, Language.Fa, email, clientIP, ModernTerminal.Internal);
        //                if (!cardInformationResult.IsSuccess) throw new LocalException("GetCardInformation was not successful", cardInformationResult.Message, MessageResult.InternalError);

        //                if (amount > 0)
        //                    transferToAccResult = TransferToAccount(cardNumber, pin, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, ModernTerminal.Internal, clientIP);

        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess || mTerminal == ModernTerminal.Finix)
        //                {
        //                    invoiceUID = transferToAccResult.IsSuccess ? long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]) : CacheManagerInvoiceUID.Next();//GenerateInvoiceUID();Redis Change
        //                    string cardName = string.IsNullOrEmpty(name) ? cardInformationResult.ResultData.ToString() : name;

        //                    cyberResult = MBService.GetCyberCard(cardNumber, cardName, invoiceUID.ToString(), issueCyber, email, lifeTime, amount, cyberCardPin, (mTerminal == ModernTerminal.Finix) ? Settings.FinixCardGroupID : Settings.BankCardGroupID);


        //                    if (cyberResult.IsSuccess && cyberResult.ResultData != null)
        //                    {
        //                        logger.LogInformation("cyberResult.IsSuccess:true");

        //                        result.IsSuccess = true;
        //                        name = name + "#" + cardInformationResult.ResultData.ToString();

        //                        CyberCardObj card = (CyberCardObj)cyberResult.ResultData;
        //                        result.ResultData = card;
        //                        result.Message = cardInformationResult.ResultData.ToString();
        //                        GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = card.CardPAN,
        //                            Cvv2 = Cryptography.AesEncrypt(card.Cvv2.ToString()),
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate),
        //                            InvoiceUID = invoiceUID,
        //                            Email = email,
        //                            Name = name,
        //                            Comission = comission,
        //                            ActionDate = DateTime.Now,
        //                            IsSettle = (amount == 0),
        //                            Action = (int)CyberCardAction.Issue,
        //                            Data = mTerminal == ModernTerminal.Finix ? invoiceUID.ToString() : null,
        //                            Amount = amount,
        //                            IsPayma = false


        //                        };
        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("GetCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        logger.LogInformation("cyberResult.IsSuccess:false or cyberResult.ResultData is null");
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("GetCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            JobManager.AddToReverseTransactionJob(result.RefrenceNumber, Convert.ToDateTime(result.TransDate));
        //                        }

        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        logger.LogInformation(string.Format("GetCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetCyberCardNumber Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", lifeTime);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                logger.LogError(ex, "GetCyberCard");
        //                if (cyberResult.IsSuccess)
        //                {
        //                    try
        //                    {
        //                        cyberResult = MBService.CancelIssueCyberCard(invoiceUID.ToString(), Convert.ToDateTime(result.TransDate));
        //                        if (!cyberResult.IsSuccess) logger.LogError(string.Format("CancelIssueCyberCard was not successfull refNumber(invoiceUID) : {0} ,cardNumber : {1}", invoiceUID, cardNumber.ToCardNumDisplayFormat()));
        //                        if (transferToAccResult.IsSuccess)
        //                        {
        //                            refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                            if (!refundResult.IsSuccess)
        //                            {
        //                                logger.LogError(string.Format("GetCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                                JobManager.AddToReverseTransactionJob(transferToAccResult.RefrenceNumber, Convert.ToDateTime(transferToAccResult.TransDate));
        //                            }

        //                            result.RefrenceNumber = refundResult.RefrenceNumber;
        //                            result.SeqNumber = refundResult.SeqNumber;
        //                            result.TransDate = refundResult.TransDate;
        //                        }
        //                        result.IsSuccess = false;
        //                    }
        //                    catch (Exception exc)
        //                    {
        //                        exc.Data.Add("InvoiceUID", invoiceUID);
        //                        logger.LogError(exc, "GetCyberCard Function => Error in cancelIssueCyberCard or doRefund");
        //                    }
        //                }
        //            }
        //            logger.LogInformation(string.Format("GetCyberCardFunction is finished cardNumber : {0} ,clientIP : {1}", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult FinixGetCyberCard(string cardNumber, string pin, string cvv2, int expYear, int expMonth, string name, ulong loadCard, decimal amount, string cyberCardPin, int lifeTime, IPG.Gateway.ModernBankingService.IssueCyberCardType issueCyber, string email, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult comissionResult, cardInformationResult, refundResult, cyberResult = new ActionResult(), transferToAccResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetCyberCard function is started cardNumber : {0}, clientIP : {1}, loadCard: {2}, ModernTerminal: {3}", cardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal));
        //                ClientAuth();

        //                if (mTerminal != ModernTerminal.Finix)
        //                {
        //                    var ccMaxAmount = Settings.CyberCardMaxAmount;
        //                    var ccMinAmount = Settings.CyberCardMinAmount;

        //                    if (amount > ccMaxAmount || amount <= 0 || amount < ccMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                }
        //                else
        //                {
        //                    var ccFinixMinAmount = Settings.FinixCyberCardMinAmount;

        //                    if (amount < 0 || amount < ccFinixMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat(), "FinixCyberCardMinAmount", ccFinixMinAmount);
        //                }

        //                comissionResult = GetCyberCardCommision(cardNumber, amount, CyberCardAction.Issue, clientIP, mTerminal);
        //                if (!comissionResult.IsSuccess) throw new LocalException("GetComission was not successfull", comissionResult.Message, MessageResult.InternalError);
        //                decimal comission = (decimal)comissionResult.ResultData;

        //                cardInformationResult = GetCardInformation(0, 0, Settings.cardNumber, cardNumber, Language.Fa, email, clientIP, ModernTerminal.Internal);
        //                if (!cardInformationResult.IsSuccess) throw new LocalException("GetCardInformation was not successful", cardInformationResult.Message, MessageResult.InternalError);

        //                if (amount > 0)
        //                    transferToAccResult = TransferToAccount(cardNumber, pin, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, ModernTerminal.Internal, clientIP);

        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess || mTerminal == ModernTerminal.Finix)
        //                {
        //                    invoiceUID = transferToAccResult.IsSuccess ? long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]) : CacheManagerInvoiceUID.Next();//GenerateInvoiceUID();Redis Change
        //                    string cardName = string.IsNullOrEmpty(name) ? cardInformationResult.ResultData.ToString() : name;

        //                    cyberResult = MBService.GetCyberCard(cardNumber, cardName, invoiceUID.ToString(), issueCyber, email, lifeTime, amount, cyberCardPin, (mTerminal == ModernTerminal.Finix) ? Settings.FinixCardGroupID : Settings.BankCardGroupID);


        //                    if (cyberResult.IsSuccess && cyberResult.ResultData != null)
        //                    {
        //                        logger.LogInformation("cyberResult.IsSuccess:true");

        //                        result.IsSuccess = true;
        //                        name = name + "#" + cardInformationResult.ResultData.ToString();

        //                        CyberCardObj card = (CyberCardObj)cyberResult.ResultData;
        //                        result.ResultData = card;
        //                        result.Message = cardInformationResult.ResultData.ToString();
        //                        GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = card.CardPAN,
        //                            Cvv2 = Cryptography.AesEncrypt(card.Cvv2.ToString()),
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate),
        //                            InvoiceUID = invoiceUID,
        //                            Email = email,
        //                            Name = name,
        //                            Comission = comission,
        //                            ActionDate = DateTime.Now,
        //                            IsSettle = (amount == 0),
        //                            Action = (int)CyberCardAction.Issue,
        //                            Data = mTerminal == ModernTerminal.Finix ? invoiceUID.ToString() : null,
        //                            Amount = amount,
        //                            IsPayma = true
        //                        };
        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("GetCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        logger.LogInformation("cyberResult.IsSuccess:false or cyberResult.ResultData is null");
        //                        if (amount > 0)
        //                        {
        //                            refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                            if (!refundResult.IsSuccess) logger.LogError(string.Format("GetCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            result.IsSuccess = false;
        //                            result.RefrenceNumber = refundResult.RefrenceNumber;
        //                            result.SeqNumber = refundResult.SeqNumber;
        //                            result.TransDate = refundResult.TransDate;
        //                            result.Message = cyberResult.Message;
        //                        }
        //                        logger.LogInformation(string.Format("GetCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetCyberCardNumber Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", lifeTime);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                logger.LogError(ex, "GetCyberCard");
        //                if (cyberResult.IsSuccess)
        //                {
        //                    try
        //                    {
        //                        cyberResult = MBService.CancelIssueCyberCard(invoiceUID.ToString(), Convert.ToDateTime(result.TransDate));
        //                        if (!cyberResult.IsSuccess) logger.LogError(string.Format("CancelIssueCyberCard was not successfull refNumber(invoiceUID) : {0} ,cardNumber : {1}", invoiceUID, cardNumber.ToCardNumDisplayFormat()));
        //                        if (transferToAccResult.IsSuccess)
        //                        {
        //                            refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                            if (!refundResult.IsSuccess) logger.LogError(string.Format("GetCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            result.RefrenceNumber = refundResult.RefrenceNumber;
        //                            result.SeqNumber = refundResult.SeqNumber;
        //                            result.TransDate = refundResult.TransDate;
        //                        }
        //                        result.IsSuccess = false;
        //                    }
        //                    catch (Exception exc)
        //                    {
        //                        exc.Data.Add("InvoiceUID", invoiceUID);
        //                        logger.LogError(exc, "GetCyberCard Function => Error in cancelIssueCyberCard or doRefund");
        //                    }
        //                }
        //            }
        //            logger.LogInformation(string.Format("GetCyberCardFunction is finished cardNumber : {0} ,clientIP : {1}", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult ChargeCyberCard(string cyberCardNumber, string cardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, IPG.Gateway.ModernBankingService.IssueCyberCardType issueCyber, string email, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult comissionResult, refundResult, cyberResult = new ActionResult(), transferToAccResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            decimal comission = 0;
        //            try
        //            {
        //                logger.LogInformation(string.Format("ChargeCyberCard function is started,cyberCardNum:{0} cardNumber : {1} ,clientIP : {2}, loadCard: {3}, ModernTerminal: {4}", cyberCardNumber.ToCardNumDisplayFormat(), cardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                CyberCard cCard = db.CyberCards.Where(c => c.CardNumber == cyberCardNumber).FirstOrDefault();
        //                if (cCard == null) throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, "cardnumber", cyberCardNumber.ToCardNumDisplayFormat());

        //                comissionResult = GetCyberCardCommision(cardNumber, amount, CyberCardAction.Charge, clientIP, mTerminal);
        //                if (!comissionResult.IsSuccess) throw new LocalException("GetComission was not successfull", comissionResult.Message);
        //                comission = (decimal)comissionResult.ResultData;

        //                transferToAccResult = TransferToAccount(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, ModernTerminal.Internal, clientIP);
        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    invoiceUID = long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]);
        //                    cyberResult = MBService.ExtendCyberCard(cardNumber, invoiceUID.ToString(), issueCyber, cyberCardNumber, 0, amount);

        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        result.IsSuccess = true;
        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = cyberCardNumber,
        //                            InvoiceUID = invoiceUID,
        //                            Email = email,
        //                            Comission = comission,
        //                            ActionDate = DateTime.Now,
        //                            Cvv2 = cCard.Cvv2,
        //                            ExpDate = cCard.ExpDate,
        //                            Name = cCard.Name,
        //                            IsSettle = false,
        //                            Action = (int)CyberCardAction.Charge,
        //                            Amount = amount
        //                        };
        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("ChargeCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            JobManager.AddToReverseTransactionJob(result.RefrenceNumber, Convert.ToDateTime(result.TransDate));
        //                        }

        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ChargeCyberCard Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception accured during insertion of charge cyberCard record. plz insert it as soon as possible");
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess) logger.LogWarning(string.Format("ChargeCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Charge);
        //                ex.Data.SafeAdd("comission", comission);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", 0);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                logger.LogError(ex, "ChargeCyberCard");
        //            }
        //            logger.LogInformation(string.Format("ChargeCyberCard is finished cardNumber : {0} ,clientIP : {1}", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult ChargeCyberCardWithBillPayment(string cyberCardNumber, string srcCardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, ModernBankingService.IssueCyberCardType issueCyberType, string email, string clientIP, ModernTerminal mTerminal, decimal shetabCommision, decimal dotinCommision, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear)
        //        {
        //            ActionResult cyberResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            ShaparakService.ActionResult UdBillPaymentResult = new ShaparakService.ActionResult();
        //            ShaparakService.ActionResult refundResult = new ShaparakService.ActionResult();
        //            ActionResult reverseResult = new ActionResult();


        //            var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();

        //            long invoiceUID = 0;
        //            decimal cyberCommision = 0;
        //            decimal totalAmount = amount + shetabCommision + dotinCommision;
        //            decimal realAmountAndShetabCommision = amount + shetabCommision;
        //            string tranId = "";
        //            try
        //            {
        //                logger.LogInformation(string.Format("ChargeWallet function started,cyberCardNum:{0} cardNumber : {1} ,clientIP : {2}, loadCard: {3}, ModernTerminal: {4} , dotinCommision: {5}", cyberCardNumber.ToCardNumDisplayFormat(), srcCardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal, dotinCommision));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(srcCardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal))
        //                    throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                CyberCard cCard = db.CyberCards.FirstOrDefault(c => c.CardNumber == cyberCardNumber);
        //                if (cCard == null)
        //                    throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, "cardnumber", cyberCardNumber.ToCardNumDisplayFormat());

        //                string billId = Utility.GetBillId(Settings.CyberCardUDBillCompany, Settings.CyberCardUDBillKind);
        //                string paymentId = Utility.GetPaymentId(totalAmount.ToString(), billId);

        //                invoiceUID = CacheManagerInvoiceUID.Next();//enerateInvoiceUID();Redis Change
        //                tranId = CalculateFinixTranId(invoiceUID);
        //                logger.LogInformation(string.Format("try to call UndefinedBillPayment from PSP... . tranId:{0}", tranId));

        //                UdBillPaymentResult = shaparakPaymentService.UndefinedBillPayment(Settings.MerchandCode, Settings.TerminalCode, billId, paymentId, totalAmount, string.Empty, string.Empty, srcCardNumber, pin2, cvv2, expMonth, expYear, 0, string.Empty, string.Empty, clientIP, 0, (ShaparakService.ModernTerminal)mTerminal, tranId);

        //                result.TransDate = UdBillPaymentResult.TransDate;
        //                result.RefrenceNumber = UdBillPaymentResult.RefrenceNumber;
        //                result.SeqNumber = UdBillPaymentResult.SeqNumber;
        //                result.Message = UdBillPaymentResult.Message;
        //                result.Result = (MessageResult)UdBillPaymentResult.Result;

        //                logger.LogInformation(string.Format("Result received from PSP. TransDate:{0} ,RefrenceNumber:{1},SeqNumber:{2},Message:{3}", result.TransDate, result.RefrenceNumber, result.SeqNumber, result.Message));

        //                if (UdBillPaymentResult.IsSuccess)
        //                {
        //                    result.ResultData = invoiceUID;
        //                    cyberResult = MBService.ExtendCyberCard(srcCardNumber, invoiceUID.ToString(), issueCyberType, cyberCardNumber, 0, realAmountAndShetabCommision);

        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        result.IsSuccess = true;
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = shaparakPaymentService.ReverseTransactionsById(tranId);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("ChargeCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            result.ObjArray = new object[1];
        //                            result.ObjArray[0] = FinixTransferStatus.PaymentReverseFailed;
        //                        }

        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        result.Result = (MessageResult)refundResult.Result;
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ChargeWallet");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (UdBillPaymentResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception occured in ChargeWallet!");
        //                        reverseResult = ReverseWalletPaymentAndCharge(string.Empty, UdBillPaymentResult.RefrenceNumber, UdBillPaymentResult.TransDate, clientIP, realAmountAndShetabCommision, cyberCardNumber, cyberCardPin2, cyberCardCvv2, cyberCardExpireMonth, cyberCardExpireYear, email, mTerminal);
        //                        if (!reverseResult.IsSuccess)
        //                            logger.LogError(string.Format("ChargeWallet function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1},referenceNumber:{2},transactionDate:{3}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID, UdBillPaymentResult.RefrenceNumber, UdBillPaymentResult.TransDate));
        //                    }
        //                    else
        //                    {
        //                        refundResult = shaparakPaymentService.ReverseTransactionsById(tranId);
        //                        if (!refundResult.IsSuccess)
        //                            logger.LogError(string.Format("ChargeWallet function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1},referenceNumber:{2},transactionDate:{3}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID, UdBillPaymentResult.RefrenceNumber, UdBillPaymentResult.TransDate));
        //                    }
        //                }
        //                else
        //                {
        //                    logger.LogInformation("try to reverse transation by its tranId...");
        //                    var shaparakReverseResult = shaparakPaymentService.ReverseTransactionsById(tranId);

        //                    if (!shaparakReverseResult.IsSuccess)
        //                        logger.LogError(string.Format("shaparakReverseResult was not successful. TranId:{0}", tranId));
        //                }

        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", srcCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Charge);
        //                ex.Data.SafeAdd("comission", cyberCommision);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", 0);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                ex.Data.SafeAdd("dotinCommision", dotinCommision);
        //                logger.LogError(ex, "ChargeWallet");
        //            }
        //            logger.LogInformation(string.Format("ChargeWallet finished cardNumber : {0} ,clientIP : {1}", srcCardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult ChargeCyberCardWithThirdPartyPayment(ref string tranId, string cyberCardNumber, string srcCardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, ModernBankingService.IssueCyberCardType issueCyberType, string email, string clientIP, ModernTerminal mTerminal, decimal shetabCommision, decimal dotinCommision, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear)
        //        {
        //            ActionResult cyberResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            ShaparakService.ActionResult thirdPartyPaymentResult = new ShaparakService.ActionResult();
        //            ShaparakService.ActionResult refundResult = new ShaparakService.ActionResult();
        //            ActionResult reverseResult = new ActionResult();


        //            var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();

        //            long invoiceUID = 0;
        //            decimal cyberCommision = 0;
        //            decimal totalAmount = amount + shetabCommision + dotinCommision;
        //            decimal realAmountAndShetabCommision = amount + shetabCommision;
        //            //string tranId = "";

        //            try
        //            {
        //                logger.LogInformation(string.Format("ChargeWallet function started,cyberCardNum:{0} cardNumber : {1} ,clientIP : {2}, loadCard: {3}, ModernTerminal: {4} , dotinCommision: {5}", cyberCardNumber.ToCardNumDisplayFormat(), srcCardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal, dotinCommision));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(srcCardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal))
        //                    throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                CyberCard cCard = db.CyberCards.FirstOrDefault(c => c.CardNumber == cyberCardNumber);
        //                if (cCard == null)
        //                    throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, MessageResult.CardNumberNotFound, "cardnumber", cyberCardNumber.ToCardNumDisplayFormat());

        //                invoiceUID = CacheManagerInvoiceUID.Next();//GenerateInvoiceUID();Redis Change
        //                tranId = CalculateFinixTranId(invoiceUID);
        //                logger.LogInformation(string.Format("try to call ThirdPartyPayment from PSP... . tranId = {0}", tranId));

        //                thirdPartyPaymentResult = shaparakPaymentService.ThirdPartyPayment(Settings.MerchandCode, Settings.TerminalCode, srcCardNumber, pin2, cvv2, expMonth, expYear, totalAmount, Settings.CyberCardThirdPartyCompany, string.Empty, clientIP, 0, (ShaparakService.ModernTerminal)mTerminal, ShaparakService.UiLanguages.Fa, tranId, string.Empty, string.Empty, 0, 0);

        //                result.TransDate = thirdPartyPaymentResult.TransDate;
        //                result.RefrenceNumber = thirdPartyPaymentResult.RefrenceNumber;
        //                result.SeqNumber = thirdPartyPaymentResult.SeqNumber;
        //                result.Message = thirdPartyPaymentResult.Message;
        //                result.Result = (MessageResult)Enum.Parse(typeof(MessageResult), thirdPartyPaymentResult.Result.ToString());

        //                logger.LogInformation(string.Format("Result received from PSP. TransDate:{0} ,RefrenceNumber:{1},SeqNumber:{2},Message:{3}", result.TransDate, result.RefrenceNumber, result.SeqNumber, result.Message));

        //                if (thirdPartyPaymentResult.IsSuccess)
        //                {
        //                    result.ResultData = invoiceUID;
        //                    cyberResult = MBService.ExtendCyberCard(srcCardNumber, invoiceUID.ToString(), issueCyberType, cyberCardNumber, 0, realAmountAndShetabCommision);

        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        result.IsSuccess = true;
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = shaparakPaymentService.ReverseTransactionsById(tranId);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("ChargeCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            JobManager.AddToPspTransactionReverseJob(tranId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                            result.ObjArray = new object[1];
        //                            result.ObjArray[0] = FinixTransferStatus.PaymentReverseFailed;
        //                        }

        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        result.Result = MessageResult.InternalError;
        //                        logger.LogInformation(string.Format("ChargeCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                result.Result = ex.ResultCode;
        //                logger.LogWarning(ex, "ChargeWallet");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", srcCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Charge);
        //                ex.Data.SafeAdd("comission", cyberCommision);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", 0);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                ex.Data.SafeAdd("dotinCommision", dotinCommision);
        //                logger.LogError(ex, "ChargeWallet");

        //                if (thirdPartyPaymentResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception occured in ChargeWallet!");
        //                        reverseResult = ReverseWalletPaymentAndCharge(tranId, thirdPartyPaymentResult.RefrenceNumber, thirdPartyPaymentResult.TransDate, clientIP, realAmountAndShetabCommision, cyberCardNumber, cyberCardPin2, cyberCardCvv2, cyberCardExpireMonth, cyberCardExpireYear, email, mTerminal);
        //                        if (!reverseResult.IsSuccess)
        //                            logger.LogError(string.Format("ChargeWallet function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1},referenceNumber:{2},transactionDate:{3}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID, thirdPartyPaymentResult.RefrenceNumber, thirdPartyPaymentResult.TransDate));
        //                    }
        //                    else
        //                    {
        //                        try
        //                        {
        //                            refundResult = shaparakPaymentService.ReverseTransactionsById(tranId);
        //                            if (!refundResult.IsSuccess)
        //                            {
        //                                logger.LogError(string.Format("ChargeWallet function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1},referenceNumber:{2},transactionDate:{3}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID, thirdPartyPaymentResult.RefrenceNumber, thirdPartyPaymentResult.TransDate));
        //                                JobManager.AddToPspTransactionReverseJob(tranId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                            }
        //                        }
        //                        catch (Exception excep)
        //                        {
        //                            logger.LogError(excep, "reverse transaction by id");
        //                            JobManager.AddToPspTransactionReverseJob(tranId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                        }

        //                    }
        //                }
        //                else
        //                {
        //                    try
        //                    {
        //                        logger.LogInformation("try to reverse transation by its tranId...");
        //                        var shaparakReverseResult = shaparakPaymentService.ReverseTransactionsById(tranId);

        //                        if (!shaparakReverseResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("shaparakReverseResult was not successful. TranId:{0}", tranId));
        //                            JobManager.AddToPspTransactionReverseJob(tranId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                        }
        //                    }
        //                    catch (Exception exception)
        //                    {
        //                        logger.LogError(exception, "reverse transaction by id");
        //                        JobManager.AddToPspTransactionReverseJob(tranId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                    }

        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.Result = MessageResult.InternalError;
        //            }
        //            logger.LogInformation(string.Format("ChargeWallet finished cardNumber : {0} ,clientIP : {1}", srcCardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        private static string CalculateFinixTranId(long invoiceUID)
        //        {
        //            return Settings.FinixOrganization + "/" + invoiceUID + "/" + (GetSumOfDigits(Settings.FinixOrganization) + GetSumOfDigits(invoiceUID));
        //        }

        //        public static long GetSumOfDigits(long value)
        //        {
        //            long sum = 0;
        //            while (value != 0)
        //            {
        //                long rem;
        //                value = Math.DivRem(value, 10, out rem);
        //                sum += rem;
        //            }
        //            return sum;
        //        }

        //        public ActionResult ChargeCyberCardWithDoPayment(string cyberCardNumber, string srcCardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, ModernBankingService.IssueCyberCardType issueCyberType, string email, string clientIP, ModernTerminal mTerminal, decimal shetabCommision, decimal dotinCommision, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear)
        //        {
        //            ActionResult cyberResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            ShaparakService.ActionResult doPaymentResult = new ShaparakService.ActionResult();
        //            ShaparakService.ActionResult refundResult = new ShaparakService.ActionResult();
        //            ActionResult reverseResult = new ActionResult();


        //            var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();

        //            long invoiceUID = 0;
        //            decimal cyberCommision = 0;
        //            decimal totalAmount = amount + shetabCommision + dotinCommision;
        //            decimal realAmountAndShetabCommision = amount + shetabCommision;
        //            string tranId = "";
        //            bool verifyResult = false;
        //            try
        //            {
        //                logger.LogInformation(string.Format("ChargeWallet function started,cyberCardNum:{0} cardNumber : {1} ,clientIP : {2}, loadCard: {3}, ModernTerminal: {4} , dotinCommision: {5}", cyberCardNumber.ToCardNumDisplayFormat(), srcCardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal, dotinCommision));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(srcCardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal))
        //                    throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                CyberCard cCard = db.CyberCards.FirstOrDefault(c => c.CardNumber == cyberCardNumber);
        //                if (cCard == null)
        //                    throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, MessageResult.CardNumberNotFound, "cardnumber", cyberCardNumber.ToCardNumDisplayFormat());

        //                logger.LogInformation("try to call DoPayment from PSP...");

        //                doPaymentResult = shaparakPaymentService.DoWalletPayment(srcCardNumber, pin2, cvv2, expMonth, expYear, 0, totalAmount, (ShaparakService.ModernTerminal)mTerminal, clientIP);

        //                result.TransDate = doPaymentResult.TransDate;
        //                result.RefrenceNumber = doPaymentResult.RefrenceNumber;
        //                result.SeqNumber = doPaymentResult.SeqNumber;
        //                result.Message = doPaymentResult.Message;
        //                result.Result = (MessageResult)Enum.Parse(typeof(MessageResult), doPaymentResult.Result.ToString());

        //                logger.LogInformation(string.Format("Result received from PSP. TransDate:{0} ,RefrenceNumber:{1},SeqNumber:{2},Message:{3}", result.TransDate, result.RefrenceNumber, result.SeqNumber, result.Message));

        //                if (doPaymentResult.IsSuccess)
        //                {
        //                    invoiceUID = long.Parse(doPaymentResult.ResultData.ToSafeString().Split('#')[0]);
        //                    result.ResultData = invoiceUID;

        //                    cyberResult = MBService.ExtendCyberCard(srcCardNumber, invoiceUID.ToString(), issueCyberType, cyberCardNumber, 0, realAmountAndShetabCommision);

        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        verifyResult = VerifyFinixPayment(clientIP, invoiceUID);
        //                        if (verifyResult)
        //                        {
        //                            result.IsSuccess = true;
        //                            logger.LogInformation(string.Format("ChargeCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        }
        //                        else
        //                        {
        //                            JobManager.AddToDechargeCyberCardJob(realAmountAndShetabCommision, cyberCardNumber);
        //                            throw new LocalException("Verify finix payment was not successful!", MessageText.UNKNOWN_ERROR, MessageResult.InternalError);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        refundResult = shaparakPaymentService.ReversePaymentAction(invoiceUID, clientIP, (ShaparakService.ModernTerminal)mTerminal);
        //                        logger.LogInformation(string.Format("ReversePaymentAction result from Psp is:{0},message:{1}", reverseResult.IsSuccess, reverseResult.Message));
        //                        result.ObjArray = new object[1];
        //                        result.ObjArray[0] = FinixTransferStatus.Failed;
        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        result.Result = MessageResult.InternalError;

        //                        logger.LogInformation(string.Format("ChargeCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                result.Result = ex.ResultCode;
        //                logger.LogWarning(ex, "ChargeWallet");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", srcCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Charge);
        //                ex.Data.SafeAdd("comission", cyberCommision);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", 0);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                ex.Data.SafeAdd("dotinCommision", dotinCommision);
        //                logger.LogError(ex, "ChargeWallet");

        //                if (doPaymentResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception occured in ChargeWallet!");
        //                        reverseResult = ReverseWalletPaymentAndChargewithDopayment(clientIP, invoiceUID, realAmountAndShetabCommision, cyberCardNumber, cyberCardPin2, cyberCardCvv2, cyberCardExpireMonth, cyberCardExpireYear, email, mTerminal);
        //                        if (!reverseResult.IsSuccess)
        //                            logger.LogError(string.Format("ChargeWallet function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1},referenceNumber:{2},transactionDate:{3}", srcCardNumber.ToCardNumDisplayFormat(), invoiceUID, doPaymentResult.RefrenceNumber, doPaymentResult.TransDate));
        //                    }
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.Result = MessageResult.InternalError;

        //            }
        //            logger.LogInformation(string.Format("ChargeWallet finished cardNumber : {0} ,clientIP : {1}", srcCardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        private bool VerifyFinixPayment(string clientIP, long invoiceUID)
        //        {
        //            var result = false;

        //            logger.LogInformation("try to VerifyFinixPayment...");

        //            var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();
        //            var invoiceResult = shaparakPaymentService.GetInvoiceResult(invoiceUID, ShaparakService.ModernTerminal.Finix, 0);
        //            var resObj = Fanap.IPG.Common.CommonUtility.DeserializeObject<resultObj>(invoiceResult.Message.RefineResultObjXml());

        //            string timeStamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        //            string data = "#" + Settings.FinixMerchant + "#" + Settings.FinixTerminal + "#" + resObj.invoiceNumber + "#" + resObj.invoiceDate +
        //                          "#" + resObj.amount + "#" + timeStamp + "#";
        //            string sign = SignData(data, Settings.FinixKeyContainerName);

        //            if (invoiceResult.IsSuccess && resObj.result)
        //            {
        //                var verifyResult = shaparakPaymentService.VerifyPayment(resObj.invoiceNumber, resObj.invoiceDate,
        //                    (long)resObj.amount, Settings.FinixMerchant, Settings.FinixTerminal, timeStamp, sign, clientIP,
        //                    ShaparakService.ModernTerminal.Finix, 0);

        //                if (!verifyResult.IsSuccess)
        //                    logger.LogWarning(string.Format("Finix verify result was not successful.Message:{0}", verifyResult.Message));
        //                else
        //                {
        //                    logger.LogInformation("Finix verify result was successful.");
        //                    result = true;
        //                }
        //            }

        //            return result;
        //        }

        //        public void InsertChargeCyberCardRecordInDb(string cyberCardNumber, decimal realAmountAndShetabCommision, decimal dotinCommision, long invoiceUID, bool isPayma, MessageCode transkind, ModernTerminal mTerminal)
        //        {
        //            try
        //            {
        //                logger.LogInformation(string.Format("InsertChargeCyberCardRecordInDb function is started,cyberCardNum:{0} amount : {1} , ModernTerminal: {2} , dotinCommision: {3},transKind:{4}", cyberCardNumber.ToCardNumDisplayFormat(), realAmountAndShetabCommision, mTerminal, dotinCommision, transkind));
        //                ClientAuth();

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                //CyberCard cCard = db.CyberCards.FirstOrDefault(c => c.CardNumber == cyberCardNumber);

        //                var cCard = db.CyberCards.Where(c => c.CardNumber == cyberCardNumber).Select(e => new { Cvv2 = e.Cvv2, ExpDate = e.ExpDate, Name = e.Name }).FirstOrDefault();
        //                if (cCard == null) throw new LocalException("CyberCard does not exist", MessageText.CYBERCARD_NOT_FOUND, "cardnumber", cyberCardNumber.ToCardNumDisplayFormat());

        //                CyberCard cyberCard = new CyberCard
        //                {
        //                    CardNumber = cyberCardNumber,
        //                    InvoiceUID = invoiceUID,
        //                    Email = string.Empty,
        //                    Comission = 0,
        //                    ActionDate = DateTime.Now,
        //                    Cvv2 = cCard.Cvv2,
        //                    ExpDate = cCard.ExpDate,
        //                    Name = cCard.Name,
        //                    IsSettle = false,
        //                    Action = (int)CyberCardAction.Charge,
        //                    DotinCommision = dotinCommision,
        //                    Amount = realAmountAndShetabCommision,
        //                    IsPayma = isPayma,
        //                    PaymaTransKind = (int)transkind
        //                };
        //                db.CyberCards.InsertOnSubmit(cyberCard);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                ex.ResultMessage = ex.ResultMessage;
        //                logger.LogError(ex, "InsertChargeCyberCardRecordInDb");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Charge);
        //                ex.Data.SafeAdd("Amount", realAmountAndShetabCommision);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("dotinCommision", dotinCommision);
        //                logger.LogError(ex, "InsertChargeCyberCardRecordInDb");
        //            }
        //            logger.LogInformation(string.Format("insert cybercard is finished : {0}", cyberCardNumber.ToCardNumDisplayFormat()));
        //        }

        //        internal ActionResult ReverseWalletPaymentAndCharge(string transId, long omReferenceNumber, string omDateTime, string clientIP, decimal amountAndshetabCommission, string cyberCardNumber, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear, string email, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation(string.Format("Try to ReverseWalletPaymentAndCharge. omReferenceNumber:{0}, omTransactionDate:{1}", omReferenceNumber, omDateTime));
        //            var result = new ActionResult();
        //            FinixTransferStatus resultState = FinixTransferStatus.Failed;

        //            try
        //            {
        //                Payment pService = new Payment();
        //                var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();

        //                logger.LogInformation("try to call generalReverseWebMethod from psp");
        //                var refundResult = shaparakPaymentService.ReverseTransactionsById(transId);
        //                if (!refundResult.IsSuccess)
        //                {
        //                    logger.LogError(string.Format("FINIX EXCEPTION ReversePaymentAction was not successfull referenceNumber : {0}", omReferenceNumber));
        //                    JobManager.AddToPspTransactionReverseJob(transId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //                    resultState = FinixTransferStatus.PaymentReverseFailed;
        //                }
        //                logger.LogInformation("generalReverseWebMethod from psp was successfull");


        //                var deChargeResult = new ActionResult();
        //                int retryCount = 0;
        //                do
        //                {
        //                    //deChargeResult = DeChargeWallet(amountAndshetabCommission, cyberCardNumber, cyberCardPin2, cyberCardCvv2, cyberCardExpireMonth, cyberCardExpireYear, email, clientIP, Settings.DotinCommissionDepositNameShetabCard, mTerminal);
        //                    deChargeResult = MBSDeChargeWallet(amountAndshetabCommission, cyberCardNumber);
        //                    logger.LogInformation($"retryCount:{retryCount} and DechargeWallet result is:{deChargeResult.IsSuccess}");
        //                    retryCount++;
        //                } while (!deChargeResult.IsSuccess && retryCount <= 2);

        //                if (!deChargeResult.IsSuccess)
        //                {
        //                    logger.LogError("FINIX EXCEPTION DeChargeWallet was not successfull");
        //                    JobManager.AddToDechargeCyberCardJob(amountAndshetabCommission, cyberCardNumber);
        //                    switch (resultState)
        //                    {
        //                        case FinixTransferStatus.Failed:
        //                            resultState = FinixTransferStatus.WalletDechargeFailed;
        //                            break;

        //                        case FinixTransferStatus.PaymentReverseFailed:
        //                            resultState = FinixTransferStatus.WalletDechargeAndPayReverseFailed;
        //                            break;
        //                    }
        //                }

        //                if (refundResult.IsSuccess && deChargeResult.IsSuccess)
        //                    logger.LogInformation("Reverse payment and Decharge wallet were both successful");

        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                JobManager.AddToDechargeCyberCardJob(amountAndshetabCommission, cyberCardNumber);
        //                JobManager.AddToPspTransactionReverseJob(transId, MessageCode.ThirdPartyPayment, null, clientIP, (int)mTerminal);
        //            }

        //            logger.LogInformation("End of ReverseWalletPaymentAndCharge");
        //            result.ResultData = resultState;
        //            return result;
        //        }

        //        private static ActionResult DeChargeWallet(decimal amount, string cyberCardNumber, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear, string email, string clientIP, string desDepositName, ModernTerminal mTerminal)
        //        {
        //            var pService = new Payment();
        //            ActionResult transferResult = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation("Try to DeChargeWallet");
        //                ActionResult accInformationResult = pService.GetAccountInformation(cyberCardNumber, Settings.CyberDechargeDepositNumber, Language.Fa, email, clientIP, mTerminal);

        //                if (!accInformationResult.IsSuccess)
        //                    throw new LocalException("FINIX EXCEPTION GetAccountInformation in DeChargeWallet was not successfull", transferResult.Message);

        //                long authorizeRefrenceNum = accInformationResult.RefrenceNumber;
        //                Thread.Sleep(1001);
        //                transferResult = pService.TransferFromCardtoAccount(cyberCardNumber, cyberCardPin2, cyberCardCvv2, cyberCardExpireMonth, cyberCardExpireYear, Settings.CyberDechargeDepositNumber, "wallet decharge", "wallet decharge", amount, desDepositName, authorizeRefrenceNum, 0, 0, 0, clientIP, email, mTerminal);

        //                if (!transferResult.IsSuccess)
        //                    throw new LocalException("FINIX EXCEPTION TransferFromCardtoAccount was not successfull", transferResult.Message);
        //            }
        //            catch (LocalException ex)
        //            {
        //                ex.Data.SafeAdd("cyberCardNumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("email", email);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                transferResult.IsSuccess = false;
        //                transferResult.Message = ex.ResultMessage;
        //                logger.LogError(ex, "DeChargeWallet");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("cyberCardNumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("email", email);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                transferResult.IsSuccess = false;
        //                transferResult.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "FINIX EXCEPTION DeChargeWallet");
        //            }

        //            logger.LogInformation("End of DeChargeWallet");
        //            return transferResult;
        //        }

        //        private static ActionResult MBSDeChargeWallet(decimal amount, string cardNumber)
        //        {
        //            return MBService.RefundCyberCardByAmount(amount, cardNumber);
        //        }

        //        internal ActionResult ReverseWalletPaymentAndChargewithDopayment(string clientIP, long chargeWalleInvoiceUID, decimal amountAndshetabCommission, string cyberCardNumber, string cyberCardPin2, string cyberCardCvv2, int cyberCardExpireMonth, int cyberCardExpireYear, string email, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation("Try to ReverseWalletPaymentAndCharge");
        //            var result = new ActionResult();
        //            FinixTransferStatus resultState = FinixTransferStatus.Failed;

        //            try
        //            {
        //                var shaparakPaymentService = GWConnectionFactory.GetShaparakServiceCon();

        //                var refundResult = shaparakPaymentService.ReversePaymentAction(chargeWalleInvoiceUID.ToSafeLong(), clientIP, (ShaparakService.ModernTerminal)mTerminal);
        //                if (!refundResult.IsSuccess)
        //                {
        //                    logger.LogError(string.Format("FINIX EXCEPTION ReversePaymentAction was not successfull invoiceUID : {0}", chargeWalleInvoiceUID.ToSafeLong()));
        //                    JobManager.AddToPspTransactionReverseJob(null, MessageCode.EPayment, chargeWalleInvoiceUID.ToSafeLong(), clientIP, (int)mTerminal);
        //                    resultState = FinixTransferStatus.PaymentReverseFailed;
        //                }

        //                var deChargeResult = new ActionResult();
        //                int retryCount = 0;
        //                do
        //                {
        //                    deChargeResult = MBSDeChargeWallet(amountAndshetabCommission, cyberCardNumber);
        //                    logger.LogInformation($"retryCount:{retryCount} and DechargeWallet result is:{deChargeResult.IsSuccess}");
        //                    retryCount++;
        //                } while (!deChargeResult.IsSuccess && retryCount <= 2);

        //                if (!deChargeResult.IsSuccess)
        //                {
        //                    logger.LogError("FINIX EXCEPTION DeChargeWallet was not successfull");
        //                    JobManager.AddToDechargeCyberCardJob(amountAndshetabCommission, cyberCardNumber);
        //                    switch (resultState)
        //                    {
        //                        case FinixTransferStatus.Failed:
        //                            resultState = FinixTransferStatus.WalletDechargeFailed;
        //                            break;

        //                        case FinixTransferStatus.PaymentReverseFailed:
        //                            resultState = FinixTransferStatus.WalletDechargeAndPayReverseFailed;
        //                            break;
        //                    }
        //                }

        //                if (refundResult.IsSuccess && deChargeResult.IsSuccess)
        //                    logger.LogInformation("Reverse payment and Decharge wallet were both successful");

        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                JobManager.AddToPspTransactionReverseJob(null, MessageCode.EPayment, chargeWalleInvoiceUID.ToSafeLong(), clientIP, (int)mTerminal);
        //                JobManager.AddToDechargeCyberCardJob(amountAndshetabCommission, cyberCardNumber);
        //            }

        //            logger.LogInformation("End of ReverseWalletPaymentAndCharge");
        //            result.ResultData = resultState;
        //            return result;
        //        }

        //        private static void ClientAuth(string transactionId = "")
        //        {
        //            StackTrace stackTrace = new StackTrace();           // get call stack
        //            StackFrame[] stackFrames = stackTrace.GetFrames();  // get method calls (frames)

        //            if (stackFrames != null)
        //            {
        //                StackFrame callingFrame = stackFrames[1];
        //                var method = callingFrame.GetMethod();
        //                HttpRequest request = (HttpContext.Current != null) ? HttpContext.Current.Request : null;
        //                if (!Utility.ClientAuthenticate(method.Name, request, null, ExtractOrgCode(transactionId)))
        //                    throw new LocalException("Not allowed operation", MessageText.NOT_ALLOWED_OPERATION, Messages.NotAllowedOperation, "methodName", method.Name);
        //            }
        //        }

        //        public ActionResult ExtendCyberCard(string cyberCardNumber, string cardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, int lifeTime, IPG.Gateway.ModernBankingService.IssueCyberCardType issueCyber, string email, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult refundResult, cyberResult = new ActionResult(), transferToAccResult = new ActionResult(), comissionResult;
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            decimal comission = 0;
        //            CyberCardObj card = null;
        //            try
        //            {
        //                logger.LogInformation(string.Format("ExtendCyberCard function is started cardNumber : {0}, clientIP : {1}, loadCard: {2}, ModernTerminal: {3}", cardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);


        //                if (mTerminal != ModernTerminal.Finix)
        //                {
        //                    if (amount > Settings.CyberCardMaxAmount || amount <= 0 || amount < Settings.CyberCardMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                }
        //                else
        //                {
        //                    var ccFinixMinAmount = Settings.FinixCyberCardMinAmount;

        //                    if (amount < 0 || amount < ccFinixMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat(), "FinixCyberCardMinAmount", ccFinixMinAmount);
        //                }
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                //var thisCard = (from trans in db.Transactions
        //                //                join cyber in db.CyberCards
        //                //                    on trans.InvoiceUID equals cyber.InvoiceUID
        //                //                where trans.CardNumber == cardNumber
        //                //                && cyber.CardNumber == cyberCardNumber
        //                //                && cyber.Action == (int)CyberCardAction.Issue
        //                //                orderby trans.TransactionDate descending
        //                //                select cyber).FirstOrDefault();

        //                var thisCard = (from cyber in db.CyberCards
        //                                where cyber.CardNumber == cyberCardNumber
        //                                && cyber.Action == (int)CyberCardAction.Issue
        //                                select cyber).FirstOrDefault();

        //                if (thisCard == null)
        //                {
        //                    throw new LocalException("CyberCardnumber not found", MessageText.CYBERCARD_NOT_FOUND, "cardNumber", cardNumber.ToCardNumDisplayFormat(), "cyberCardNumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                }

        //                //if (thisCard == null)
        //                //    thisCard = (from trans in db.ArcTransactions
        //                //                join cyber in db.CyberCards
        //                //                    on trans.InvoiceUID equals cyber.InvoiceUID
        //                //                where trans.CardNumber == cardNumber
        //                //                && cyber.CardNumber == cyberCardNumber
        //                //                && cyber.Action == (int)CyberCardAction.Issue
        //                //                orderby trans.TransactionDate descending
        //                //                select cyber).FirstOrDefault();

        //                //if (thisCard == null) throw new LocalException("CyberCardnumber with this srcCardNumber(srcIdentifier) not found", MessageText.CCARD_WITH_SRCIDENTIFIER_NOT_FOUND, "cardNumber", cardNumber, "cyberCardNumber", cyberCardNumber);

        //                comissionResult = GetCyberCardCommision(cardNumber, amount, CyberCardAction.Extend, clientIP, mTerminal);
        //                if (!comissionResult.IsSuccess) throw new LocalException("GetComission was not successfull", comissionResult.Message);
        //                comission = (decimal)comissionResult.ResultData;

        //                if (amount > 0)
        //                    transferToAccResult = TransferToAccount(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, ModernTerminal.Internal, clientIP);

        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    invoiceUID = transferToAccResult.IsSuccess ? long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]) : CacheManagerInvoiceUID.Next(); //GenerateInvoiceUID();Redis Change
        //                    cyberResult = MBService.ExtendCyberCard(cardNumber, invoiceUID.ToString(), issueCyber, cyberCardNumber, lifeTime, amount);

        //                    if (cyberResult.IsSuccess && cyberResult.ResultData != null)
        //                    {
        //                        result.IsSuccess = true;
        //                        card = (CyberCardObj)cyberResult.ResultData;
        //                        result.ResultData = card;
        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = card.CardPAN,
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate),
        //                            Cvv2 = thisCard.Cvv2,
        //                            InvoiceUID = invoiceUID,
        //                            Email = email,
        //                            Name = thisCard.Name,
        //                            Comission = comission,
        //                            ActionDate = DateTime.Now,
        //                            IsSettle = (amount == 0),
        //                            Action = (int)CyberCardAction.Extend,
        //                            Amount = amount,
        //                            IsPayma = false
        //                        };
        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("ExtendCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("ExtendCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            JobManager.AddToReverseTransactionJob(result.RefrenceNumber, Convert.ToDateTime(result.TransDate));
        //                        }

        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        logger.LogInformation(string.Format("ExtendCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ExtendCyberCard Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception accured during insertion of extend cyberCard record. plz insert it as soon as possible");
        //                        ex.Data.SafeAdd("EncryptedCyberCardExpDate", Cryptography.AesEncrypt(card.ExpDate));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess)
        //                        {
        //                            logger.LogError(string.Format("ExtendCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                            JobManager.AddToReverseTransactionJob(result.RefrenceNumber, Convert.ToDateTime(result.TransDate));
        //                        }
        //                    }
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Extend);
        //                ex.Data.SafeAdd("comission", comission);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", lifeTime);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                logger.LogError(ex, "ExtendCyberCard");
        //            }
        //            logger.LogInformation(string.Format("ExtendCyberCard is finished cardNumber : {0} ,clientIP : {1}", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult FinixExtendCyberCard(string cyberCardNumber, string cardNumber, string pin2, string cvv2, int expYear, int expMonth, ulong loadCard, decimal amount, int lifeTime, IPG.Gateway.ModernBankingService.IssueCyberCardType issueCyber, string email, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult refundResult, cyberResult = new ActionResult(), transferToAccResult = new ActionResult(), comissionResult;
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            decimal comission = 0;
        //            CyberCardObj card = null;
        //            try
        //            {
        //                logger.LogInformation(string.Format("ExtendCyberCard function is started cardNumber : {0}, clientIP : {1}, loadCard: {2}, ModernTerminal: {3}", cardNumber.ToCardNumDisplayFormat(), clientIP, loadCard, mTerminal));
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, true, amount, mTerminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION);


        //                if (mTerminal != ModernTerminal.Finix)
        //                {
        //                    if (amount > Settings.CyberCardMaxAmount || amount <= 0 || amount < Settings.CyberCardMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                }
        //                else
        //                {
        //                    var ccFinixMinAmount = Settings.FinixCyberCardMinAmount;

        //                    if (amount < 0 || amount < ccFinixMinAmount)
        //                        throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, MessageResult.ErrorTransactionInvalid, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat(), "FinixCyberCardMinAmount", ccFinixMinAmount);
        //                }
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                //var thisCard = (from trans in db.Transactions
        //                //                join cyber in db.CyberCards
        //                //                    on trans.InvoiceUID equals cyber.InvoiceUID
        //                //                where trans.CardNumber == cardNumber
        //                //                && cyber.CardNumber == cyberCardNumber
        //                //                && cyber.Action == (int)CyberCardAction.Issue
        //                //                orderby trans.TransactionDate descending
        //                //                select cyber).FirstOrDefault();

        //                var thisCard = (from cyber in db.CyberCards
        //                                where cyber.CardNumber == cyberCardNumber
        //                                && cyber.Action == (int)CyberCardAction.Issue
        //                                select cyber).FirstOrDefault();

        //                if (thisCard == null)
        //                {
        //                    throw new LocalException("CyberCardnumber not found", MessageText.CYBERCARD_NOT_FOUND, "cardNumber", cardNumber.ToCardNumDisplayFormat(), "cyberCardNumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                }

        //                //if (thisCard == null)
        //                //    thisCard = (from trans in db.ArcTransactions
        //                //                join cyber in db.CyberCards
        //                //                    on trans.InvoiceUID equals cyber.InvoiceUID
        //                //                where trans.CardNumber == cardNumber
        //                //                && cyber.CardNumber == cyberCardNumber
        //                //                && cyber.Action == (int)CyberCardAction.Issue
        //                //                orderby trans.TransactionDate descending
        //                //                select cyber).FirstOrDefault();

        //                //if (thisCard == null) throw new LocalException("CyberCardnumber with this srcCardNumber(srcIdentifier) not found", MessageText.CCARD_WITH_SRCIDENTIFIER_NOT_FOUND, "cardNumber", cardNumber, "cyberCardNumber", cyberCardNumber);

        //                comissionResult = GetCyberCardCommision(cardNumber, amount, CyberCardAction.Extend, clientIP, mTerminal);
        //                if (!comissionResult.IsSuccess) throw new LocalException("GetComission was not successfull", comissionResult.Message);
        //                comission = (decimal)comissionResult.ResultData;

        //                if (amount > 0)
        //                    transferToAccResult = TransferToAccount(cardNumber, pin2, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, ModernTerminal.Internal, clientIP);

        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    invoiceUID = transferToAccResult.IsSuccess ? long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]) : CacheManagerInvoiceUID.Next();//GenerateInvoiceUID();Redis Change
        //                    cyberResult = MBService.ExtendCyberCard(cardNumber, invoiceUID.ToString(), issueCyber, cyberCardNumber, lifeTime, amount);

        //                    if (cyberResult.IsSuccess && cyberResult.ResultData != null)
        //                    {
        //                        result.IsSuccess = true;
        //                        card = (CyberCardObj)cyberResult.ResultData;
        //                        result.ResultData = card;
        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = card.CardPAN,
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate),
        //                            Cvv2 = thisCard.Cvv2,
        //                            InvoiceUID = invoiceUID,
        //                            Email = email,
        //                            Name = thisCard.Name,
        //                            Comission = comission,
        //                            ActionDate = DateTime.Now,
        //                            IsSettle = (amount == 0),
        //                            Action = (int)CyberCardAction.Extend,
        //                            Amount = amount,
        //                            IsPayma = true
        //                        };
        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("ExtendCyberCard finished successfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess) logger.LogError(string.Format("ExtendCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                        logger.LogInformation(string.Format("ExtendCyberCard finished unsuccessfully CardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ExtendCyberCard Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    if (cyberResult.IsSuccess)
        //                    {
        //                        logger.LogError("ATTENTION:An exception accured during insertion of extend cyberCard record. plz insert it as soon as possible");
        //                        ex.Data.SafeAdd("EncryptedCyberCardExpDate", Cryptography.AesEncrypt(card.ExpDate));
        //                    }
        //                    else
        //                    {
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, ModernTerminal.Internal);
        //                        if (!refundResult.IsSuccess) logger.LogError(string.Format("ExtendCyberCard function => DoRefund was not successfull cardNumber : {0} ,invoiceUID : {1}", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                    }
        //                }
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("cybercardnumber", cyberCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("action", CyberCardAction.Extend);
        //                ex.Data.SafeAdd("comission", comission);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", lifeTime);
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ActionDate", DateTime.Now);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                ex.Data.SafeAdd("Email", email);
        //                logger.LogError(ex, "ExtendCyberCard");
        //            }
        //            logger.LogInformation(string.Format("ExtendCyberCard is finished cardNumber : {0} ,clientIP : {1}", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            return result;
        //        }

        //        public ActionResult ChargeCyberCardEWallet(string mobileNumber, string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, decimal amount, ulong loadCard, ModernTerminal mTerminal, string clientIP)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("Try to chargeCyberCard with {0} mobileNumber from {1} cardNumber with request of {2} clientIP", mobileNumber, cardnumber.ToCardNumDisplayFormat(), clientIP, clientIP));
        //            try
        //            {
        //                ClientAuth();

        //                mTerminal = ModernTerminal.Internal;
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var cyberCard = (from cyber in db.CyberCards
        //                                 where cyber.Mobile == mobileNumber
        //                                 select new { cyber.CardNumber }).FirstOrDefault();

        //                if (cyberCard == null) throw new LocalException("card with this mobileNumber does not exist in db", MessageText.MOBILENUMBER_NOT_FOUND, "mobilenuber", mobileNumber);
        //                result = GetCardInformation(0, 0, cardnumber, cyberCard.CardNumber, Language.Fa, "", clientIP, mTerminal);
        //                if (!result.IsSuccess) throw new LocalException("getCardInformation result was not successfull", result.Message, "cardNumber", cardnumber.ToCardNumDisplayFormat(), "desCardNumber", cyberCard.CardNumber.ToCardNumDisplayFormat());
        //                result = TransferToCard(0, 0, cardnumber, pin2, cvv2, expireMonth, expireYear, cyberCard.CardNumber, amount, result.RefrenceNumber, "", clientIP, loadCard, result.ResultData.ToString(), "", "", mTerminal, string.Empty);
        //                logger.LogInformation("ChargeCyberCard with " + mobileNumber + " mobile was successfull");
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "ChargeCyberCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                ex.Data.SafeAdd("srcCard", cardnumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("mTerminal", mTerminal);
        //                logger.LogError(ex, "ChargeCyberCard");
        //            }
        //            logger.LogInformation("ChargeCyberCard function for " + mobileNumber + " mobileNumber is finished");
        //            return result;
        //        }

        //        public ActionResult GetCyberCardByMobile(string mobileNumber, string clientIP, ModernTerminal mTerminal)
        //        {
        //            logger.LogInformation(string.Format("GetCyberCardnumber for {0} mobile with request of {1} clientIP is started", mobileNumber, clientIP));
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var cyberCard = (from cyber in db.CyberCards
        //                                 where cyber.Mobile == mobileNumber
        //                                 select new { cyber.CardNumber }).FirstOrDefault();

        //                if (cyberCard == null) throw new LocalException("card with this mobileNumber does not exist in db", MessageText.MOBILENUMBER_NOT_FOUND, "mobilenuber", mobileNumber);
        //                result.ResultData = cyberCard.CardNumber;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetCyberCardnumber");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                ex.Data.SafeAdd("mTerminal", mTerminal);
        //                logger.LogError(ex, "GetCyberCardnumber");
        //            }
        //            logger.LogInformation(string.Format("GetCyberCardnumber for {0} mobile is finished", mobileNumber));
        //            return result;
        //        }

        //        public ActionResult IssueCyberCardEWallet(string mobileNumber, string cardNumber, string pin, string cvv2, int expYear, int expMonth, string name, ulong loadCard, decimal amount, decimal comission, string data, string clientIP, ModernTerminal mTerminal)
        //        {
        //            ActionResult transferToAccResult, refundResult, cyberResult = new ActionResult();
        //            ActionResult result = new ActionResult();
        //            long invoiceUID = 0;
        //            int lifeTime = 0;
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetCyberCard function for {0} mobile with request of {1} cardNumber and {2} clientIP is started", mobileNumber, cardNumber.ToCardNumDisplayFormat(), clientIP));
        //                ClientAuth();

        //                if (amount > Settings.CyberCardMaxAmount || amount <= 0 || amount < Settings.CyberCardMinAmount) throw new LocalException("CyberCardAmount is not valid", MessageText.INVALID_CYBERCARD_AMOUNT, "Amount", amount, "CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                lifeTime = Settings.CyberCardLifeTime;

        //                transferToAccResult = TransferToAccount(cardNumber, pin, cvv2, expMonth, expYear, loadCard, PayForOperation.GetCyberCard, amount, comission, mTerminal, clientIP);
        //                result.TransDate = transferToAccResult.TransDate;
        //                result.RefrenceNumber = transferToAccResult.RefrenceNumber;
        //                result.SeqNumber = transferToAccResult.SeqNumber;
        //                result.Message = transferToAccResult.Message;

        //                if (transferToAccResult.IsSuccess)
        //                {
        //                    logger.LogInformation(string.Format("DoPayment for {0} cardNumber was successfull", cardNumber.ToCardNumDisplayFormat()));
        //                    invoiceUID = long.Parse(transferToAccResult.ResultData.ToString().Split('#')[0]);

        //                    int minPin2Length = Settings.MinPin2Length;
        //                    string cyberCardPin = Utility.GenerateCode("0123456789", minPin2Length);

        //                    cyberResult = MBService.GetCyberCard(cardNumber, name, invoiceUID.ToString(), ModernBankingService.IssueCyberCardType.Card, mobileNumber, lifeTime, amount, cyberCardPin, (mTerminal == ModernTerminal.Finix) ? Settings.FinixCardGroupID : Settings.BankCardGroupID);
        //                    if (cyberResult.IsSuccess && cyberResult.ResultData != null)
        //                    {
        //                        result.IsSuccess = true;
        //                        GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                        USSDUser ussdUser = db.USSDUsers.Where(user => user.Mobile == mobileNumber).FirstOrDefault();

        //                        CyberCardObj card = (CyberCardObj)cyberResult.ResultData;
        //                        result.ResultData = card;

        //                        CyberCard cyberCard = new CyberCard
        //                        {
        //                            CardNumber = card.CardPAN,
        //                            Cvv2 = Cryptography.AesEncrypt(card.Cvv2.ToString()),
        //                            ExpDate = Cryptography.AesEncrypt(card.ExpDate),
        //                            InvoiceUID = invoiceUID,
        //                            Email = mobileNumber,
        //                            Name = name,
        //                            Comission = comission,
        //                            Mobile = mobileNumber,
        //                            Data = data,
        //                            IsSettle = false,
        //                            ActionDate = DateTime.Now,
        //                            //Pinblock = card.PinBlock,
        //                            // Pin2 = Cryptography.AesEncrypt(cyberCardPin),
        //                            IsActive = true
        //                        };
        //                        if (ussdUser == null)
        //                        {
        //                            USSDUser newUSSDUser = new USSDUser
        //                            {
        //                                Mobile = mobileNumber,
        //                                UserName = "EWallet",
        //                                HaveEWallet = true,
        //                                RegisterDate = DateTime.Now,
        //                                State = (int)MPaymentUserSate.Active,
        //                                Language = (int)Language.En
        //                            };
        //                            db.USSDUsers.InsertOnSubmit(newUSSDUser);
        //                        }
        //                        else if (ussdUser.UserName == "NoReg")
        //                        {
        //                            ussdUser.UserName = "EWallet";
        //                            ussdUser.HaveEWallet = true;
        //                        }
        //                        else
        //                            ussdUser.HaveEWallet = true;

        //                        db.CyberCards.InsertOnSubmit(cyberCard);
        //                        db.SubmitChanges();
        //                        logger.LogInformation(string.Format("GetCyberCard for {0} mobileNumber successfully finished,cyberCardnumber is {1}", mobileNumber, card.CardPAN.ToCardNumDisplayFormat()));
        //                    }
        //                    else
        //                    {
        //                        logger.LogInformation(string.Format("GetCyberCard for {0} mobileNumber was not successfull", mobileNumber));
        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, mTerminal);
        //                        if (!refundResult.IsSuccess)
        //                            logger.LogWarning(string.Format("GetCyberCard function => DoRefund  for {0} cardNumber and {1} invoiceUID was not successfull", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                        result.Message = cyberResult.Message;
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetCyberCardNumber Function");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("CardNumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("SecureKey", loadCard);
        //                ex.Data.SafeAdd("ModernTerminal", mTerminal);
        //                ex.Data.SafeAdd("Amount", amount);
        //                ex.Data.SafeAdd("lifeTime", lifeTime);
        //                ex.Data.SafeAdd("ClientIP", clientIP);
        //                ex.Data.SafeAdd("InvoiceUID", invoiceUID);
        //                logger.LogError(ex, "Get CyberCard");
        //                if (cyberResult.IsSuccess)
        //                {
        //                    try
        //                    {
        //                        cyberResult = MBService.CancelIssueCyberCard(invoiceUID.ToString(), Convert.ToDateTime(result.TransDate));
        //                        if (!cyberResult.IsSuccess)
        //                            logger.LogWarning(string.Format("CancelIssueCyberCard for {0} refNumber(invoiceUID) and {1} cardNumber was not successfull;", invoiceUID, cardNumber.ToCardNumDisplayFormat()));

        //                        refundResult = ReversePaymentAction(invoiceUID, clientIP, mTerminal);
        //                        if (!refundResult.IsSuccess)
        //                            logger.LogWarning(string.Format("GetCyberCard function => DoRefund function for {0} cardNumber and {1} invoiceUID was not successfull", cardNumber.ToCardNumDisplayFormat(), invoiceUID));
        //                        result.IsSuccess = false;
        //                        result.RefrenceNumber = refundResult.RefrenceNumber;
        //                        result.SeqNumber = refundResult.SeqNumber;
        //                        result.TransDate = refundResult.TransDate;
        //                    }
        //                    catch (Exception exc)
        //                    {
        //                        exc.Data.Add("InvoiceUID", invoiceUID);
        //                        logger.LogError(exc, "GetCyberCard Function =>Error in cancelIssueCyberCard or doRefund");
        //                    }
        //                }
        //            }
        //            logger.LogInformation(string.Format("GetCyberCardFunction for {0} mobile with request of {1} clientIP is finished", mobileNumber, clientIP));
        //            return result;
        //        }

        //        public ActionResult CyberCardSettlement(DateTime dueTime, bool doSettlement)
        //        {
        //            logger.LogInformation(string.Format("Try to CyberCardSettlement from dueTime: {0}  to Now and doSettlement: {1}.", dueTime, doSettlement));
        //            var threadName = Debuging.JobReqId;
        //            ActionResult result = new ActionResult();
        //            DataSet dataSet = new DataSet();
        //            DataTable dt = new DataTable();
        //            dt.Columns.Add("AllAmount", typeof(decimal));
        //            dt.Columns.Add("AllComission", typeof(decimal));
        //            dt.Columns.Add("Count", typeof(int));
        //            try
        //            {
        //                ClientAuth();
        //                int merchantID = Settings.MerchandCode;
        //                int terminalID = Settings.TerminalCode;
        //                decimal allAmount = 0, allComission = 0, realAmount, comission;
        //                int count = 0;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var cybercards = (from cCards in db.CyberCards
        //                                  join invoice in db.Invoices on cCards.InvoiceUID equals invoice.InvoiceUID
        //                                  where (cCards.ActionDate < dueTime && !cCards.IsPayma && cCards.IsSettle == false)
        //                                  select new { cCards, invoice });

        //                foreach (var card in cybercards)
        //                {
        //                    if (!string.IsNullOrEmpty(threadName))
        //                        Debuging.JobReqId = $@"{threadName}_{count}";

        //                    count++;
        //                    comission = card.cCards.Comission;
        //                    realAmount = card.invoice.Amount - comission;
        //                    if (realAmount > 0)
        //                    {
        //                        allAmount += realAmount;
        //                        allComission += comission;
        //                        if (doSettlement)
        //                            card.cCards.IsSettle = true;
        //                        logger.LogInformation(string.Format("Added amounts of CyberCardNumber: {0},ActionDate: {1},InvoiceUID: {2},commision: {3},realAmount: {4},allCommision: {5}, allAmount: {6}", card.cCards.CardNumber.ToCardNumDisplayFormat(), card.cCards.ActionDate, card.cCards.InvoiceUID, comission, realAmount, allComission, allAmount));
        //                    }
        //                    else
        //                        logger.LogWarning(string.Format("Cannot set doSettlement Why??? comission >= realAmount(CyberCard.Invoice.Amount)  CyberCardNumber: {0},IssuDate: {1},InvoiceUID: {2},commision: {3},realAmount: {4}", card.cCards.CardNumber.ToCardNumDisplayFormat(), card.cCards.ActionDate, card.cCards.InvoiceUID, comission, realAmount));
        //                }
        //                if (allAmount > 0)
        //                {
        //                    if (doSettlement)
        //                    {
        //                        Terminal thisTerm = db.Terminals.Where(term => term.TermID == terminalID && term.MerchID == merchantID).FirstOrDefault();
        //                        if (thisTerm == null) throw new LocalException("merchant does not exist in db", MessageText.MERCHANT_DOSE_NOT_EXISTS, "merchantID", merchantID);
        //                        //s type of account or deposite find from format of the config string
        //                        ModernService.DocumentItem[] documentItems = new ModernService.DocumentItem[3];
        //                        documentItems[0] = new ModernService.DocumentItem { Amount = (allComission + allAmount), Comment = " کارتهای خریداری شده تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = true, Number = thisTerm.DepositNumber, Type = ModernService.DocumentItemType.Deposit };
        //                        documentItems[1] = new ModernService.DocumentItem { Amount = allAmount, Comment = " اصل مبالغ کارتهای مجازی تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = false, Number = Settings.CCRealAmountAccount, Type = GetDocumentType(Settings.CCRealAmountAccount) };
        //                        documentItems[2] = new ModernService.DocumentItem { Amount = allComission, Comment = " کارمزد کارتهای مجازی خریداری شده تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = false, Number = Settings.CCComissionAccount, Type = GetDocumentType(Settings.CCComissionAccount) };

        //                        ActionResult mbServiceResult = MBService.IssueDocument("تصفیه کارتهای مجازی", documentItems);
        //                        if (mbServiceResult.IsSuccess)
        //                        {
        //                            try
        //                            {
        //                                db.SubmitChanges();
        //                                result.IsSuccess = true;
        //                                result.Result = MessageResult.Success;
        //                                logger.LogInformation("cyberCard settlment ws successfull");
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                result.IsSuccess = false;
        //                                result.Message = MessageText.UNKNOWN_ERROR;
        //                                foreach (var cyber in cybercards)
        //                                {
        //                                    ex.Data.SafeAdd("SettelmentFailedList", string.Format("CyberCardNumber : {0},IssueDate: {1},InvoiceUID: {2},commision : {3},isSettle: {4}", cyber.cCards.CardNumber.ToCardNumDisplayFormat(), cyber.cCards.ActionDate, cyber.cCards.InvoiceUID, cyber.cCards.Comission, cyber.cCards.IsSettle));
        //                                }
        //                                logger.LogError(ex, "Why??? CyberCardSettlement => db.SubmitChanges cannot update IsSettle for CyberCards.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            result.Message = mbServiceResult.Message;
        //                            result.IsSuccess = false;
        //                            logger.LogWarning(string.Format("CyberCardSettlement was not Successful MBSResult: {0}, dueTime: {1}, to Now", mbServiceResult.Message, dueTime));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        result.IsSuccess = true;
        //                        result.Result = MessageResult.Success;
        //                    }
        //                    DataRow dr = dt.NewRow();
        //                    dr["AllAmount"] = allAmount;
        //                    dr["AllComission"] = allComission;
        //                    dr["Count"] = count;
        //                    logger.LogInformation(string.Format("CyberCardSettlment report: AllAmount: {0}, AllComission: {1}, count: {2} ", allAmount, allComission, count));
        //                    dt.Rows.Add(dr);
        //                    dataSet.Tables.Add(dt);
        //                    result.ResultLists = dataSet;
        //                }
        //                else
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = MessageText.NO_SEARCH_RESULT;
        //                    result.Result = MessageResult.RecordNotFound;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "CyberCardSettlement");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("dueTime", dueTime);
        //                ex.Data.SafeAdd("doSettlement", doSettlement);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "CyberCardSettlement");
        //            }
        //            logger.LogInformation(string.Format("CyberCardSettlement finished dueTime: {0} to Now and doSettlement: {1}", dueTime, doSettlement));
        //            return result;
        //        }

        //        public ActionResult PaymaCyberCardSettlement(DateTime dueTime, bool doSettlement, MessageCode transkind, string debtorAccount)
        //        {
        //            logger.LogInformation(string.Format("Try to Payma CyberCardSettlement from dueTime: {0}  to Now and doSettlement: {1} transkind:{2} debtorAccount:{3}.", dueTime, doSettlement, transkind, debtorAccount));
        //            var threadName = Debuging.JobReqId;
        //            ActionResult result = new ActionResult();
        //            DataSet dataSet = new DataSet();
        //            DataTable dt = new DataTable();
        //            dt.Columns.Add("AllAmount", typeof(decimal));
        //            dt.Columns.Add("AllDotinComission", typeof(decimal));
        //            dt.Columns.Add("Count", typeof(int));
        //            try
        //            {
        //                ClientAuth();

        //                decimal allAmount = 0, allDotinComission = 0, realAmount, dotinComission;
        //                int count = 0;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var cybercards = (from cCards in db.CyberCards
        //                                  where (cCards.ActionDate < dueTime && cCards.IsPayma &&
        //                                  cCards.IsSettle == false && cCards.PaymaTransKind == (int)transkind)
        //                                  select new { cCards });

        //                foreach (var card in cybercards)
        //                {
        //                    if (!string.IsNullOrEmpty(threadName))
        //                        Debuging.JobReqId = $@"{threadName}_{count}";

        //                    count++;
        //                    dotinComission = card.cCards.DotinCommision.ToSafeDecimal();
        //                    realAmount = card.cCards.Amount.ToSafeDecimal();
        //                    if (realAmount > 0)
        //                    {
        //                        allAmount += realAmount;
        //                        allDotinComission += dotinComission;
        //                        if (doSettlement)
        //                            card.cCards.IsSettle = true;
        //                        logger.LogInformation(string.Format("Added amounts of Payma CyberCardNumber: {0},ActionDate: {1},InvoiceUID: {2},dotinCommision: {3},realAmount: {4},allCommision: {5}, allAmount: {6}", card.cCards.CardNumber.ToCardNumDisplayFormat(), card.cCards.ActionDate, card.cCards.InvoiceUID, dotinComission, realAmount, allDotinComission, allAmount));
        //                    }
        //                    else
        //                        logger.LogWarning(string.Format("Cannot set doSettlement Why??? comission >= realAmount(CyberCard.Invoice.Amount)  CyberCardNumber: {0},IssuDate: {1},InvoiceUID: {2},commision: {3},realAmount: {4}", card.cCards.CardNumber.ToCardNumDisplayFormat(), card.cCards.ActionDate, card.cCards.InvoiceUID, dotinComission, realAmount));
        //                }
        //                if (allAmount > 0)
        //                {
        //                    if (doSettlement)
        //                    {
        //                        //s type of account or deposite find from format of the config string
        //                        ModernService.DocumentItem[] documentItems = new ModernService.DocumentItem[3];
        //                        documentItems[0] = new ModernService.DocumentItem { Amount = (allDotinComission + allAmount), Comment = " کارتهای شارژ شده در پیما تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = true, Number = debtorAccount, Type = GetDocumentType(debtorAccount) };
        //                        documentItems[1] = new ModernService.DocumentItem { Amount = allAmount, Comment = " اصل مبالغ انتقال وجه در پیما تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = false, Number = Settings.CCRealAmountAccount, Type = GetDocumentType(Settings.CCRealAmountAccount) };
        //                        documentItems[2] = new ModernService.DocumentItem { Amount = allDotinComission, Comment = " کارمزد داتین در پیما تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = false, Number = Settings.DotinCommissionDepositNumber, Type = GetDocumentType(Settings.DotinCommissionDepositNumber) };

        //                        ActionResult mbServiceResult = MBService.IssueDocument("تصفیه پیما", documentItems);
        //                        if (mbServiceResult.IsSuccess)
        //                        {
        //                            try
        //                            {
        //                                db.SubmitChanges();
        //                                result.IsSuccess = true;
        //                                result.Result = MessageResult.Success;
        //                                logger.LogInformation("Payma cyberCard settlment ws successfull");
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                result.IsSuccess = false;
        //                                result.Message = MessageText.UNKNOWN_ERROR;
        //                                foreach (var cyber in cybercards)
        //                                {
        //                                    ex.Data.SafeAdd("SettelmentFailedList", string.Format("CyberCardNumber : {0},IssueDate: {1},InvoiceUID: {2},commision : {3},isSettle: {4},amount: {5}", cyber.cCards.CardNumber.ToCardNumDisplayFormat(), cyber.cCards.ActionDate, cyber.cCards.InvoiceUID, cyber.cCards.DotinCommision, cyber.cCards.IsSettle, cyber.cCards.Amount));
        //                                }
        //                                logger.LogError(ex, "Why??? CyberCardSettlement => db.SubmitChanges cannot update IsSettle for CyberCards.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            result.Message = mbServiceResult.Message;
        //                            result.IsSuccess = false;
        //                            logger.LogWarning(string.Format("Payma CyberCardSettlement was not Successful MBSResult: {0}, dueTime: {1}, to Now", mbServiceResult.Message, dueTime));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        result.IsSuccess = true;
        //                        result.Result = MessageResult.Success;
        //                    }
        //                    DataRow dr = dt.NewRow();
        //                    dr["AllAmount"] = allAmount;
        //                    dr["AllDotinComission"] = allDotinComission;
        //                    dr["Count"] = count;
        //                    logger.LogInformation(string.Format("Payma CyberCardSettlment report: AllAmount: {0}, AllDotinComission: {1}, count: {2} ", allAmount, allDotinComission, count));
        //                    dt.Rows.Add(dr);
        //                    dataSet.Tables.Add(dt);
        //                    result.ResultLists = dataSet;
        //                }
        //                else
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = MessageText.NO_SEARCH_RESULT;
        //                    result.Result = MessageResult.RecordNotFound;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "Payma CyberCardSettlement");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("dueTime", dueTime);
        //                ex.Data.SafeAdd("doSettlement", doSettlement);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "Payma CyberCardSettlement");
        //            }
        //            logger.LogInformation(string.Format("Payma CyberCardSettlement finished dueTime: {0} to Now and doSettlement: {1}", dueTime, doSettlement));
        //            return result;
        //        }

        //        private ModernService.DocumentItemType GetDocumentType(string documentNumber)
        //        {
        //            var regex = new Regex(Settings.AccountPattern);
        //            return (regex.IsMatch(documentNumber) ? ModernService.DocumentItemType.Account : ModernService.DocumentItemType.Deposit);
        //        }

        //        public ActionResult RegisterDisagreement(string name, string cardNumber, int refrencenumber, int sequenceCounter, decimal amount, DateTime date, DisagreementTransKind? transKind, DisagreementTerminal? terminalType, string telNumber, string comment, ModernTerminal modernTerminal, string clientIP)
        //        {
        //            logger.LogInformation(string.Format("Try to register disagreement for {0} cardNumber with request of {1} clientIP", cardNumber.ToCardNumDisplayFormat(), clientIP));
        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            try
        //            {
        //                ClientAuth();

        //                Disagreement disagreement = new Disagreement
        //                {
        //                    Name = name,
        //                    CardNumber = cardNumber,
        //                    DisagreementDate = date,
        //                    RefrenceNumber = refrencenumber,
        //                    SequenceCounter = sequenceCounter,
        //                    Amount = amount,
        //                    RegisterationDate = DateTime.Now,
        //                    Comment = comment,
        //                    TelNumber = telNumber,
        //                    TerminalType = (int?)terminalType,
        //                    TransKind = (int?)transKind
        //                };
        //                db.Disagreements.InsertOnSubmit(disagreement);
        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "Disagreement Registeration");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                ex.Data.SafeAdd("cardnumber", cardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("name", name);
        //                ex.Data.SafeAdd("refrencenumber", refrencenumber);
        //                ex.Data.SafeAdd("sequenceNumber", sequenceCounter);
        //                ex.Data.SafeAdd("amount", amount);
        //                ex.Data.SafeAdd("telNumber", telNumber);
        //                ex.Data.SafeAdd("terminalType", terminalType);
        //                ex.Data.SafeAdd("transKind", transKind);
        //                ex.Data.SafeAdd("comment", comment);
        //                ex.Data.SafeAdd("terminal", modernTerminal);
        //                ex.Data.SafeAdd("clientIP", clientIP);
        //                logger.LogError(ex, "Disagreement Registeration");
        //            }
        //            logger.LogInformation("Disagreeement registeration for " + cardNumber.ToCardNumDisplayFormat() + " cardnumber finished");
        //            return result;
        //        }

        //        public void AddPurpose(char kind, string text, string name, string mobile, string email, string userName, ModernTerminal terminal)
        //        {
        //            logger.LogInformation("Add Purpose Function is started");
        //            try
        //            {
        //                ClientAuth();

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Purpose purpose = new Purpose
        //                {
        //                    Kind = kind,
        //                    Text = (text.Length > 2000) ? text.Substring(0, 1999) : text,
        //                    Name = name,
        //                    MobileNumber = mobile,
        //                    Email = email,
        //                    UserName = userName,
        //                    PurposeDate = Convert.ToDateTime(Utility.ToFormatedString(DateTime.Now))
        //                };
        //                db.Purposes.InsertOnSubmit(purpose);
        //                db.SubmitChanges();
        //                if (text.Length > 2000)
        //                    throw new LocalException("the text field have more than 2000 character", "");
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "AddPurpose");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("kind", kind);
        //                ex.Data.SafeAdd("text", text);
        //                ex.Data.SafeAdd("name", name);
        //                ex.Data.SafeAdd("mobile", mobile);
        //                logger.LogError(ex, "adding new purpose");
        //            }
        //            logger.LogInformation("Add Purpose Function is finished");
        //        }

        //        public ActionResult RegisterTransaction(int sequenceNumber, string randomeKeyB64, string sourceAddress, ModernTerminal mTerminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to register Transaction for {0} and randomkey {1} from source {2}", sequenceNumber, randomeKeyB64, sourceAddress));
        //                ClientAuth();

        //                Guid randomeKey = new Guid(Convert.FromBase64String(randomeKeyB64));
        //                if (sourceAddress.Length > 100)
        //                    sourceAddress = sourceAddress.Substring(0, 100);
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                MPaySecureKey key = new MPaySecureKey()
        //                {
        //                    randomKey = randomeKey,
        //                    sequenceNumber = sequenceNumber,
        //                    source = sourceAddress
        //                };
        //                db.MPaySecureKeys.InsertOnSubmit(key);
        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //                logger.LogInformation(string.Format("register Transaction for {0} and randomkey {1} from source {2} succesfully finished", sequenceNumber, randomeKeyB64, sourceAddress));
        //            }
        //            catch (SqlException ex)
        //            {
        //                if (ex.Number == 2627)
        //                    result.Message = "duplicate key";
        //                else
        //                    result.Message = "sql error";
        //                result.IsSuccess = false;
        //                logger.LogWarning(string.Format("register Transaction for {0} and randomkey {1} from source {2} error is: {3}", sequenceNumber, randomeKeyB64, sourceAddress, result.Message));
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "RegisterTransaction");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("sequenceNumber", sequenceNumber);
        //                ex.Data.SafeAdd("randomeKeyB64", randomeKeyB64);
        //                ex.Data.SafeAdd("sourceAddress", sourceAddress);
        //                result.IsSuccess = false;
        //                result.Message = "unknown error";
        //                logger.LogError(ex, "RegisterTransaction");
        //            }
        //            return result;
        //        }

        //public async Task<string> GetCardInformationByClientInfo(long merchantCode, long terminalCode, string cardnumber, string destinationCardNum, string pin2, string cvv2, int expireMonth, int expireYear, decimal amount, string phoneNumber, Language language, string eMail, string clientIP, ModernTerminal terminal, UiLanguages uiLanguage, string jsonData, string appName = null, string transactionId = "")
        //{            
        //    string result = string.Empty;
        //    try
        //    {                                
        //        if (cardnumber.IsShetabCard(dispatcherMessage))
        //        {
        //            //if (dispatcherMessage.ApiOptions[SettingConst.AllowThirdPartyTransfer].ToSafeBool())
        //            //  throw new MediatorException($"AllowThirdPartyTransfer:{dispatcherMessage.ApiOptions[SettingConst.AllowThirdPartyTransfer]}", (int)RsCodeType.ServiceNotAllowedOnCard);                    
        //            // else
        //            //     result = ThirdPartyCardInformation(cardnumber, destinationCardNum, pin2, cvv2, expireMonth, expireYear, amount, clientIP, terminal, phoneNumber, jsonData, transactionId);
        //            throw new MediatorException($"NotAllowThirdPartyTransfer", (int)RsCodeType.ServiceNotAllowedOnCard);
        //        }
        //        else
        //            result = await GetCardInformationByLanguage(merchantCode, terminalCode, cardnumber, destinationCardNum, language, eMail, clientIP, terminal, uiLanguage, appName, phoneNumber, transactionId);
        //    }
        //    catch (MediatorException ex)
        //    {
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "GetCardInformationByClientInfo");
        //    }
        //    return result;
        //}

        //        public ActionResult GetCardInformationByCardInfo(int merchantCode, int terminalCode, string cardnumber, string destinationCardNum, string pin2, string cvv2, int expireMonth, int expireYear, decimal amount, string phoneNumber, Language language, string eMail, string clientIP, ModernTerminal terminal, UiLanguages uiLanguage, string appName = null)
        //        {
        //            return GetCardInformationByClientInfo(merchantCode, terminalCode, cardnumber, destinationCardNum, pin2, cvv2, expireMonth, expireYear, amount, phoneNumber, language, eMail, clientIP, terminal, uiLanguage, String.Empty, appName, "");
        //        }

        //        public ActionResult GetCardInformation(int merchantCode, int terminalCode, string cardnumber, string destinationCardNum, Language language, string eMail, string clientIP, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            return GetCardInformationByLanguage(merchantCode, terminalCode, cardnumber, destinationCardNum, language, eMail, clientIP, terminal, UiLanguages.Fa, appName, cardHolderMobileNo);
        //        }

        //        private ActionResult ThirdPartyCardInformation(string cardnumber, string destinationCardNumber, string pin2, string cvv2, int expireMonth, int expireYear, decimal amount, string clientIp, ModernTerminal modernTerminal, string phoneNumber, string jsonData, string transactionId = "")
        //        {
        //            logger.LogInformation($"ThirdPartyCardInformation function is started for cardnumber: {cardnumber.ToCardNumDisplayFormat()}");
        //            var result = new ActionResult();

        //            try
        //            {
        //                var thirdPartyService = GWConnectionFactory.GetThirdPartyTransferServicesCon();

        //                logger.LogInformation("Try to call GetCardInformation method from ThirdParties Service.");
        //                var serviceResult = thirdPartyService
        //                    .GetCardInformation(new ThirdPartyGetCardInfoInputModel
        //                    {
        //                        Cardnumber = cardnumber,
        //                        DestinationCardNumber = destinationCardNumber,
        //                        Pin2 = pin2,
        //                        Cvv2 = cvv2,
        //                        ExpireMonth = expireMonth,
        //                        ExpireYear = expireYear,
        //                        Amount = amount.ToSafeInt(),
        //                        ClientIp = clientIp,
        //                        Terminal = (int)modernTerminal,
        //                        Mobile = phoneNumber,
        //                        JsonData = jsonData,
        //                        TransactionId = transactionId
        //                    }.ToNewtonSoftJson());


        //                result.IsSuccess = serviceResult.IsSuccess;
        //                result.Message = serviceResult.Message;
        //                result.RefrenceNumber = serviceResult.RefrenceNumber;
        //                result.Result = Enum.IsDefined(typeof(MessageResult), serviceResult.Result.ToString())
        //                    ? (MessageResult)Enum.Parse(typeof(MessageResult), serviceResult.Result.ToString())
        //                    : MessageResult.Unknown;
        //                result.ResultData = serviceResult.ResultData;
        //                result.SeqNumber = serviceResult.SeqNumber;
        //                result.TransDate = serviceResult.TransDate;
        //            }
        //            catch (TimeoutException ex)
        //            {
        //                logger.LogWarning(ex);
        //                result = new ActionResult
        //                {
        //                    Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, UiLanguages.Fa),
        //                    IsSuccess = false,
        //                    Result = MessageResult.NoResponse
        //                };
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result = new ActionResult
        //                {
        //                    Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, UiLanguages.Fa),
        //                    IsSuccess = false,
        //                    Result = MessageResult.NoResponse
        //                };
        //            }

        //            logger.LogInformation($"ThirdPartyCardInformation function is finished. result: {result.ToJson().ToCardNumDisplayFormat()}");
        //            return result;
        //        }


        public async Task<string> GetCardInformationResponse(string merchantCode, string terminalCode, string cardnumber, string destinationCardNum, Language language, string eMail, string clientIP, ModernTerminal terminal, UiLanguages uiLanguage, string appName = null, string cardHolderMobileNo = null, string transactionId = "")
        {
            string result = string.Empty;
            CardInformationRM responseMessage = null;
            CardInformationMessage cardInformationMessage = null;
            try
            {
                if (terminal == ModernTerminal.MobileGPRS || terminal == ModernTerminal.MobileSMS)
                {
                    merchantCode = dispatcherMessage.ApiOptions[SettingConst.MobileMerchantId];
                    terminalCode = dispatcherMessage.ApiOptions[SettingConst.MobileTerminalId];
                }

                if (!dispatcherMessage.ApiOptions[SettingConst.AllowInBankTransfer].ToSafeBool() || destinationCardNum.IsShetabCard(dispatcherMessage))
                {
                    var validList = dispatcherMessage.ApiOptions[SettingConst.PayOrderAccessList].SplitString(",");
                    if (!validList.Contains(terminal.ToString()))
                    {
                        //  var thisCard = db.Cards.FirstOrDefault(card => card.HashedCardNumber == cardnumber.ToHash512());
                        // if (thisCard == null || !thisCard.AllowedPayOrder) throw new LocalException("Card does not in db", MessageText.GetMessageText(MessageText.SERVICE_NOT_ALLOWED_ON_CARD_CODE, uiLanguage), MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());
                    }
                }

                cardInformationMessage = new CardInformationMessage(dispatcherMessage, logger)
                {
                    CardNumber = cardnumber,
                    DestinationCardNum = destinationCardNum,
                    Languange = language.ToString(),
                    IP = clientIP,
                    Email = eMail,
                    ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((terminal == ModernTerminal.MobileGPRS) || (terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : terminal,
                    AppName = appName,
                    CardHolderMobileNo = cardHolderMobileNo,
                };

                if (!string.IsNullOrWhiteSpace(merchantCode) && !string.IsNullOrWhiteSpace(terminalCode) &&
                    merchantCode != "0" && terminalCode != "0"
                   )
                {
                    cardInformationMessage.MerchantCode = merchantCode;
                    cardInformationMessage.TerminalCode = terminalCode;
                }

                // responseMessage = (CardInformationRM)MessageManager.Send(cardInformationMessage);
                result = cardInformationMessage.ToXML(true);
                //result.SeqNumber = cardInformationMessage.SeqCounter;
                //result.TransDate = cardInformationMessage.TransactionDate;
                //result.RefrenceNumber = cardInformationMessage.ReferenceNumber;
                //result.Result = (responseMessage != null)
                //                    ? responseMessage.MainResult
                //                    : string.IsNullOrEmpty(cardInformationMessage.TransactionDate)
                //                          ? MessageResult.NotSend
                //                          : MessageResult.Null;
                //if (!string.IsNullOrEmpty(cardInformationMessage.TransactionDate))
                //    transaction = new Transaction(cardnumber)
                //    {
                //        ReferenceNumber = (int)cardInformationMessage.ReferenceNumber,
                //        TransactionDate = Convert.ToDateTime(cardInformationMessage.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                //        SeqCounter = cardInformationMessage.SeqCounter,
                //        CardNumber = CCrypto.EncryptTDES(cardnumber),
                //        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
                //        TransKind = (int)cardInformationMessage.Code,
                //        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
                //        Amount = 0,
                //        ClientIP = clientIP,
                //        MTerminalTyp = (byte?)terminal,
                //        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
                //        UnqReferenceNumber = (responseMessage != null ? responseMessage.UnqReferenceNumber : ""),
                //        TransactionId = transactionId
                //    };
                //else
                //    transaction = new Transaction(cardnumber)
                //    {
                //        ReferenceNumber = (int)cardInformationMessage.ReferenceNumber,
                //        TransactionDate = DateTime.Now,
                //        SeqCounter = cardInformationMessage.SeqCounter,
                //        CardNumber = CCrypto.EncryptTDES(cardnumber),
                //        IsSuccess = false,
                //        TransKind = (int)cardInformationMessage.Code,
                //        Result = -2,
                //        Amount = 0,
                //        ClientIP = clientIP,
                //        MTerminalTyp = (byte?)terminal,
                //        TermID = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
                //        TransactionId = transactionId
                //    };

                //var transDetail = new TransactionDetail(transaction)
                //{
                //    Email = eMail,
                //    DestinationCardNum = destinationCardNum.ToParsedMaskedCardNumber(),
                //    MerchantCode = merchantCode,
                //    TerminalCode = terminalCode != 0 ? terminalCode : Settings.MyTerminalID,
                //    AppName = cardInformationMessage.AppName,
                //    PhoneNumber = cardInformationMessage.CardHolderMobileNo,
                //    ExtraData = new { responseMessage?.ShetabData }.ToJson()
                //};

                //Utility.SetTransactionToDB(transaction, transDetail);
            }
            catch (LocalException ex)
            {
                logger.LogWarning(ex, ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }

            //if (responseMessage != null)
            //{
            //    if (responseMessage.MainResult == MessageResult.Success)
            //    {
            //        result.IsSuccess = true;
            //        result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
            //        result.SeqNumber = cardInformationMessage.SeqCounter;
            //        result.TransDate = cardInformationMessage.TransactionDate;
            //        //result.RefrenceNumber = cardInformationMessage.ReferenceNumber;
            //    }
            //    else
            //        result.Message = responseMessage.ResultMessage;
            //    result.ResultData = responseMessage.Name;
            //}
            //else result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, (UiLanguages)language);
            logger.LogInformation("Get CardInformation Function for " + destinationCardNum.ToCardNumDisplayFormat() + " cardnumber is finished");
            return result;
        }

        //        public ActionResult GetMciEndBill(string mobileNumber, string clientIP, ModernTerminal modernTerminal)
        //        {
        //            logger.LogInformation(string.Format("GetMciEndBill Function for {0} mobileNumber from terminal : {1}", mobileNumber, modernTerminal));
        //            ActionResult result = new ActionResult();
        //            BillServices.BillPaymentService billService = GWConnectionFactory.GetBillServicesCon();

        //            try
        //            {
        //                ClientAuth();

        //                if (string.IsNullOrEmpty(mobileNumber) || !Utility.IsValidMobile(mobileNumber)) throw new LocalException("mobileNumber is not null", MessageText.WRONG_INPUT_PARAMETERS, MessageResult.InternalError, "methodName", MethodBase.GetCurrentMethod().Name);


        //#if Test
        //                //SimulatedBillResult = !SimulatedBillResult;

        //                //if (SimulatedBillResult)

        //                //if (mobileNumber == "9122222222")
        //                //{

        //                BillInfo testInfo = new BillInfo()
        //                {
        //                    BillId = "9075157404124",
        //                    PaymentId = "65210371"
        //                };

        //                result.ResultData = testInfo;
        //                result.IsSuccess = true;
        //                //}
        //                //else
        //                //{
        //                //    result.Message = "تسویه شده است";
        //                //    result.IsSuccess = false;
        //                //    result.ResultData = "30";
        //                //}

        //                return result;
        //#endif



        //                var billPaymentActionResult = billService.GetMciEndDurBill(mobileNumber);

        //                if (billPaymentActionResult.IsSuccess)
        //                {
        //                    result.IsSuccess = true;
        //                    BillServices.BillInfo billInfo = (BillServices.BillInfo)billPaymentActionResult.ResultData;
        //                    BillInfo info = new BillInfo()
        //                    {
        //                        BillId = billInfo.BillId,
        //                        PaymentId = billInfo.PaymentId
        //                    };
        //                    result.ResultData = info;
        //                }
        //                else
        //                {
        //                    result.Message = billPaymentActionResult.Message;
        //                    result.ResultData = billPaymentActionResult.ResultData;
        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = MessageText.NO_SEARCH_RESULT;
        //                ex.Data.SafeAdd("mobile", mobileNumber);
        //                logger.LogWarning(ex, "GetMciEndBill");
        //            }
        //            logger.LogInformation("GetMciEndBill function is finished");
        //            return result;
        //        }

        //        public ActionResult GetBetweenDureBill(string mobileNumber, string clientIP, ModernTerminal modernTerminal)
        //        {
        //            logger.LogInformation(string.Format("GetBetweenDureBill Function for {0} mobileNumber from terminal: {1}, ClientIP: {2}", mobileNumber, modernTerminal, clientIP));
        //            ActionResult result = new ActionResult();
        //            BillServices.BillPaymentService billService = GWConnectionFactory.GetBillServicesCon();

        //            try
        //            {
        //                ClientAuth();

        //                if (string.IsNullOrEmpty(mobileNumber) || !Utility.IsValidMobile(mobileNumber)) throw new LocalException("mobileNumber is not null", MessageText.WRONG_INPUT_PARAMETERS, MessageResult.InternalError, "methodName", MethodBase.GetCurrentMethod().Name);


        //                #region TestData

        //                //BillInfo info = new BillInfo()
        //                //{
        //                //    BillId = "9075157404124",
        //                //    PaymentId = "65210371"
        //                //};

        //                //result.ResultData = info;
        //                //result.IsSuccess = true;

        //                #endregion

        //                BillServices.ActionResult billPaymentActionResult = billService.GetBetweenDureBill(mobileNumber);

        //                if (billPaymentActionResult.IsSuccess)
        //                {
        //                    result.IsSuccess = true;
        //                    BillServices.BillInfo billInfo = (BillServices.BillInfo)billPaymentActionResult.ResultData;
        //                    BillInfo info = new BillInfo()
        //                    {
        //                        BillId = billInfo.BillId,
        //                        PaymentId = billInfo.PaymentId
        //                    };
        //                    result.ResultData = info;
        //                }
        //                else
        //                {
        //                    result.Message = billPaymentActionResult.Message;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = MessageText.NO_SEARCH_RESULT;
        //                ex.Data.SafeAdd("mobile", mobileNumber);
        //                logger.LogWarning(ex, "GetBetweenDureBill");
        //            }
        //            logger.LogInformation("GetBetweenDureBill function is finished");
        //            return result;
        //        }

        //        private static string CreateValidationData(string invoiceNumber, string invoiceDate, long amount, int merchantCode, int terminalCode, string redirectAddress, string action, string timeStamp, string subPaymentList, string phoneNumber, string billId, string paymentId, string company, string base64BillList, string irPrRecord, string base64MultiPaymentData, string pidn, string topupNumber)
        //        {
        //            //Attention : PayPalServices also use this format to concat data,please be carefull to any changes 
        //            // "#"merchantCode"#"terminalCode"#"invoiceNumber"#"invoiceDate"#"amount"#"redirectAddress"#"action"#"timeStamp"#"


        //            string data = "#" + merchantCode + "#" + terminalCode + "#" + invoiceNumber + "#" + invoiceDate + "#" + amount + "#";

        //            //check for telPayment
        //            if (redirectAddress != null)
        //                data += redirectAddress + "#";

        //            data += action + "#" + timeStamp + "#";
        //            if (!string.IsNullOrEmpty(subPaymentList)) data += subPaymentList + "#";
        //            if (!string.IsNullOrEmpty(phoneNumber)) data += phoneNumber + "#";
        //            if (!string.IsNullOrEmpty(billId) && !string.IsNullOrEmpty(paymentId)) data += billId + "#" + paymentId + "#";
        //            if (!string.IsNullOrEmpty(company)) data += company + "#";
        //            if (!string.IsNullOrEmpty(base64BillList)) data += base64BillList + "#";
        //            if (!string.IsNullOrEmpty(irPrRecord)) data += irPrRecord + "#";
        //            if (!string.IsNullOrEmpty(base64MultiPaymentData)) data += base64MultiPaymentData + "#";
        //            if (!string.IsNullOrEmpty(pidn)) data += pidn + '#';
        //            if (!string.IsNullOrEmpty(topupNumber)) data += topupNumber + '#';
        //            return data;
        //        }

        //        public string SignData(string data, string keyContainerName)
        //        {
        //            CspParameters cs = new CspParameters();
        //            cs.KeyContainerName = keyContainerName;
        //            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
        //            byte[] signMain = rsa.SignData(Encoding.UTF8.GetBytes(data), new SHA1CryptoServiceProvider());
        //            string sign = Convert.ToBase64String(signMain);
        //            return sign;
        //        }

        //        private string GetBillPayInsertCommand(BillPay billPay)
        //        {

        //            string insertCommand = string.Empty;
        //            try
        //            {
        //                if (billPay != null)
        //                    insertCommand = string.Format("INSERT INTO [IPGDB].[dbo].[BillPay] ([ReferenceNumber],[TransactionDate],[BillIdentification],[PaymentIdentification]) " +
        //                                     "VALUES ({0},'{1}','{2}','{3}')", billPay.ReferenceNumber, billPay.TransactionDate, billPay.BillIdentification, billPay.PaymentIdentification);
        //                else
        //                {
        //                    logger.LogWarning("GetBillPayInsertCommand billPay is null");
        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex, "GetBillPayInsertCommand");
        //            }

        //            return insertCommand;
        //        }

        //        private string GetChargeCardPayInsertCommand(ChargeCardPay chargeCardPay)
        //        {

        //            string insertCommand = string.Empty;
        //            try
        //            {
        //                insertCommand = string.Format("INSERT INTO [IPGDB].[dbo].[ChargeCardPay] ([ReferenceNumber],[TransactionDate],[CardPin],[CardSerial],[CardRealAmount],[Company],[Mobile]) " +
        //                                            "VALUES ({0},'{1}','{2}','{3}',{4},{5},'{6}')", chargeCardPay.ReferenceNumber, chargeCardPay.TransactionDate, chargeCardPay.CardPin, chargeCardPay.CardSerial,
        //                                            chargeCardPay.CardRealAmount, chargeCardPay.Company, chargeCardPay.Mobile);


        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex, "GetChargeCardPayInsertCommand");
        //            }

        //            return insertCommand;
        //        }

        //        public ActionResult GetCardMobileNumber(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, ModernTerminal terminal)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("Try to GetCardMobileNumber . cardnumber :{0} clientIP:{1} terminal:{2}", cardNumber.ToCardNumDisplayFormat(), clientIP, terminal));
        //            try
        //            {
        //                ClientAuth();

        //                if (cardNumber.IsShetabCard()) throw new LocalException("GetCardMobileNumber is not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardNumber.ToCardNumDisplayFormat());

        //                ActionResult cardAuthenticateResult = CardAuthenticateFromSwitch(cardNumber, pin2, cvv2, expireMonth, expireYear, eMail, clientIP, loadCard, string.Empty, string.Empty, ModernTerminal.Internet);

        //                if (!cardAuthenticateResult.IsSuccess)
        //                    throw new LocalException("CardAuthenticate in GetCardMobileNumber", cardAuthenticateResult.Message, "cardNumber:", cardNumber.ToCardNumDisplayFormat(), "clientIP:", clientIP);

        //                result = MBService.GetCardMobileNumber(cardNumber);

        //                var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                var username = (user == null ? null : user.Username);
        //                UserManager.InsertLog(ActivityType.GetCardMobileNumber, clientIP, username, cardNumber, result.IsSuccess, result.Message, terminal, "Mobile Number:" + result.ResultData.ToSafeString());

        //                if (!result.IsSuccess) throw new LocalException("MBService.GetCardMobileNumber was not successful", result.Message);

        //                var mobileNo = result.ResultData.ToSafeString();

        //                //"^(0098|098|98|\+0098|\+098|\+98|)[0]{0,1}9[1-3][0-9]\d{7}$"
        //                Regex reg = new Regex(Settings.ValidMobileNumberFormat);

        //                var isValidNumber = reg.IsMatch(mobileNo);
        //                if (!isValidNumber) throw new LocalException("Invalid mobile number format was taken from MBService", MessageText.INVALID_MOBILENUMBER_FORMAT);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "GetCardMobileNumber");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("Cardnumber", cardNumber.ToCardNumDisplayFormat());
        //                logger.LogError(ex, "GetCardMobileNumber");
        //            }

        //            logger.LogInformation(string.Format("GetCardMobileNumber function is finished. Cardnumber :{0} , ClientIP:{1}, terminal:{2}", cardNumber.ToCardNumDisplayFormat(), clientIP, terminal));
        //            return result;
        //        }

        //        public ActionResult CardAuthenticateFromSwitch(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string eMail, string clientIP, ulong loadCard, string track2, string pin1, ModernTerminal terminal, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("Try to CardAuthenticate. cardnumber :{0} ClientIP:{1}", cardnumber.ToCardNumDisplayFormat(), clientIP));
        //            bool loadCardResult;

        //            CardAuthenticateMessage cardAuthenticateMessage = null;
        //            CardAuthenticateRM responseMessage = null;
        //            Transaction transaction = null;

        //            try
        //            {
        //                ClientAuth();


        //                if (!string.IsNullOrEmpty(track2) && !string.IsNullOrEmpty(pin1))
        //                {
        //                    if (!Utility.CheckTranck2(track2))
        //                        throw new LocalException("Invalid track2 ", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
        //                    cardnumber = track2.ToSafeString().Split('=')[0];
        //                }
        //                else
        //                {
        //                    if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
        //                }

        //                if (cardnumber.IsShetabCard())
        //                    throw new LocalException("CardAuthenticate is not allowed on this card", MessageText.SERVICE_NOT_ALLOWED_ON_CARD, MessageResult.ServiceNotAllowedOnCard, "cardNumber", cardnumber.ToCardNumDisplayFormat());

        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.UNKNOWN_ERROR, MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                cardAuthenticateMessage = new CardAuthenticateMessage
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    Track2 = track2,
        //                    PinBlock = pin1,
        //                    IP = clientIP,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };
        //                if (!string.IsNullOrEmpty(track2) && !string.IsNullOrEmpty(pin1))
        //                {
        //                    cardAuthenticateMessage.Pin2 = pin1;
        //                }
        //                responseMessage = (CardAuthenticateRM)MessageManager.Send(cardAuthenticateMessage);
        //                result.SeqNumber = cardAuthenticateMessage.SeqCounter;
        //                result.TransDate = cardAuthenticateMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(cardAuthenticateMessage.ReferenceNumber)) : cardAuthenticateMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null) ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(cardAuthenticateMessage.TransactionDate)
        //                                          ? MessageResult.NotSend : MessageResult.Null;
        //                result.ResultData = responseMessage?.AppliedPinValidationType;
        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(cardAuthenticateMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)cardAuthenticateMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(cardAuthenticateMessage.TransactionDate),
        //                        SeqCounter = cardAuthenticateMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)cardAuthenticateMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)cardAuthenticateMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = cardAuthenticateMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)cardAuthenticateMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    MerchantCode = cardAuthenticateMessage.MerchantCode,
        //                    TerminalCode = cardAuthenticateMessage.TerminalCode,
        //                    AppName = cardAuthenticateMessage.AppName,
        //                    PhoneNumber = cardAuthenticateMessage.CardHolderMobileNo
        //                };
        //                Utility.SetTransactionToDB(transaction, transDetail);
        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "CardAuthenticate");
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding CardAuthenticate Transaction");
        //            }
        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;

        //            logger.LogInformation("CardAuthenticate function for " + cardnumber.ToCardNumDisplayFormat() + " cardNumber is finished");
        //            return result;
        //        }

        //        public ActionResult GenerateAndSendVerificationCode(string mobileNo, string clientIP, ModernTerminal terminal, string previousGeneratedCode)
        //        {
        //            logger.LogInformation(string.Format("Try to {0} to MobileNumber : {1}, clientIp: {2},terminal: {3}", MethodBase.GetCurrentMethod().Name, mobileNo, clientIP, terminal));
        //            ActionResult result = new ActionResult();
        //            string smsBody = "";
        //            try
        //            {
        //                ClientAuth();

        //                var pattern = Settings.ValidMobileNumberFormat;

        //                ////"^(0098|098|98|\+0098|\+098|\+98|)[0]{0,1}9[1-3][0-9]\d{7}$"

        //                Regex reg = new Regex(pattern);

        //                var isValidNumber = reg.IsMatch(mobileNo);
        //                if (!isValidNumber) throw new LocalException("Invalid mobile number format", MessageText.INVALID_MOBILENUMBER_FORMAT);

        //                if (!Utility.ConvertToMBSSMSManagerValidMobileFormat(ref mobileNo)) throw new LocalException("cannot convert mobileNo to valid MBS mobileNo format for sending SMS", MessageText.INVALID_MOBILENUMBER_FORMAT);

        //                string generatedCode = string.IsNullOrEmpty(previousGeneratedCode) ? Utility.GenerateCode(Settings.ForgottenCodeCharacters,
        //                                        Settings.ForgottenCodeLenght) : previousGeneratedCode;

        //                smsBody = string.Format(Settings.VerificationCodeMessage, Settings.FarsiBankName, generatedCode);

        //                if (!SMSMessageManager.SendMessage(mobileNo, smsBody, true))
        //                    throw new LocalException("SendVerificationCode", MessageText.ERROR_IN_SENDING_VERICIFATION_SMS, "MobileNumber:", mobileNo, "smsBody:", smsBody);

        //                logger.LogInformation(string.Format("{0} sent sms to MobileNumber: {1} smsBody:{2}", MethodBase.GetCurrentMethod().Name, mobileNo, smsBody));
        //                result.IsSuccess = true;
        //                result.ResultData = generatedCode;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, MethodBase.GetCurrentMethod().Name);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("MobileNumber", mobileNo);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, MethodBase.GetCurrentMethod().Name);
        //            }

        //            logger.LogInformation(string.Format("End of {0} to MobileNumber : {1}, clientIp: {2},terminal: {3} ", MethodBase.GetCurrentMethod().Name, mobileNo, clientIP, terminal));
        //            //if(Settings.PayvandHardCoded)
        //            //{
        //            //    result.IsSuccess=true;
        //            //    result.ResultData = "12345";                
        //            //}


        //            return result;

        //        }

        //        public ActionResult GetChargeCompanyByBankBin(string bankBin, int company)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(string.Format("try to GetChargeCompanyByBankBin. bankBin:{0}, company:{1}", bankBin, company));
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                var billCompanies = (from b in db.BillCompanies where b.BankCode == bankBin && b.ComCode == company && b.ChargeCompany != null select b).ToList();

        //                if (billCompanies.Count == 0) throw new LocalException("ChargeCompany for this bank not found", MessageText.UNKNOWN_ERROR, "company", company);

        //                logger.LogInformation(string.Format("The number of billCompanies records is:{0}", billCompanies.Count));

        //                for (int i = 0; i < billCompanies.Count; i++)
        //                {
        //                    logger.LogInformation(string.Format("record number {0} : ComCode:{1}, BillKind:{2}, BankCode:{3}, ChargeCompany:{4}, Amount:{5} ", i + 1,
        //                        billCompanies[i].ComCode, billCompanies[i].BillKind, billCompanies[i].BankCode,
        //                        billCompanies[i].ChargeCompany, billCompanies[i].Amount));
        //                }

        //                result.ObjArray = new object[billCompanies.Count];
        //                for (int i = 0; i < billCompanies.Count; i++)
        //                    result.ObjArray[i] = billCompanies[i].ChargeCompany;

        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogError(ex, "GetChargeCompanyByBankBin");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("bankBin", bankBin);
        //                ex.Data.SafeAdd("company", company);
        //                logger.LogError(ex, "GetChargeCompanyByBankBin");
        //            }

        //            logger.LogInformation("GetchargeCompanyByBankBin function finished");
        //            return result;
        //        }

        //        public ActionResult ReverseTransactionsById(string transactionId)
        //        {
        //            ActionResult result = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //            logger.LogInformation(string.Format("ReverseTransactionsById started. transactionId: {0}.", transactionId));
        //            try
        //            {
        //                ClientAuth(transactionId);



        //                if (!db.TransactionIds.Any(e => e.TranId == transactionId)) throw new LocalException("transactionId not found", MessageText.TRANSACTION_ID_NOT_FOUND, MessageResult.ErrorTransactionInvalid, "TransactionID", transactionId);

        //                var successfulTransactions = from tran in db.Transactions
        //                                             where tran.TransactionId == transactionId &&
        //                                                   tran.TransKind != (int)Transactionkind.CardInformation
        //                                             select new
        //                                             {
        //                                                 tran.ReferenceNumber,
        //                                                 tran.TransactionDate,
        //                                                 tran.InvoiceUID,
        //                                                 tran.TransKind,
        //                                                 tran.IsSuccess
        //                                             };

        //                if (successfulTransactions.Any(a => a.TransKind > 2000 && (bool)a.IsSuccess)) throw new LocalException("transaction has been already reversed", MessageText.PAYMENT_ALREADY_REFUNDED, MessageResult.AlreadyReversed, "transactionId", transactionId);

        //                var mainSuccessfulTran = successfulTransactions.FirstOrDefault(a => a.TransKind < 2000);
        //                if (mainSuccessfulTran == null) throw new LocalException("there is no successful main transactin to reverse.", MessageText.NO_SUCCESS_TRANS_TO_REFUND, MessageResult.ErrorTransactionInvalid, "transactionId", transactionId);

        //                result = GeneralReverse(mainSuccessfulTran.ReferenceNumber, mainSuccessfulTran.TransactionDate);
        //                result.ResultData = null;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                result.Result = ex.ResultCode;
        //                logger.LogWarning(ex, "ReverseTransactionsById");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Result = MessageResult.Unknown;

        //                ex.Data.SafeAdd("transactionId", transactionId);
        //                logger.LogError(ex, "ReverseTransactionsById");
        //            }

        //            logger.LogInformation(string.Format("ReverseTransactionsById finished. TransactionID: {0}.", transactionId));

        //            return result;
        //        }

        //        public ActionResult GeneralReverseWebMethod(long refNumber, DateTime tranDate)
        //        {
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                ClientAuth();
        //                result = GeneralReverse(refNumber, tranDate);
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex, "GeneralReverseWebMethod");
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex, "GeneralReverseWebMethod");
        //            }
        //            result.ResultData = null;
        //            //logger.LogInformation(string.Format("End of GeneralReverse."));
        //            return result;
        //        }

        //        private ActionResult GeneralReverse(long refNumber, DateTime tranDate)
        //        {
        //            var result = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to GeneralReverse. refNumber:{0} , tranDate:{1}", refNumber, tranDate));
        //                var db = ConnectionFactory.GetDBCon();

        //                var origTransaction = (from tran in db.Transactions
        //                                       where tran.ReferenceNumber == refNumber &&
        //                                             tran.TransactionDate == tranDate &&
        //                                             tran.TransKind != (int)Transactionkind.CardInformation
        //                                       orderby tran.TransactionDate descending
        //                                       select tran).FirstOrDefault();

        //                if (origTransaction == null) throw new LocalException("original transaction not found", MessageText.PAYMENT_NOT_EXISTS, MessageResult.ErrorTransactionInvalid);

        //                Invoice thisInvoice = origTransaction.Invoice;
        //                if (thisInvoice != null)
        //                {
        //                    //if (thisInvoice.Terminal.TwoStep && thisInvoice.VerificationState == (int)PaymentVerification.Verified)
        //                    //    throw new LocalException("Refund does not allowed for verified transaction ", MessageText.REFUND_NOT_ALLOWED, "invoiceUID", thisInvoice.InvoiceUID);

        //                    if (thisInvoice.isMultiPayment.HasValue && (bool)thisInvoice.isMultiPayment)
        //                    {
        //                        var subPay = thisInvoice.InvoiceSubPayments.FirstOrDefault(inv => inv.Status == (int)SubPayStatus.Done);
        //                        if (subPay != null) throw new LocalException("could not refund invoice,some subPays are done", MessageText.REFUND_NOT_ALLOWED, MessageResult.ErrorTransactionInvalid, "invoiceUID", thisInvoice.InvoiceUID, "subPayID", subPay.SubPayID);
        //                    }
        //                }

        //                result = MainReverseTransaction(refNumber, tranDate);

        //                if (thisInvoice != null && result.IsSuccess)
        //                {
        //                    if (result.Result == MessageResult.Success)
        //                    {
        //                        thisInvoice.VerificationState = (int)PaymentVerification.Reversed;
        //                        logger.LogInformation(string.Format("VerificationState changed to PaymentVerification.Reversed. invoiceUID:{0}", thisInvoice.InvoiceUID));

        //                        if (thisInvoice.isMultiPayment.HasValue && (bool)thisInvoice.isMultiPayment)
        //                        {
        //                            logger.LogInformation("Trying to cancel invoice subpayments.");
        //                            var subPayments = thisInvoice.InvoiceSubPayments;
        //                            foreach (InvoiceSubPayment subPayment in subPayments)
        //                                subPayment.Status = (int)SubPayStatus.Canceled;
        //                        }
        //                    }
        //                    db.SubmitChanges();
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "GeneralReverse");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Result = MessageResult.Unknown;
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("refNumber", refNumber);
        //                ex.Data.SafeAdd("date", tranDate);
        //                logger.LogError(ex, "GeneralReverse");
        //            }
        //            logger.LogInformation(string.Format("End of GeneralReverse."));
        //            return result;
        //        }

        //        private ActionResult MainReverseTransaction(long referenceNumber, DateTime transactionDate)
        //        {
        //            logger.LogInformation(string.Format("MainReverseTransaction started, referenceNumber:{0} ,transactionDate :{1}", referenceNumber, transactionDate));
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                result = SendTransactionReverse(referenceNumber, transactionDate);
        //                if (result.IsSuccess)//means that reverse response recieved from switch
        //                {
        //                    if (result.Result != MessageResult.Success && result.Result != MessageResult.AlreadyReversed)
        //                        result.IsSuccess = false;
        //                }
        //                else
        //                {
        //                    result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("refrenceNumber", referenceNumber);
        //                ex.Data.SafeAdd("transactionDate", transactionDate);
        //                logger.LogError(ex, "MainReverseTransaction");
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.Result = MessageResult.Unknown;
        //            }
        //            logger.LogInformation("MainReverseTransaction finished");
        //            return result;
        //        }

        //        public static object SendTransactionReverse(long refrenceNumber, DateTime transactionDate)

        //        {
        //            ActionResult result = new ActionResult();
        //            ReturnMessage responseMessage = null;
        //            Transaction transaction = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            Transaction origTransaction = null;
        //            logger.LogInformation($"SendTransactionReverse function started. RN:{refrenceNumber}, transactionDate: {transactionDate}");
        //            try
        //            {
        //                ReverseMessage reverseMessage = GenerateReverseMessage(refrenceNumber, transactionDate, ref origTransaction);
        //                if (reverseMessage == null)
        //                    throw new LocalException("reverseMessage is null !!!!!! why??????", MessageText.PAYMENT_NOT_EXISTS, MessageResult.ErrorTransactionInvalid, "refrencenumber", refrenceNumber, "transactionDate", transactionDate);

        //                responseMessage = MessageManager.SendOneReverseMSG(reverseMessage);
        //                result.SeqNumber = reverseMessage.SeqCounter;
        //                result.TransDate = reverseMessage.TransactionDate;
        //                result.RefrenceNumber = reverseMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                   ? responseMessage.MainResult
        //                   : string.IsNullOrEmpty(reverseMessage.TransactionDate)
        //                         ? MessageResult.NotSend
        //                         : MessageResult.Null;

        //                if (!string.IsNullOrEmpty(reverseMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(reverseMessage.CardNumber)
        //                    {
        //                        ReferenceNumber = (int)reverseMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(reverseMessage.TransactionDate),
        //                        SeqCounter = reverseMessage.SeqCounter,
        //                        CardNumber = reverseMessage.CardNumber.Encrypt3DES(),
        //                        IsSuccess =
        //                            ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)reverseMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = origTransaction.Amount,
        //                        ClientIP = origTransaction.ClientIP,
        //                        MTerminalTyp = (byte?)reverseMessage.ModernTerminalType,
        //                        TermID = (int)reverseMessage.TerminalCode,
        //                        TransactionId = origTransaction.TransactionId,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(reverseMessage.CardNumber)
        //                    {
        //                        ReferenceNumber = (int)reverseMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = reverseMessage.SeqCounter,
        //                        CardNumber = reverseMessage.CardNumber.Encrypt3DES(),
        //                        IsSuccess = false,
        //                        TransKind = (int)reverseMessage.Code,
        //                        Result = -2,
        //                        Amount = origTransaction.Amount,
        //                        ClientIP = origTransaction.ClientIP,
        //                        MTerminalTyp = (byte?)reverseMessage.ModernTerminalType,
        //                        TermID = (int)reverseMessage.TerminalCode,
        //                        TransactionId = origTransaction.TransactionId,
        //                    };
        //                }
        //                transaction.DestCommandID = reverseMessage.DestCommandID;
        //                db.Transactions.InsertOnSubmit(transaction);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                logger.LogError(ex, "SendTransactionReverse");
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", transaction.MaskedCardNumber);
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                    ex.Data.SafeAdd("TransactionId", transaction.TransactionId);
        //                    ex.Data.SafeAdd("ReverseTransactionInsertCommand", Utility.GetTransactionInsertCommand(transaction));
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("OrigReferenceNumber", refrenceNumber);
        //                    ex.Data.SafeAdd("OrigTransactionDate", transactionDate);
        //                }
        //                logger.LogError(ex, "SendTransactionReverse");
        //            }

        //            if (responseMessage != null)
        //            {
        //                result.IsSuccess = true;
        //                if (responseMessage.MainResult == MessageResult.RecordNotFound)
        //                    logger.LogWarning(string.Format("RecordNotFound message received from switch for message with rn:{0},transactiondate:{1} why??!!", refrenceNumber, transactionDate));
        //            }
        //            result.ResultData = origTransaction;

        //            logger.LogInformation("SendTransactionReverse function finished");
        //            return result;
        //        }

        //        private static ReverseMessage GenerateReverseMessage(long refrenceNumber, DateTime transactionDate, ref Transaction transaction)
        //        {
        //            ReverseMessage reverseMessage = null;
        //            try
        //            {
        //                logger.LogInformation(string.Format("GenerateReverseMessage using original transaction, referenceNumber:{0}, transactionDate:{1}", refrenceNumber, transactionDate));
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Transaction origTransaction = null;

        //                if (Utility.UseRedisForTransactions())
        //                {
        //                    var cachedTransaction = CacheManagerTransaction.Get(refrenceNumber, Convert.ToDateTime(transactionDate), transaction.TransKind);
        //                    if (!string.IsNullOrEmpty(cachedTransaction))
        //                        origTransaction = cachedTransaction.JsonDeserialize<Transaction>();
        //                }

        //                if (origTransaction == null)
        //                    origTransaction = (from tran in db.Transactions
        //                                       where tran.ReferenceNumber == refrenceNumber &&
        //                                       tran.TransactionDate == Convert.ToDateTime(transactionDate) &&
        //                                       tran.TransKind != (int)Transactionkind.CardInformation
        //                                       select tran).FirstOrDefault();


        //                if (origTransaction == null) throw new LocalException("Transaction not found", MessageText.PAYMENT_NOT_EXISTS, MessageResult.InternalError, "transactionDate", transactionDate, "refrenceNumber", refrenceNumber);
        //                Terminal thisTerminal = db.Terminals.FirstOrDefault(t => t.TermID == origTransaction.TermID);

        //                long merchId = 0;
        //                if (thisTerminal == null)
        //                {
        //                    if (origTransaction.TermID == Utility.GetIPGTerminalId())
        //                        merchId = Utility.GetIPGMerchantId();
        //                    else
        //                        throw new LocalException("NO merchant for this terminal", MessageText.PAYMENT_NOT_EXISTS, MessageResult.InternalError, "transactionDate", transactionDate, "refrenceNumber", refrenceNumber);
        //                }
        //                else
        //                {
        //                    merchId = thisTerminal.MerchID;
        //                }

        //                switch ((MessageCode)origTransaction.TransKind)
        //                {
        //                    case MessageCode.AccountInformation:
        //                        reverseMessage = new AccountInformationReverse();
        //                        break;
        //                    case MessageCode.BillPayment:
        //                        reverseMessage = new BillPaymentReverse();
        //                        break;
        //                    case MessageCode.CardInformation:
        //                        reverseMessage = new CardInformationReverse();
        //                        break;
        //                    case MessageCode.ChangePin:
        //                        reverseMessage = new PINChangeReverse();
        //                        break;
        //                    case MessageCode.ChargeCard:
        //                        reverseMessage = new ChargeCardReverse();
        //                        break;
        //                    case MessageCode.EPayment:
        //                        reverseMessage = new EPaymentReverse();
        //                        break;
        //                    case MessageCode.GetBalance:
        //                        reverseMessage = new GetBalanceReverse();
        //                        break;
        //                    case MessageCode.GetStatement:
        //                        reverseMessage = new GetStatementReverse();
        //                        break;
        //                    case MessageCode.GetSubAccount:
        //                        reverseMessage = new GetSubAccountReverse();
        //                        break;
        //                    case MessageCode.MCITopup:
        //                        reverseMessage = new MCITopupReverse();
        //                        break;
        //                    case MessageCode.OnlineBillPayment:
        //                        reverseMessage = new OnlineBillReverse();
        //                        break;
        //                    case MessageCode.OnlineBillTracking:
        //                        reverseMessage = new OnlineBillTrackingReverse();
        //                        break;
        //                    case MessageCode.PayOrder:
        //                        reverseMessage = new PayOrderReverse();
        //                        break;
        //                    case MessageCode.PrepareOnlineBill:
        //                        reverseMessage = new PrepareOnlineBillReverse();
        //                        break;
        //                    case MessageCode.Refund:
        //                        reverseMessage = new RefundReverse();
        //                        break;
        //                    case MessageCode.ThirdPartyPayment:
        //                        reverseMessage = new ThirdPartyPaymentReverse();
        //                        break;
        //                    case MessageCode.TransferToAccount:
        //                        reverseMessage = new TransferToAccountReverse();
        //                        break;
        //                    case MessageCode.TransferCardToIban:
        //                        reverseMessage = new TransferToAccountReverse(MessageCode.TransferCardToIbanReverse);
        //                        break;
        //                    case MessageCode.CardAuthenticate:
        //                        reverseMessage = new CardAuthenticateReverse();
        //                        break;
        //                    case MessageCode.DeactivatePin2:
        //                        reverseMessage = new DeactivatePin2Reverse();
        //                        break;
        //                    case MessageCode.HotCard:
        //                        reverseMessage = new HotCardReverse();
        //                        break;
        //                    case MessageCode.PreferredAccount:
        //                        reverseMessage = new PreferredAccountReverse();
        //                        break;
        //                    case MessageCode.Pin1ChangeWithPhysicalCardReverse:
        //                        reverseMessage = new Pin1ChangeWithPhysicalCardReverse();
        //                        break;

        //                    default:
        //                        throw new Exception(string.Format("!!!!! Attention !!!! invalid message code to generate reverse message. message code:{0}", origTransaction.TransKind));
        //                }
        //                reverseMessage.ReferenceNumber = origTransaction.ReferenceNumber;
        //                reverseMessage.OMTransactionDate = Utility.ToFormatedString(origTransaction.TransactionDate);
        //                reverseMessage.OMReferenceNumber = origTransaction.ReferenceNumber;
        //                reverseMessage.OMSeqCounter = origTransaction.SeqCounter;

        //                reverseMessage.CardNumber = origTransaction.CardNumber.ToClearCardNumber();

        //                reverseMessage.TerminalCode = origTransaction.TermID ?? Utility.GetIPGTerminalId();
        //                reverseMessage.MerchantCode = merchId;
        //                reverseMessage.ModernTerminalType = (ModernTerminal)origTransaction.MTerminalTyp;
        //                transaction = origTransaction;
        //                if (Settings.SendDestCommandIDToSW)
        //                    if (origTransaction.DestCommandID.ToSafeInt() != 0)
        //                    {
        //                        if (origTransaction.DestCommandID.ToSafeInt() >= 2000)
        //                            throw new LocalException("DestCommandID is Wrong", MessageText.WRONG_INPUT_PARAMETERS);
        //                        reverseMessage.DestCommandID = origTransaction.DestCommandID.ToSafeInt() + 1000;
        //                    }
        //                logger.LogInformation("reverseMessage successfully generated");
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogError(ex, "GenerateReverseMessage");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("transactionDate", transactionDate);
        //                ex.Data.SafeAdd("refrenceNumber", refrenceNumber);
        //                logger.LogError(ex, "GenerateReverseMessage");
        //            }
        //            return reverseMessage;
        //        }

        //        public ActionResult GetAndLockCharge(string companyCode, string cardAmount, string clientIP)
        //        {

        //            ActionResult result = new ActionResult();
        //#if (Pasargad || Test)
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetAndLockCharge, CompanyCode: {0}, CardAmount: {1} , clientIP:{2}", companyCode, cardAmount, clientIP));

        //                ClientAuth();

        //                //result = SwitchService.GetAndLockCharge(companyCode, cardAmount);

        //            #region Calling from 104

        //                var sWInternalSrvResult = GWConnectionFactory.GetSWInternalSrvCon().GetAndLockCharge(companyCode, cardAmount, clientIP);

        //                result.IsSuccess = sWInternalSrvResult.IsSuccess;
        //                result.ObjArray = sWInternalSrvResult.ObjArray;
        //                result.ResultData = sWInternalSrvResult.ResultData;
        //                result.Message = sWInternalSrvResult.Message;

        //                logger.LogInformation(string.Format(
        //                                "SWInternalSrv.SwitchServices().GetAndLockCharge finished. Issuccess:{0} , ResultData:{1} , Serial:{2} , Message:{3}",
        //                                sWInternalSrvResult.IsSuccess, sWInternalSrvResult.ResultData,
        //                                sWInternalSrvResult.ObjArray.Length > 0 ? sWInternalSrvResult.ObjArray[0] : "", sWInternalSrvResult.Message));

        //            #endregion
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                 logger.LogWarning(ex, "GetAndLockCharge");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("CompanyCode", companyCode);
        //                ex.Data.SafeAdd("CardAmount", cardAmount);
        //                logger.LogError(ex, "GetAndLockCharge");
        //            }
        //            logger.LogInformation(string.Format("GetAndLockCharge finished. CompanyCode: {0}, CardAmount: {1}", companyCode, cardAmount));
        //#else
        //            result.IsSuccess = true;
        //#endif
        //            return result;
        //        }

        //        public ActionResult ConfirmCharge(string serial, long refNo, string clientIP)
        //        {
        //            ActionResult result = new ActionResult();
        //#if (Pasargad || Test)
        //            try
        //            {
        //                logger.LogInformation(string.Format("ConfirmCharge, SerialCard: {0}, refNo: {1} , clientIP:{2}", serial, refNo, clientIP));
        //                ClientAuth();

        //                //result = SwitchService.ConfirmCharge(serial, Convert.ToString(refNo));
        //            #region Calling from 104
        //                var sWInternalSrvResult = GWConnectionFactory.GetSWInternalSrvCon().ConfirmCharge(serial, refNo, clientIP);

        //                result.IsSuccess = sWInternalSrvResult.IsSuccess;
        //                result.ObjArray = sWInternalSrvResult.ObjArray;
        //                result.ResultData = sWInternalSrvResult.ResultData;
        //                result.Message = sWInternalSrvResult.Message;

        //                logger.LogInformation(string.Format(
        //                                "SWInternalSrv.SwitchServices().ConfirmCharge finished. Issuccess:{0} , ResultData:{1} , Serial:{2} , Pin:{3} , Message:{4}",
        //                                sWInternalSrvResult.IsSuccess, sWInternalSrvResult.ResultData,
        //                                sWInternalSrvResult.ObjArray.Length > 0 ? sWInternalSrvResult.ObjArray[0] : "",
        //                                sWInternalSrvResult.ObjArray.Length > 0 ? sWInternalSrvResult.ObjArray[1] : "",
        //                                sWInternalSrvResult.Message));

        //            #endregion
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                 logger.LogWarning(ex, "ConfirmCharge");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("SerialCard", serial);
        //                ex.Data.SafeAdd("refNo", refNo);
        //                logger.LogError(ex, "ConfirmCharge");
        //            }
        //            logger.LogInformation(string.Format("ConfirmCharge finished, SerialCard: {0}, refNo: {1}", serial, refNo));
        //#else
        //            result.IsSuccess = true;
        //#endif
        //            return result;
        //        }

        //        public ActionResult ReleaseCharge(string serial, string clientIP)
        //        {
        //            ActionResult result = new ActionResult();
        //#if (Pasargad || Test)
        //            try
        //            {
        //                logger.LogInformation(string.Format("ReleaseCharge, SerialCard: {0} , clientIP:{1}", serial, clientIP));
        //                ClientAuth();

        //                //result = SwitchService.ReleaseCharge(serial);
        //            #region Calling from 104
        //                var sWInternalSrvResult = GWConnectionFactory.GetSWInternalSrvCon().ReleaseCharge(serial, clientIP);

        //                result.IsSuccess = sWInternalSrvResult.IsSuccess;
        //                result.ObjArray = sWInternalSrvResult.ObjArray;
        //                result.ResultData = sWInternalSrvResult.ResultData;
        //                result.Message = sWInternalSrvResult.Message;

        //                logger.LogInformation(string.Format(
        //                                "SWInternalSrv.SwitchServices().ReleaseCharge finished. Issuccess:{0} , ResultData:{1} , Message:{2}",
        //                                sWInternalSrvResult.IsSuccess, sWInternalSrvResult.ResultData, sWInternalSrvResult.Message));

        //            #endregion
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                 logger.LogWarning(ex, "ReleaseCharge");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("SerialCard", serial);
        //                logger.LogError(ex, "ReleaseCharge");
        //            }
        //            logger.LogInformation(string.Format("ReleaseCharge finished, SerialCard: {0}", serial));
        //#else
        //            result.IsSuccess = true;
        //#endif
        //            return result;
        //        }

        //        public ActionResult GetChargeStatus(string serial, string clientIP)
        //        {
        //            ActionResult result = new ActionResult();
        //#if (Pasargad || Test || Debug)
        //            try
        //            {
        //                logger.LogInformation(string.Format("GetChargeStatus, SerialCard: {0} , clientIP:{1}", serial, clientIP));
        //                ClientAuth();

        //                //result = SwitchService.GetChargeStatus(serial);
        //            #region Calling from 104
        //                var sWInternalSrvResult = GWConnectionFactory.GetSWInternalSrvCon().GetChargeStatus(serial, clientIP);

        //                result.IsSuccess = sWInternalSrvResult.IsSuccess;
        //                result.ObjArray = sWInternalSrvResult.ObjArray;
        //                result.ResultData = sWInternalSrvResult.ResultData;
        //                result.Message = sWInternalSrvResult.Message;

        //                logger.LogInformation(string.Format(
        //                                "SWInternalSrv.SwitchServices().GetChargeStatus finished. Issuccess:{0} , ResultData:{1} , Message:{2}",
        //                                sWInternalSrvResult.IsSuccess, sWInternalSrvResult.ResultData, sWInternalSrvResult.Message));

        //            #endregion
        //            }
        //            catch (LocalException ex)
        //            {
        //                result = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                 logger.LogWarning(ex, "GetChargeStatus");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("SerialCard", serial);
        //                logger.LogError(ex, "GetChargeStatus");
        //            }
        //            logger.LogInformation(string.Format("GetChargeStatus finished, SerialCard: {0}", serial));
        //#else
        //            result.IsSuccess = true;
        //#endif
        //            return result;
        //        }

        //        public ActionResult GetInvoiceCardSerial(long invoiceUID, string clientIP)
        //        {
        //            var result = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation(string.Format("try to  GetInvoiceCardSerial invoiceUID:{0} , clientIP:{1} ", invoiceUID, clientIP));

        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);
        //                ClientAuth();

        //                var extChargeCard = db.ExternalChargeCardRequests.FirstOrDefault(a => a.InvoiceUID == invoiceUID);

        //                if (extChargeCard == null) throw new LocalException("Invoice not found", MessageText.INVOICE_NOT_FIND);
        //                result.ResultData = extChargeCard.CardSerial;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetInvoiceCardSerial");
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex, "GetInvoiceCardSerial");
        //            }
        //            return result;
        //        }

        //        public ActionResult PayvandPortalRegisterCard(string mobile, string cardNumber)
        //        {
        //            ActionResult payvandResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalRegisterCard, Mobile: {0}, CardNumber: {1}", mobile, cardNumber.ToCardNumDisplayFormat()));

        //                ClientAuth();

        //                payvandResult = PayvandPortal.PayvandRegisterCard(mobile, cardNumber);
        //                if (payvandResult == null) throw new LocalException("Mobile number is wrong or not exists", MessageText.INVALID_DATA, "MobileNumber", mobile);
        //                payTransaction = new PayvandTransaction
        //                {
        //                    SeqCounter = payvandResult.SeqNumber,
        //                    TransKind = (int)payvandOperation.register,
        //                    OldMobileNumber = mobile,
        //                    OldCardNumber = cardNumber,
        //                    rsCode = (payvandResult.ResultData != null) ? Convert.ToInt16(payvandResult.ResultData) : (int)PayvandRSCode.Unkown,
        //                    TransactionDate = (payvandResult.TransDate != null) ? Convert.ToDateTime(payvandResult.TransDate) : Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
        //                    GUID = payvandResult.RefrenceNumber
        //                };
        //                db.PayvandTransactions.InsertOnSubmit(payTransaction);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandResult = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "PayvandPortalRegisterCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                ex.Data.SafeAdd("cardNumber", cardNumber.ToCardNumDisplayFormat());
        //                logger.LogError(ex, "PayvandPortalRegisterCard");
        //            }
        //            logger.LogInformation("PayvandPortalRegisterCard finish");
        //            return payvandResult;
        //        }

        //        public ActionResult PayvandPortalGetCard(string mobile)
        //        {
        //            ActionResult payvandResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();
        //            string data = "";
        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalGetCard, Mobile: {0}", mobile));

        //                ClientAuth();
        //                payvandResult = PayvandPortal.PayvandGetCard(mobile);
        //                if (payvandResult == null) throw new LocalException("Mobile number is wrong or not exists", MessageText.INVALID_DATA, "MobileNumber", mobile);
        //                payTransaction = new PayvandTransaction
        //                {
        //                    SeqCounter = payvandResult.SeqNumber,
        //                    TransKind = (int)payvandOperation.get,
        //                    OldMobileNumber = mobile,
        //                    rsCode = (payvandResult.ResultData != null) ? Convert.ToInt16(payvandResult.ResultData) : (int)PayvandRSCode.Unkown,
        //                    TransactionDate = (payvandResult.TransDate != null) ? Convert.ToDateTime(payvandResult.TransDate) : Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
        //                    GUID = payvandResult.RefrenceNumber,
        //                    Data = payvandResult.ObjArray != null ? (payvandResult.ObjArray[0] != null) ? payvandResult.ObjArray[0].ToSafeString() : "" : ""
        //                };


        //                db.PayvandTransactions.InsertOnSubmit(payTransaction);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandResult.IsSuccess = false;
        //                payvandResult.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "PayvandPortalGetCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                logger.LogError(ex, "PayvandPortalGetCard");
        //            }
        //            logger.LogInformation("PayvandPortalGetCard finish");
        //            return payvandResult;
        //        }

        //        public ActionResult PayvandPortalEditCard(string newMobile, string oldMobile, string oldCardNumber, string newCardNumber)
        //        {
        //            ActionResult payvandEditResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();
        //            string newCards = "";

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalEditCard, Mobile: {0}, newMobileNumber: {1}, oldCardNumber: {2}, newCardNumber: {3}", oldMobile, newMobile, oldCardNumber.ToCardNumDisplayFormat(), newCardNumber.ToCardNumDisplayFormat()));

        //                ClientAuth();
        //                var payvandGetResult = PayvandPortalGetCard(oldMobile).ResultLists;
        //                if (payvandGetResult == null) throw new LocalException("Mobile number is wrong or not exists", MessageText.INVALID_DATA, "MobileNumber", oldMobile);

        //                List<string> lisOfCardNumber = new List<string>();

        //                foreach (DataRow row in payvandGetResult.Tables[0].Rows)
        //                {
        //                    lisOfCardNumber.Add(row["cardNumber"].ToString());
        //                }

        //                var cardNumberList = lisOfCardNumber.ToArray();

        //                if (!string.IsNullOrEmpty(newCardNumber) && (cardNumberList.Contains(newCardNumber))) throw new LocalException("CardNumber already exists", MessageText.DUPLICATE_CARDNUMBER, "MobileNumber", oldMobile, "newCardNumber", newCardNumber.ToCardNumDisplayFormat());
        //                if (!string.IsNullOrEmpty(oldCardNumber) && !(cardNumberList.Contains(oldCardNumber))) throw new LocalException("CardNumber does not exists", MessageText.INVALID_CARD_REQUESTED, "MobileNumber", oldMobile, "OldCardNumber", oldCardNumber.ToCardNumDisplayFormat());
        //                if ((!string.IsNullOrEmpty(oldCardNumber)) && (string.IsNullOrEmpty(newCardNumber)) && (string.IsNullOrEmpty(newMobile)) && (cardNumberList.Length == 1)) throw new LocalException("Just one CardNumber register one payvand can't delete", MessageText.JUST_ONE_CARD_ADD_CANNOT_DELETE, "MobileNumber", oldMobile, "OldCardNumber", oldCardNumber.ToCardNumDisplayFormat());

        //                if (!string.IsNullOrEmpty(newMobile))
        //                    for (int i = 0; i < cardNumberList.Length; i++)
        //                        newCards += cardNumberList[i] + ",";

        //                if (!string.IsNullOrEmpty(oldCardNumber))
        //                {
        //                    newMobile = oldMobile;
        //                    int i = cardNumberList.ToList().IndexOf(oldCardNumber);
        //                    List<string> lst = lisOfCardNumber;
        //                    lst.RemoveAt(i);
        //                    cardNumberList = lst.ToArray();
        //                }

        //                if (!string.IsNullOrEmpty(newCardNumber))
        //                {
        //                    newMobile = oldMobile;
        //                    string[] newCard2 = new string[1] { newCardNumber };

        //                    cardNumberList = lisOfCardNumber.Concat(newCard2).ToArray();
        //                }

        //                for (int i = 0; i < cardNumberList.Length; i++)
        //                {
        //                    newCards += string.Format("{0},", Convert.ToString(cardNumberList[i]));
        //                }
        //                newCards = newCards.Substring(0, newCards.Length - 1);

        //                payvandEditResult = PayvandPortal.PayvandEditCard(newMobile, oldMobile, newCards);

        //                /////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test
        //                #region forTestSuccess

        //                //string rsCodeAndEncrypteData = "00";
        //                //Int16 res = Convert.ToInt16(rsCodeAndEncrypteData);
        //                //payvandEditResult.IsSuccess = true;
        //                //payvandEditResult.SeqNumber = (int)payvandEditResult.SeqNumber;
        //                //payvandEditResult.Message = CommonUtility.GetEnumDescription<PayvandRSCode>(((PayvandRSCode)res).ToString());

        //                #endregion
        //                //
        //                //#region forTestUnsuccess
        //                //
        //                //string rsCodeAndEncrypteDataU = "13";
        //                //Int16 resU = Convert.ToInt16(rsCodeAndEncrypteDataU);
        //                //payvandEditResult.IsSuccess = false;
        //                //payvandEditResult.SeqNumber = (int)payvandEditResult.SeqNumber;
        //                //payvandEditResult.Message = Fanap.IPG.Common.CommonUtility.GetEnumDescription<PayvandRSCode>(((PayvandRSCode)resU).ToString());
        //                //
        //                //#endregion
        //                /////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test/////For Test


        //                //if (payvandEditResult == null) throw new LocalException("Mobile number is wrong or not exists", MessageText.INVALID_DATA, "MobileNumber", mobile);


        //                payTransaction = new PayvandTransaction
        //                {
        //                    TransKind = (int)payvandOperation.edit,
        //                    OldMobileNumber = oldMobile,
        //                    NewMobileNumber = newMobile,
        //                    OldCardNumber = oldCardNumber,
        //                    NewCardNumber = newCardNumber,
        //                    SeqCounter = payvandEditResult.SeqNumber,
        //                    rsCode = (payvandEditResult.ResultData != null) ? Convert.ToInt16(payvandEditResult.ResultData) : (int)PayvandRSCode.Unkown,
        //                    TransactionDate = (payvandEditResult.TransDate != null) ? Convert.ToDateTime(payvandEditResult.TransDate) : Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
        //                    GUID = payvandEditResult.RefrenceNumber
        //                };

        //                db.PayvandTransactions.InsertOnSubmit(payTransaction);
        //                db.SubmitChanges();

        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandEditResult.IsSuccess = false;
        //                payvandEditResult.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "PayvandPortalEditCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("Mobile", oldMobile);
        //                ex.Data.SafeAdd("newMobile", newMobile);
        //                ex.Data.SafeAdd("oldCardNumber", oldCardNumber.ToCardNumDisplayFormat());
        //                ex.Data.SafeAdd("newCardNumber", newCardNumber.ToCardNumDisplayFormat());
        //                logger.LogError(ex, "PayvandPortalEditCard");
        //            }

        //            logger.LogInformation("PayvandPortalEditCard finish");
        //            return payvandEditResult;
        //        }

        //        public ActionResult PayvandPortalDeleteUser(string mobile)
        //        {
        //            ActionResult payvandResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalDeleteUser, Mobile: {0}", mobile));

        //                ClientAuth();
        //                payvandResult = PayvandPortal.PayvandDeleteUser(mobile);
        //                if (payvandResult == null) throw new LocalException("Mobile number is wrong or not exists", MessageText.INVALID_DATA, "MobileNumber", mobile);

        //                payTransaction = new PayvandTransaction
        //                {
        //                    SeqCounter = payvandResult.SeqNumber,
        //                    TransKind = (int)payvandOperation.delete,
        //                    OldMobileNumber = mobile,
        //                    rsCode = (payvandResult.ResultData != null) ? Convert.ToInt16(payvandResult.ResultData) : (int)PayvandRSCode.Unkown,
        //                    TransactionDate = (payvandResult.TransDate != null) ? Convert.ToDateTime(payvandResult.TransDate) : Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
        //                    GUID = payvandResult.RefrenceNumber
        //                };

        //                db.PayvandTransactions.InsertOnSubmit(payTransaction);
        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandResult = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "PayvandPortalDeleteUser");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                logger.LogError(ex, "PayvandPortalDeleteUser");
        //            }

        //            logger.LogInformation("PayvandPortalDeleteUser finish");
        //            return payvandResult;
        //        }

        //        public ActionResult PayvandPortalGetShaparakCardList(string mobile)
        //        {
        //            ActionResult payvandResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();
        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalGetShaparakCardList, Mobile: {0}", mobile));
        //                ClientAuth();
        //                ShaparakPayvandService.ShaparakPayvandService shaparakPayvandService = GWConnectionFactory.GetShaparakPayvandServiceCon();
        //                var pResult = shaparakPayvandService.GetCardList(mobile);
        //                logger.LogInformation($"PayvandPortalGetShaparakCardList from Payvand : {pResult.ToNewtonSoftJson()}");
        //                JavaScriptSerializer js = new JavaScriptSerializer();
        //                if (!pResult.IsSuccess)
        //                {
        //                    logger.LogInformation("No CardList");
        //                    payvandResult.ResultData = "";
        //                    payvandResult.IsSuccess = pResult.IsSuccess;
        //                    payvandResult.Message = pResult.Message;
        //                    payvandResult.RefrenceNumber = pResult.RefrenceNumber;
        //                    payvandResult.SeqNumber = pResult.SeqNumber;
        //                }
        //                else
        //                {
        //                    payvandResult.ResultData = js.Deserialize<List<Fanap.IPG.Common.InfoObject.CardOnMobEmail>>(pResult.ResultData.ToSafeString());
        //                    payvandResult.IsSuccess = pResult.IsSuccess;
        //                    payvandResult.Message = pResult.Message;
        //                    payvandResult.RefrenceNumber = pResult.RefrenceNumber;
        //                    payvandResult.SeqNumber = pResult.SeqNumber;
        //                }



        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandResult = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "PayvandPortalGetShaparakCardList");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                logger.LogError(ex, "PayvandPortalGetShaparakCardList");
        //            }

        //            logger.LogInformation("PayvandPortalGetShaparakCardList finish");
        //            return payvandResult;
        //        }

        //        public ActionResult PayvandPortalGetShaparakCard(string mobile, int payvandOrderNumber)
        //        {
        //            ActionResult payvandResult = new ActionResult();
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            PayvandTransaction payTransaction = new PayvandTransaction();

        //            try
        //            {
        //                logger.LogInformation(string.Format("Try to PayvandPortalGetShaparakCard, Mobile: {0},payvandOrderNumber : {1}", mobile, payvandOrderNumber));

        //                ClientAuth();
        //                ShaparakPayvandService.ShaparakPayvandService shaparakPayvandService = GWConnectionFactory.GetShaparakPayvandServiceCon();
        //                var pResult = shaparakPayvandService.GetSpecificCard(mobile, payvandOrderNumber);
        //                logger.LogInformation($"GetSpecificCard from Payvand : {pResult.ToNewtonSoftJson()}");
        //                if (!pResult.IsSuccess)
        //                {
        //                    logger.LogInformation("No Specific Card Number");
        //                    payvandResult.ResultData = "";
        //                    payvandResult.IsSuccess = pResult.IsSuccess;
        //                    payvandResult.Message = pResult.Message;
        //                    payvandResult.RefrenceNumber = pResult.RefrenceNumber;
        //                    payvandResult.SeqNumber = pResult.SeqNumber;
        //                }
        //                else
        //                {
        //                    payvandResult.ResultData = pResult.ResultData;// js.Deserialize<List<Fanap.IPG.Common.InfoObject.CardOnMob>>(pResult.ResultData.ToSafeString());
        //                    payvandResult.IsSuccess = pResult.IsSuccess;
        //                    payvandResult.Message = pResult.Message;
        //                    payvandResult.RefrenceNumber = pResult.RefrenceNumber;
        //                    payvandResult.SeqNumber = pResult.SeqNumber;
        //                }

        //            }
        //            catch (LocalException ex)
        //            {
        //                payvandResult = new ActionResult { IsSuccess = false, Message = ex.ResultMessage };
        //                logger.LogWarning(ex, "PayvandPortalGetShaparakCard");
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                logger.LogError(ex, "PayvandPortalGetShaparakCard");
        //            }

        //            logger.LogInformation("PayvandPortalGetShaparakCard finish");
        //            return payvandResult;
        //        }

        //        public ActionResult GetConversionRate(int srcCurrency, int destCurrency, string clientIP)
        //        {
        //            var result = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation(string.Format("try to  GetConversionRate srcCurrency:{0} , destCurrency:{1}", srcCurrency, destCurrency));

        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);
        //                ClientAuth();

        //                var curRate = db.CurrencyRates.SingleOrDefault(a => a.SourceCurrency == srcCurrency && a.DestinationCurrency == destCurrency);

        //                if (curRate == null) throw new LocalException("src or dest currency not found", MessageText.INVALID_DATA, "srcCurrency", srcCurrency, "destCurrency", destCurrency);
        //                result.ResultData = curRate.ConversionRate;
        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex, "GetConversionRate");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "GetConversionRate");
        //            }

        //            return result;
        //        }

        //        public ActionResult GetShaparakInsuredPersonName(string billId, string payId)
        //        {
        //            var insuranceSevices = GWConnectionFactory.GetInsuranceServicesCon();
        //            ActionResult result = new ActionResult();
        //            InsuranceSevices.ActionResult serviceResult = new InsuranceSevices.ActionResult();
        //            bool errorFromInput = false;
        //            try
        //            {
        //                ClientAuth();
        //                if (billId.Length > Settings.BillIdMaxLength || payId.Length > Settings.PayIdMaxLength)
        //                {
        //                    errorFromInput = true;
        //                    throw new LocalException("billID or payId is more than 13 digits", MessageText.INVALID_DATA);
        //                }


        //                if (string.IsNullOrEmpty(billId))
        //                {
        //                    errorFromInput = true;
        //                    throw new LocalException("billId is Null", MessageText.INVALID_BILLIDENTIFICATION, MessageResult.IncorrectBillPayId);
        //                }
        //                if (string.IsNullOrEmpty(payId))
        //                {
        //                    errorFromInput = true;
        //                    throw new LocalException("payId is Null", MessageText.INVALID_PAYMENTIDENTIFICATION, MessageResult.IncorrectBillPayId);
        //                }


        //                if (!Utility.IsInsurancePayment(billId))
        //                {
        //                    logger.LogInformation("not fit in InsuredPayment format");
        //                    errorFromInput = true;
        //                    result.IsSuccess = false;
        //                    result.Message = MessageText.INVALID_BILLIDENTIFICATION;
        //                    result.Result = MessageResult.IncorrectBillPayId;
        //                    return result;
        //                    //throw new LocalException("not fit in InsuredPayment format", MessageText.INVALID_BILLIDENTIFICATION, MessageResult.IncorrectBillPayId);
        //                }




        //                if (Utility.CheckDigitVerification(billId))
        //                {
        //                    if (Utility.CheckDigitVerification(payId.Substring(0, payId.Length - 1)))
        //                    {
        //                        if (!Utility.CheckDigitVerification(long.Parse(billId) + long.Parse(payId).ToString()))
        //                        {
        //                            errorFromInput = true;
        //                            throw new LocalException("CheckDigitVerification result is false", MessageText.INVALID_BILLIDENTIFICATION, MessageResult.IncorrectBillPayId);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        errorFromInput = true;
        //                        throw new LocalException("CheckDigitVerification result is false", MessageText.INVALID_PAYMENTIDENTIFICATION, MessageResult.IncorrectBillPayId);
        //                    }
        //                }
        //                else
        //                {
        //                    errorFromInput = true;
        //                    throw new LocalException("CheckDigitVerification result is false", MessageText.INVALID_BILLIDENTIFICATION);
        //                }


        //#if (Test)
        //                //    result.IsSuccess = true;
        //                //    result.ResultData = "علیرضا ماسالی";
        //                //    
        //#else
        //                serviceResult = insuranceSevices.GetInsuredPersonName(billId, payId);
        //                if (serviceResult == null) throw new LocalException("GetShaparakInsuredPersonName result is null", MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, MessageText.SWITCH_DOSE_NOT_ANSWER);

        //                result.IsSuccess = serviceResult.IsSuccess;

        //                if (result.IsSuccess)
        //                    result.ResultData = serviceResult.ResultData.ToSafeString();
        //                else
        //                    result.Message = serviceResult.Message;
        //#endif
        //            }
        //            catch (WebException ex)
        //            {
        //                if (ex.Status == WebExceptionStatus.Timeout)
        //                {
        //                    result.IsSuccess = false;
        //                    ex.Data.SafeAdd("billId", billId);
        //                    ex.Data.SafeAdd("payId", payId);
        //                    result.Message = MessageText.SWITCH_DOSE_NOT_ANSWER;
        //                    logger.LogError(ex, "GetShaparakInsuredPersonName TimeoutException");
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("billId", billId);
        //                ex.Data.SafeAdd("payId", payId);

        //                if (serviceResult != null)
        //                    result.Message = serviceResult.Message;

        //                if (errorFromInput)
        //                {
        //                    result.Message = ex.ResultMessage;
        //                    result.Result = ex.ResultCode;
        //                }



        //                logger.LogWarning(ex, "GetShaparakInsuredPersonName LocalException");
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                ex.Data.SafeAdd("billId", billId);
        //                ex.Data.SafeAdd("payId", payId);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex, "GetShaparakInsuredPersonName Exception");
        //            }


        //            return result;
        //        }

        //        public ActionResult GetCardNumbersFromMobileNumber(string mobile)
        //        {
        //            logger.LogInformation(string.Format("GetCardNumbersFromMobileNumber Mobile : {0}", mobile));
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                ClientAuth();
        //                ActionResult resultOfShaparak = new ActionResult();
        //                ActionResult resultOfPayvand = new ActionResult();

        //                resultOfShaparak = GetCardNumbersFromShaparak(mobile);
        //                if (Settings.EnableGetCardFormPayvand)
        //                    resultOfPayvand = PayvandPortalGetShaparakCardList(mobile);

        //                if (!resultOfShaparak.IsSuccess)
        //                    logger.LogWarning("GetCardNumbersFromShaparak was unSuccessfull");

        //                if (!resultOfPayvand.IsSuccess)
        //                    logger.LogWarning("GetCardList From Payvand-PSP was unSuccessfull");

        //                List<CardOnMobEmail> shaparakCards = new List<CardOnMobEmail>();
        //                List<CardOnMobEmail> payvandCards = new List<CardOnMobEmail>();
        //                shaparakCards = (List<CardOnMobEmail>)resultOfShaparak.ResultData;
        //                if (resultOfPayvand.IsSuccess)
        //                    payvandCards = (List<CardOnMobEmail>)resultOfPayvand.ResultData;


        //                List<CardOnMobEmail> cards = new List<CardOnMobEmail>();
        //                if (shaparakCards == null && payvandCards == null)
        //                    throw new LocalException("No data from Payvand and ShaparakDb", MessageText.INVALID_DATA);

        //                if (shaparakCards != null && payvandCards == null)
        //                {
        //                    cards = shaparakCards;
        //                }

        //                if (shaparakCards == null && payvandCards != null)
        //                {
        //                    cards = payvandCards;
        //                }

        //                if (shaparakCards != null && payvandCards != null)
        //                {

        //                    foreach (var payvandCard in payvandCards)
        //                    {

        //                        var item = shaparakCards.SingleOrDefault(e => e.MaskedCardNumber == payvandCard.MaskedCardNumber);
        //                        if (item != null)
        //                        {
        //                            if (item.IsDeleted)
        //                            {
        //                                shaparakCards.Remove(item);
        //                            }
        //                            else//if(!(item.IsDeleted))
        //                            {
        //                                cards.Add(item);
        //                                shaparakCards.Remove(item);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            cards.Add(payvandCard);
        //                        }
        //                    }
        //                    cards.AddRange(shaparakCards);
        //                    cards = cards.ToList().Where(e => !e.IsDeleted).ToList();

        //                }

        //                result.ResultData = cards.ToJson();
        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd(mobile, "mobile");
        //                logger.LogError(ex, " Error on GetCardNumbersFromMobileNumber");
        //            }
        //            logger.LogInformation("GetCardNumbersFromMobileNumber Finish MerchantSuccessfully");

        //            return result;
        //        }

        //        public ActionResult GetEmailsFromMobileNumber(string mobile)
        //        {
        //            logger.LogInformation(string.Format("start of GetEmailsFromMobileNumber. mobile:{0}", mobile));
        //            var result = new ActionResult();

        //            try
        //            {
        //                ClientAuth();
        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);
        //                var mob = db.Mobiles.SingleOrDefault(a => a.MobileNumber == mobile);

        //                if (mob == null)
        //                    throw new LocalException("mobile not found", MessageText.INVALID_DATA);

        //                var emails = db.Emails.Where(a => a.MobileId == mob.id).Select(a => new KeyValuePair<long, string>(a.Id, a.Mail)).Distinct().ToList();
        //                if (emails.Any())
        //                {
        //                    result.ResultLists = new DataSet();
        //                    result.ResultLists.Tables.Add(emails.AsDataTable());
        //                    result.IsSuccess = true;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        public ActionResult GetCardNumbersFromShaparak(string mobile)
        //        {

        //            logger.LogInformation(string.Format("GetCardNumbersFromShaparak Mobile : {0}", mobile));
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                if (selectedMobile != null)
        //                {
        //                    long mobileId = selectedMobile.id;
        //                    var hasheCards = (from com in db.CardOnMobileEmails
        //                                      join em in db.Emails
        //                                          on com.Email_Id equals em.Id into res
        //                                      from r in res.DefaultIfEmpty()
        //                                      where com.Mobile_Id == mobileId
        //                                      select new
        //                                      {
        //                                          MaskedCardNumber = com.MaskedCardNumber,
        //                                          CardNumber = com.CardNumber,
        //                                          ExpMonth = com.ExpMonth,
        //                                          ExpYear = com.ExpYear,
        //                                          CardType = (string.IsNullOrEmpty(com.ExpMonth) ? CardOnMobileType.WithOutExpDate : CardOnMobileType.WithExpDate),
        //                                          IsLatest = com.IsLatest,
        //                                          IsDefault = com.IsDefault,
        //                                          IsDeleted = com.IsDeleted,
        //                                          Mail = r.Mail
        //                                      }).ToList();
        //                    var cards = hasheCards.Select(e => new CardOnMobEmail()
        //                    {
        //                        MaskedCardNumber = e.MaskedCardNumber,
        //                        CardNumber = e.CardNumber.Decrypt3DES(),
        //                        ExpMonth = Cryptography.AesDecrypt(e.ExpMonth),
        //                        ExpYear = Cryptography.AesDecrypt(e.ExpYear),
        //                        CardType = (string.IsNullOrEmpty(Cryptography.AesDecrypt(e.ExpMonth)) ? CardOnMobileType.WithOutExpDate : CardOnMobileType.WithExpDate),
        //                        IsLatest = e.IsLatest,
        //                        IsDefault = e.IsDefault,
        //                        IsDeleted = e.IsDeleted,
        //                        Email = e.Mail
        //                    }).ToList();
        //                    result.ResultData = cards;
        //                }

        //                result.IsSuccess = true;

        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd(mobile, "mobile");

        //                result.IsSuccess = false;
        //                logger.LogError(ex, string.Format("Error on GetCardNumbersFromShaparak"));
        //            }
        //            logger.LogInformation(string.Format("Finish GetCardNumbersFromShaparak Successfully"));
        //            return result;
        //        }

        //        public ActionResult InsertCardOnMobileEmail(CardOnMobEmail card, string mobile, string email)
        //        {
        //            logger.LogInformation(string.Format("InsertCardOnMobile cardNumber : {0} , email:{1} ", card.CardNumber.ToCardNumDisplayFormat(), email));
        //            ActionResult result = new ActionResult();

        //            try
        //            {
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                long mobileId = 0;
        //                var selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);

        //                Email selectedEmail = null;

        //                if (email.ToSafeString() == string.Empty)
        //                    email = "0";

        //                selectedEmail = db.Emails.SingleOrDefault(e => e.Mail == email);

        //                if (selectedMobile == null)
        //                {
        //                    var actionResult = InsertMobile(mobile);
        //                    result.IsSuccess = actionResult.IsSuccess;
        //                    if (result.IsSuccess)
        //                    {
        //                        selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                        mobileId = selectedMobile.id;
        //                    }
        //                    else
        //                        throw new LocalException("no mobile saved in database", MessageText.INVALID_DATA_CODE, actionResult.Result);


        //                    CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                    {
        //                        CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                        ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                        ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                        HashedCardNumber = card.CardNumber.ToHash512(),
        //                        MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                        Mobile_Id = mobileId,
        //                        IsDefault = false,
        //                        IsLatest = true,
        //                        Email_Id = selectedEmail.Id
        //                    };
        //                    InsertCardOnMobile(cardInfo);
        //                }
        //                else
        //                {
        //                    mobileId = selectedMobile.id;

        //                    var selectedCard = db.CardOnMobileEmails.SingleOrDefault(e => e.HashedCardNumber == card.CardNumber.ToHash512() && e.Mobile_Id == mobileId);
        //                    if (selectedCard == null)
        //                    {
        //                        logger.LogInformation("start inserting in CardOnMobile");
        //                        CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                        {
        //                            CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                            ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                            ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                            HashedCardNumber = card.CardNumber.ToHash512(),
        //                            MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                            IsLatest = card.IsLatest,
        //                            IsDefault = card.IsDefault,
        //                            IsDeleted = card.IsDeleted,
        //                            Mobile_Id = mobileId,
        //                            Email_Id = selectedEmail.Id
        //                        };
        //                        InsertCardOnMobile(cardInfo);
        //                    }
        //                    else
        //                    {
        //                        logger.LogInformation("start inserting Card for another mobile in CardOnMobile");
        //                        selectedCard.ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth);
        //                        selectedCard.ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear);
        //                        //selectedCard.IsDeleted = false;
        //                        //selectedCard.IsLatest = true;
        //                    }
        //                    db.SubmitChanges();
        //                    result.IsSuccess = true;
        //                }

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, string.Format("No Mobile in database"));
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd(card.CardNumber.ToCardNumDisplayFormat(), "cardNumber");
        //                ex.Data.SafeAdd(mobile, "mobile");
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                result.IsSuccess = false;
        //                logger.LogError(ex, string.Format("Error on InsertCardOnMobile"));
        //            }
        //            return result;
        //        }

        //        public ActionResult InsertMobile(string mobile)
        //        {
        //            logger.LogInformation(string.Format("InsertMobile mobile : {0}", mobile));
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                Mobile newMobile = new Mobile() { DateTime = DateTime.Now, MobileNumber = mobile };
        //                db.Mobiles.InsertOnSubmit(newMobile);
        //                db.SubmitChanges();
        //                result.ResultData = newMobile;
        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobile", mobile);
        //                result.IsSuccess = false;
        //                logger.LogError(ex);
        //            }
        //            logger.LogInformation($"InsertMobile Finished");
        //            return result;
        //        }

        //        public ActionResult CancelIssueGiftcardNew(long orgRefrenceNumber, string orgTransDate)
        //        {
        //            logger.LogInformation(string.Format("Try to CancelIssueGiftcard,refrenceNumber {0},transactionDate {1}", orgRefrenceNumber, orgTransDate));
        //            ActionResult result = new ActionResult();
        //            ActionResult reverseResult = new ActionResult(), cancelCardResult = new ActionResult();
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                GiftCardOrder order = db.GiftCardOrders.FirstOrDefault(c => c.ReferenceNumber == orgRefrenceNumber && c.TransactionDate == Convert.ToDateTime(orgTransDate));
        //                if (order == null)
        //                {
        //                    Transaction transaction = db.Transactions.FirstOrDefault(trans => trans.TransactionDate == Convert.ToDateTime(orgTransDate) && trans.ReferenceNumber == orgRefrenceNumber);

        //                    if (transaction == null)
        //                        transaction = db.Transactions.FirstOrDefault(trans => trans.TransactionDate == Convert.ToDateTime(orgTransDate) &&
        //                            trans.UnqReferenceNumber == orgRefrenceNumber.ToString());

        //                    if (transaction != null)
        //                    {
        //                        orgRefrenceNumber = transaction.ReferenceNumber;
        //                        order = db.GiftCardOrders.FirstOrDefault(c => c.ReferenceNumber == orgRefrenceNumber && c.TransactionDate == Convert.ToDateTime(orgTransDate));
        //                        logger.LogInformation("ReferenceNumber found in Transaction table");
        //                    }
        //                }

        //                if (order == null) throw new LocalException("GiftCardOrder not found", MessageText.INVALID_TRANSACTION, "refrenceNumber", orgRefrenceNumber, "transactionDate", orgTransDate);

        //                //if (DateTime.Now.Subtract(order.TransactionDate.Date).Days > 0)
        //                //    throw new LocalException("can not reverse transaction, invalid day", MessageText.REFUND_NOT_ALLOWED, "refrenceNumber", orgRefrenceNumber, "transactionDate", orgTransDate);

        //                long cmsCancelIssueRefNum = CacheManagerGiftCardNumber.Next();//Utility.GetNextGiftCardRefrenceNum();//Redis Change
        //                ActionResult cancelIssueCardResult = MBService.CancelIssueGiftCard(order.OrganizationCode, order.BranchCode,
        //                                                                                                    order.TermID, order.Amount, order.Count,
        //                                                                                                    cmsCancelIssueRefNum,
        //                                                                                                    DateTime.Now, order.CmsIssueRefNum,
        //                                                                                                    Convert.ToDateTime(orgTransDate));
        //                if (!cancelIssueCardResult.IsSuccess) throw new LocalException("CancelIssueGiftCard was not successfull", cancelIssueCardResult.Message, "refrenceNumber", orgRefrenceNumber);

        //                order.CmsCancelIssueRefNum = (int)cmsCancelIssueRefNum;
        //                order.OrderState = (int)GiftCardOrderState.Reversed;

        //                //decimal realAmount = (order.Amount + Settings.GiftCardComission) * order.Count;
        //                //reverseResult = SendReverse(orgRefrenceNumber, transaction.SeqCounter, Convert.ToDateTime(orgTransDate), transaction.CardNumber, terminal, (int)MessageCode.BillPayment, merchantID, terminalID, clientIP, realAmount, 0, track2, 0);
        //                //if (!reverseResult.IsSuccess)
        //                //{
        //                //    result.Message = reverseResult.Message;
        //                //    logger.LogError(string.Format("!!!!!!  Reverse was not successfull why ???!!, refrencenumber: {0},cmsrefnum: {1}", orgRefrenceNumber, order.CmsIssueRefNum));
        //                //}
        //                db.SubmitChanges();

        //                var giftCard = order.GiftCards.FirstOrDefault();
        //                //if (giftCard != null)
        //                //    UserManager.InsertLog(ActivityType.CancelIssueGiftCard, clientIP, string.Empty, giftCard.CardNumber, cancelIssueCardResult.IsSuccess, cancelIssueCardResult.Message, terminal, string.Format("{0}#{1}#{2}#{3}", reverseResult.IsSuccess, cmsCancelIssueRefNum, orgRefrenceNumber, orgTransDate));

        //                //result.RefrenceNumber = reverseResult.RefrenceNumber;
        //                //result.SeqNumber = reverseResult.SeqNumber;
        //                //result.TransDate = reverseResult.TransDate;
        //                logger.LogInformation("CancelIssueGiftcard was successfull");

        //                result.IsSuccess = true;

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex, "CancelIssueGiftcard");
        //            }
        //            catch (Exception ex)
        //            {
        //                //ex.Data.SafeAdd("ClientIP", clientIP);
        //                //ex.Data.SafeAdd("MTerminal", terminal);
        //                //ex.Data.SafeAdd("merchantcode", merchantID);
        //                ex.Data.SafeAdd("refrenceNumber", orgRefrenceNumber);
        //                ex.Data.SafeAdd("transactionDate", orgTransDate);
        //                //logger.LogInformation(string.Format("OnException==> cancelIssueCardresult is:{0},reverseResult is:{1}", cancelCardResult.IsSuccess, reverseResu));
        //                logger.LogError(ex, "CancelIssueGiftcard");
        //            }
        //            logger.LogInformation("CancelIssueGiftcard function is finished");
        //            return result;
        //        }

        //        private ActionResult InsertCardOnMobile(CardOnMobileEmail card)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                ClientAuth();
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                logger.LogInformation("start inserting in CardOnMobile");
        //                if (card.IsDefault)
        //                {
        //                    var defaultCards = db.CardOnMobileEmails.Where(a => a.IsDefault && a.Mobile_Id == card.Mobile_Id);
        //                    foreach (var item in defaultCards)
        //                        item.IsDefault = false;
        //                }

        //                if (card.Mobile_Id == 0)
        //                    card.Mobile = db.Mobiles.FirstOrDefault(a => a.MobileNumber == "0");

        //                db.CardOnMobileEmails.InsertOnSubmit(card);
        //                db.SubmitChanges();
        //                result.IsSuccess = true;
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }
        //            return result;
        //        }

        //        public ActionResult GetPayaInfo(string deposit, string referenceNumber)
        //        {
        //            return MBService.GetPayaInfo(deposit, referenceNumber);
        //        }

        //        //این متد فقط مربوط به قوامین است
        //        public ActionResult DoHotCard(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear,
        //            string email, string clientIP, ulong loadCard, ModernTerminal terminal,
        //            UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("DoHotCard Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber with request of" + clientIP + " started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;

        //            HotCardMessage hotCardMessage = null;
        //            HotCardRM responseMessage = null;
        //            try
        //            {
        //                ClientAuth();
        //                language.Set();
        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                hotCardMessage = new HotCardMessage()
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                responseMessage = (HotCardRM)MessageManager.Send(hotCardMessage);
        //                result.SeqNumber = hotCardMessage.SeqCounter;
        //                result.TransDate = hotCardMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(hotCardMessage.ReferenceNumber)) : hotCardMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(hotCardMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(hotCardMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)hotCardMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(hotCardMessage.TransactionDate),
        //                        SeqCounter = hotCardMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)hotCardMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)hotCardMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = hotCardMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)hotCardMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = hotCardMessage.MerchantCode,
        //                    TerminalCode = hotCardMessage.TerminalCode,
        //                    AppName = hotCardMessage.AppName,
        //                    PhoneNumber = hotCardMessage.CardHolderMobileNo
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", hotCardMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", hotCardMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", hotCardMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", hotCardMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "Adding HotCard Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = hotCardMessage.SeqCounter;
        //                    result.TransDate = hotCardMessage.TransactionDate;

        //                    var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                    var username = (user == null ? null : user.Username);
        //                    UserManager.InsertLog(ActivityType.HotCard, clientIP, username, cardnumber, result.IsSuccess, result.Message, terminal, null);
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);

        //            logger.LogInformation("HotCard Function for cardnumber " + cardnumber.ToCardNumDisplayFormat() + "  finished");
        //            return result;
        //        }


        //        public ActionResult ChangePreferredAccount(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string clientIP, ulong loadCard, int index, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("ChangePreferredAccount Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber with request of" + clientIP + ",index:" + index + " started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;

        //            PreferredAccountMessage preferredAccountMessage = null;
        //            PreferredAccountRM responseMessage = null;
        //            try
        //            {
        //                language.Set();
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                preferredAccountMessage = new PreferredAccountMessage()
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    Index = index,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                responseMessage = (PreferredAccountRM)MessageManager.Send(preferredAccountMessage);
        //                result.SeqNumber = preferredAccountMessage.SeqCounter;
        //                result.TransDate = preferredAccountMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(preferredAccountMessage.ReferenceNumber)) : preferredAccountMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(preferredAccountMessage.TransactionDate)
        //                                          ? MessageResult.NotSend
        //                                          : MessageResult.Null;

        //                //GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(preferredAccountMessage.TransactionDate))
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)preferredAccountMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(preferredAccountMessage.TransactionDate),
        //                        SeqCounter = preferredAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)preferredAccountMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)preferredAccountMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = preferredAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)preferredAccountMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = preferredAccountMessage.MerchantCode,
        //                    TerminalCode = preferredAccountMessage.TerminalCode,
        //                    AppName = preferredAccountMessage.AppName,
        //                    PhoneNumber = preferredAccountMessage.CardHolderMobileNo
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", preferredAccountMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", preferredAccountMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", preferredAccountMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", preferredAccountMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "ChangePreferredAccount Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = preferredAccountMessage.SeqCounter;
        //                    result.TransDate = preferredAccountMessage.TransactionDate;

        //                    var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                    var username = (user == null ? null : user.Username);
        //                    UserManager.InsertLog(ActivityType.PreferredAccount, clientIP, username, cardnumber, result.IsSuccess, result.Message, terminal, null);
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);

        //            logger.LogInformation("ChangePreferredAccount Function for cardnumber " + cardnumber.ToCardNumDisplayFormat() + "  finished");
        //            return result;
        //        }

        //        public ActionResult GetPreferableAccount(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string clientIP, ulong loadCard, ModernTerminal terminal, UiLanguages language = UiLanguages.Fa, string appName = null, string cardHolderMobileNo = null)
        //        {
        //            logger.LogInformation("GetPreferableAccount Function for " + cardnumber.ToCardNumDisplayFormat() + " cardnumber with request of" + clientIP + " started");
        //            ActionResult result = new ActionResult();
        //            bool loadCardResult;
        //            Transaction transaction = null;
        //            PreferableAccount preferableAccount = new PreferableAccount(); // db type name is PreferableAccount

        //            GetPreferableAccountMessage getPreferableAccountMessage = null;
        //            GetPreferableAccountRM responseMessage = null;
        //            try
        //            {
        //                language.Set();
        //                ClientAuth();

        //                if (!Utility.CheckCardValues(cardnumber, pin2, cvv2, expireMonth, expireYear, loadCard, false, 0, terminal)) throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, language), MessageResult.IncorrectCardNumber);
        //                if (loadCard != 0)
        //                {
        //                    loadCardResult = Utility.LoadCard(cardnumber, ref pin2, ref cvv2, ref expireMonth, ref expireYear, loadCard);
        //                    if (!loadCardResult) throw new LocalException("Exception in LoadCard Function", MessageText.GetMessageText(MessageText.UNKNOWN_ERROR_CODE, language), MessageResult.InternalError, "cardNumber", cardnumber.ToCardNumDisplayFormat());
        //                }

        //                getPreferableAccountMessage = new GetPreferableAccountMessage()
        //                {
        //                    CardNumber = cardnumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireMonth = expireMonth.ToString(),
        //                    ExpireYear = expireYear.ToString(),
        //                    IP = clientIP,
        //                    Email = email,
        //                    ModernTerminalType = terminal,
        //                    AppName = appName,
        //                    CardHolderMobileNo = cardHolderMobileNo
        //                };

        //                responseMessage = (GetPreferableAccountRM)MessageManager.Send(getPreferableAccountMessage);
        //                result.SeqNumber = getPreferableAccountMessage.SeqCounter;
        //                result.TransDate = getPreferableAccountMessage.TransactionDate;
        //                result.RefrenceNumber = responseMessage != null ? (responseMessage.UnqReferenceNumber.UnqIsNullOrEmpty(getPreferableAccountMessage.ReferenceNumber)) : getPreferableAccountMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                                    ? responseMessage.MainResult
        //                                    : string.IsNullOrEmpty(getPreferableAccountMessage.TransactionDate)
        //                                          ? MessageResult.NotSend : MessageResult.Null;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();

        //                if (!string.IsNullOrEmpty(getPreferableAccountMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getPreferableAccountMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(getPreferableAccountMessage.TransactionDate),
        //                        SeqCounter = getPreferableAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)getPreferableAccountMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };


        //                }
        //                else
        //                {
        //                    transaction = new Transaction(cardnumber)
        //                    {
        //                        ReferenceNumber = (int)getPreferableAccountMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = getPreferableAccountMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardnumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)getPreferableAccountMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = Settings.MyTerminalID,
        //                    };
        //                }

        //                var accounts = SerilizePreferableAccounts(responseMessage);

        //                preferableAccount = new PreferableAccount()
        //                {
        //                    ReferenceNumber = (int)getPreferableAccountMessage.ReferenceNumber,
        //                    TransactionDate = Convert.ToDateTime(getPreferableAccountMessage.TransactionDate),
        //                    Accounts = accounts
        //                };

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                db.PreferableAccounts.InsertOnSubmit(preferableAccount);
        //                Utility.SetTransactionToDB(transaction, null);

        //                db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Result = ex.ResultCode;
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                result.TransDate = DateTime.Now.ToString();
        //                logger.LogWarning(ex);
        //                return result;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (transaction != null)
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", transaction.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", transaction.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", transaction.SeqCounter);
        //                    ex.Data.SafeAdd("CardNumber", cardnumber.ToCardNumDisplayFormat());
        //                    ex.Data.SafeAdd("IsSuccess", transaction.IsSuccess);
        //                    ex.Data.SafeAdd("TransKind", transaction.TransKind);
        //                    ex.Data.SafeAdd("Result", (MessageResult)transaction.Result);
        //                    ex.Data.SafeAdd("Amount", transaction.Amount);
        //                    ex.Data.SafeAdd("ClinetIP", transaction.ClientIP);
        //                }
        //                else
        //                {
        //                    ex.Data.SafeAdd("ReferenceNumber", getPreferableAccountMessage.ReferenceNumber);
        //                    ex.Data.SafeAdd("TransactionDate", getPreferableAccountMessage.TransactionDate);
        //                    ex.Data.SafeAdd("SeqCounter", getPreferableAccountMessage.SeqCounter);
        //                    ex.Data.SafeAdd("Data", getPreferableAccountMessage.ToString());
        //                    ex.Data.SafeAdd("Result", (responseMessage != null) ? responseMessage.MainResult : MessageResult.Null);
        //                    ex.Data.SafeAdd("Amount", 0);
        //                    ex.Data.SafeAdd("ClinetIP", clientIP);
        //                }
        //                logger.LogError(ex, "GetPreferableAccount Transaction");
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (responseMessage.MainResult == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                    result.SeqNumber = getPreferableAccountMessage.SeqCounter;
        //                    result.TransDate = getPreferableAccountMessage.TransactionDate;

        //                    result.ResultLists = new DataSet();
        //                    result.ResultLists.Tables.Add(responseMessage.PreferAccounts.AsDataTable());

        //                    var user = CacheManagerSessionPool.GetSession(loadCard);//GetSession(loadCard);
        //                    var username = (user == null ? null : user.Username);
        //                    UserManager.InsertLog(ActivityType.GetPreferableAccount, clientIP, username, cardnumber, result.IsSuccess, result.Message, terminal, null);
        //                }
        //                else
        //                    result.Message = responseMessage.ResultMessage;
        //            }
        //            else
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, language);

        //            logger.LogInformation("GetPreferableAccount Function for cardnumber " + cardnumber.ToCardNumDisplayFormat() + "  finished");
        //            return result;
        //        }

        //        private static string SerilizePreferableAccounts(GetPreferableAccountRM responseMessage)
        //        {
        //            logger.LogInformation("try to SerilizePreferableAccounts");
        //            string result = "";

        //            try
        //            {
        //                if (responseMessage.PreferAccounts.Count > 0)
        //                {
        //                    var ser = new XmlSerializer(typeof(List<PreferAccount>));
        //                    var writer = new StringWriter();

        //                    ser.Serialize(writer, responseMessage.PreferAccounts);
        //                    result = writer.ToString().Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }

        //            logger.LogInformation("End of SerilizePreferableAccounts");
        //            return result;
        //        }

        //        public ActionResult ChangePreferredAccountByAccountNumber(string cardnumber, string pin2, string cvv2, int expireMonth, int expireYear, string email, string clientIP, string accountNumber, ModernTerminal terminal)
        //        {
        //            int index = -1;
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                var getPreferableAccountResult = GetPreferableAccount(cardnumber, pin2, cvv2, expireMonth, expireYear, email, clientIP, 0, terminal);
        //                if (!getPreferableAccountResult.IsSuccess) throw new LocalException("getPreferableAccountResult was not successful", MessageText.INVALID_DATA);

        //                var preferAccounts = getPreferableAccountResult.ResultLists.Tables[0];

        //                for (int i = 0; i < preferAccounts.Rows.Count; i++)
        //                {
        //                    if (preferAccounts.Rows[i]["AccountNumber"].ToString() == accountNumber)
        //                        index = i;
        //                }

        //                if (index == -1) throw new LocalException("account number not found", MessageText.WRONG_INPUT_PARAMETERS);

        //                result = ChangePreferredAccount(cardnumber, pin2, cvv2, expireMonth, expireYear, email, clientIP, 0, index, terminal);

        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        public ActionResult GiftCardSettlement(DateTime dueTime, bool doSettlement)
        //        {
        //            logger.LogInformation(string.Format("Try to GiftCardSettlement from dueTime: {0}  to Now and doSettlement: {1}.", dueTime, doSettlement));
        //            ActionResult result = new ActionResult();
        //            DataSet dataSet = new DataSet();
        //            DataTable dt = new DataTable();
        //            dt.Columns.Add("AllComission", typeof(decimal));
        //            dt.Columns.Add("Count", typeof(int));

        //            try
        //            {
        //                ClientAuth();

        //                decimal allComission = 0;
        //                int count = 0;

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var cardOrders = (from cardOrder in db.GiftCardOrders
        //                                  where cardOrder.TransactionDate < dueTime && cardOrder.OrderState == (int)GiftCardOrderState.Success && cardOrder.IsSettle == false && cardOrder.Comission > 0
        //                                  select cardOrder);

        //                foreach (var order in cardOrders)
        //                {
        //                    count++;
        //                    allComission += order.Comission;
        //                    if (doSettlement)
        //                        order.IsSettle = true;
        //                    logger.LogInformation(string.Format("order.transactiondate:{0}, order.commision: {1},allCommision: {2}", order.TransactionDate, order.Comission, allComission));
        //                }

        //                if (allComission > 0)
        //                {
        //                    if (doSettlement)
        //                    {
        //                        //s type of account or deposite find from format of the config string
        //                        ModernService.DocumentItem[] documentItems = new ModernService.DocumentItem[2];
        //                        documentItems[0] = new ModernService.DocumentItem { Amount = allComission, Comment = " کارمزد کارتهای هدیه خریداری شده تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = true, Number = Settings.GiftCardBillCompanyDepositNumber, Type = GetDocumentType(Settings.GiftCardBillCompanyDepositNumber) };
        //                        documentItems[1] = new ModernService.DocumentItem { Amount = allComission, Comment = " کارمزد کارتهای هدیه خریداری شده تا تاریخ " + Utility.ToFaDate(dueTime), IsDebtor = false, Number = Settings.GiftCardComissionAccount, Type = GetDocumentType(Settings.GiftCardComissionAccount) };

        //                        ActionResult mbServiceResult = MBService.IssueDocument("تصفیه کارمزد کارتهای هدیه", documentItems);
        //                        if (mbServiceResult.IsSuccess)
        //                        {
        //                            try
        //                            {
        //                                db.SubmitChanges();
        //                                result.IsSuccess = true;
        //                                result.Result = MessageResult.Success;
        //                                logger.LogInformation("giftCard settlment ws successfull");
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                result.IsSuccess = false;
        //                                result.Message = MessageText.UNKNOWN_ERROR;
        //                                foreach (var order in cardOrders)
        //                                    ex.Data.SafeAdd("SettelmentFailedList",
        //                                        string.Format("ReferenceNumber : {0},TransactionDate: {1}",
        //                                            order.ReferenceNumber, order.TransactionDate));
        //                                logger.LogError(ex, "GiftCardSettlement => db.SubmitChanges cannot update IsSettle for GiftCards.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            result.Message = mbServiceResult.Message;
        //                            result.IsSuccess = false;
        //                            logger.LogWarning(string.Format("GiftCardSettlement was not Successful MBSResult: {0}, dueTime: {1}, to Now", mbServiceResult.Message, dueTime));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        result.IsSuccess = true;
        //                        result.Result = MessageResult.Success;
        //                    }
        //                    DataRow dr = dt.NewRow();
        //                    dr["AllComission"] = allComission;
        //                    dr["Count"] = count;
        //                    logger.LogInformation(string.Format("GiftCardSettlment report: AllComission: {0}, count: {1} ", allComission, count));
        //                    dt.Rows.Add(dr);
        //                    dataSet.Tables.Add(dt);
        //                    result.ResultLists = dataSet;
        //                }
        //                else
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = MessageText.NO_SEARCH_RESULT;
        //                    result.Result = MessageResult.RecordNotFound;
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("dueTime", dueTime);
        //                ex.Data.SafeAdd("doSettlement", doSettlement);
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex);
        //            }
        //            logger.LogInformation(string.Format("GiftCardSettlement finished dueTime: {0} to Now and doSettlement: {1}", dueTime, doSettlement));
        //            return result;
        //        }

        //        public string GetTransactionState(string parameters)
        //        {
        //            logger.LogInformation("Start of GetTransactionState");
        //            var result = new JsonActionResult<TrxStateResult>();
        //            bool hasSuccessReverse = false;

        //            try
        //            {
        //                ClientAuth();

        //                var ps = parameters.JsonDeserialize<GetTrxStateParamsModel>();
        //                if (ps == null)
        //                    throw new LocalException("cannot deserilize input parameters.", Messages.InvalidData);

        //                logger.LogInformation(string.Format("Try to GetTransactionState. refNumber:{0},tranDate:{1}", ps.RefNumber, ps.TranDate));

        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);
        //                DateTime dt = Convert.ToDateTime(ps.TranDate, CultureInfo.InvariantCulture);

        //                var relatedTrx = (from t in db.Transactions
        //                                  where t.ReferenceNumber == ps.RefNumber && t.TransactionDate == dt
        //                                  select new
        //                                  {
        //                                      t.TransactionDate,
        //                                      t.ReferenceNumber,
        //                                      t.IsSuccess,
        //                                      t.TransKind
        //                                  }).FirstOrDefault();

        //                if (relatedTrx == null)
        //                    throw new LocalException("Transaction not found", Messages.TransactionNotFound);

        //                if (relatedTrx.IsSuccess == true)
        //                {
        //                    //var reverseMessageCode = GetReverseMessageCode((int) relatedTrx.TransKind);
        //                    var relatedReverseTrx = (from t in db.Transactions
        //                                             where t.ReferenceNumber == ps.RefNumber && t.TransKind == t.TransKind + 1000 && t.IsSuccess == true
        //                                             select new
        //                                             {
        //                                                 t.TransactionDate,
        //                                                 t.ReferenceNumber,
        //                                                 t.IsSuccess,
        //                                                 t.TransKind
        //                                             }).FirstOrDefault();

        //                    if (relatedReverseTrx != null)
        //                        hasSuccessReverse = true;
        //                }

        //                var finalTrxState = !hasSuccessReverse && (relatedTrx.IsSuccess ?? false);

        //                result.IsSuccess = true;
        //                result.IPGMessage = Messages.SuccessResult;
        //                result.RefNumber = relatedTrx.ReferenceNumber;
        //                result.TransDate = relatedTrx.TransactionDate.ToString(DefaultDateTimeFormat);
        //                result.ResultData = new TrxStateResult(Enum.Parse(typeof(MessageCode), relatedTrx.TransKind.ToString()).ToString(),
        //                    finalTrxState ? "Success" : "UnSuccess");
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //                logger.LogError(ex);
        //            }

        //            logger.LogInformation("end of GetTransactionState");
        //            if (result.IsSuccess)
        //                return new
        //                {
        //                    result.IsSuccess,
        //                    result.Message,
        //                    result.RsCode,
        //                    result.RefNumber,
        //                    result.TransDate,
        //                    result.ResultData
        //                }.ToJson();

        //            return new
        //            {
        //                result.IsSuccess,
        //                result.Message,
        //                result.RsCode,
        //            }.ToJson();


        //        }

        //        public string SetCardAsDefault(CardOnMobileEmail card, string mobile)
        //        {
        //            logger.LogInformation(string.Format("Start SetCardAsDefault cardNumber : {0} ,mobile :{1}.", card.CardNumber.ToCardNumDisplayFormat(), mobile));
        //            var result = new JsonActionResult();
        //            try
        //            {
        //                var db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                long mobileId = 0;

        //                Email selectedEmail = null;

        //                string email = "0";
        //                selectedEmail = db.Emails.SingleOrDefault(e => e.Mail == email);

        //                if (selectedMobile == null)
        //                {
        //                    logger.LogInformation("no mobile and no card");
        //                    var insertMobResult = InsertMobile(mobile);

        //                    if (insertMobResult.IsSuccess)
        //                    {
        //                        selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                        mobileId = selectedMobile.id;
        //                    }
        //                    else
        //                        throw new LocalException("no mobile saved in database", MessageText.INVALID_DATA_CODE, insertMobResult.Result);

        //                    CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                    {
        //                        CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                        ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                        ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                        HashedCardNumber = card.CardNumber.ToHash512(),
        //                        MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                        Mobile_Id = mobileId,
        //                        IsDefault = true,
        //                        IsLatest = false,
        //                        Email_Id = selectedEmail.Id
        //                    };
        //                    InsertCardOnMobile(cardInfo);
        //                }
        //                else
        //                {
        //                    CardOnMobileEmail selectedCard = db.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.HashedCardNumber == card.CardNumber.ToHash512());
        //                    mobileId = selectedMobile.id;
        //                    if (selectedCard == null)
        //                    {
        //                        var oldDefaultCard = db.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsDefault);
        //                        if (oldDefaultCard != null)
        //                            oldDefaultCard.IsDefault = false;
        //                        db.SubmitChanges();
        //                        CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                        {
        //                            CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                            ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                            ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                            HashedCardNumber = card.CardNumber.ToHash512(),
        //                            MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                            Mobile_Id = mobileId,
        //                            IsDefault = true,
        //                            IsLatest = false,
        //                            Email_Id = selectedEmail.Id
        //                        };
        //                        InsertCardOnMobile(cardInfo);
        //                    }
        //                    else if (selectedCard.IsDeleted)
        //                    {
        //                        var oldDefaultCard = db.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsDefault);
        //                        if (oldDefaultCard != null)
        //                            oldDefaultCard.IsDefault = false;

        //                        selectedCard.IsDefault = true;
        //                        selectedCard.IsDeleted = false;

        //                        db.SubmitChanges();
        //                    }
        //                    else if (!selectedCard.IsDefault)
        //                    {//set card To default
        //                        var oldDefaultCard = db.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsDefault);
        //                        if (oldDefaultCard != null)
        //                            oldDefaultCard.IsDefault = false;
        //                        selectedCard.IsDefault = true;
        //                        db.SubmitChanges();
        //                    }
        //                    else
        //                    {//set IsDefault to false , if only user click on card with Yellow Star
        //                        selectedCard.IsDefault = false;
        //                        db.SubmitChanges();
        //                    }
        //                }
        //                result.IsSuccess = true;
        //                result.IPGMessage = Messages.SuccessResult;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //            }
        //            logger.LogInformation("Finish SetCardAsDefault");
        //            return new
        //            {
        //                result.IsSuccess,
        //                result.Message,
        //                result.RsCode,
        //            }.ToJson();
        //        }

        //        public string SetCardAsLatestCard(CardOnMobileEmail card, string mobile, string email, bool saveIfDeleted, bool isFromMerchant)
        //        {
        //            logger.LogInformation(string.Format("Start SetCardAsLatestCard cardNumber : {0} ,mobile :{1}.", card.CardNumber.ToCardNumDisplayFormat(), mobile));
        //            JsonActionResult result = new JsonActionResult();
        //            try
        //            {
        //                var dc = ConnectionFactory.GetDBCon();
        //                var selectedMobile = dc.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);

        //                Mobile mob = null;
        //                Email selectedEmail = null;
        //                if (string.IsNullOrEmpty(mobile))
        //                    mob = dc.Mobiles.SingleOrDefault(a => a.MobileNumber == "0");
        //                else
        //                    mob = dc.Mobiles.SingleOrDefault(a => a.MobileNumber == mobile);

        //                Int64 mobileId = 0;

        //                if (string.IsNullOrEmpty(mobile) && !string.IsNullOrEmpty(email)) //موبایل ارسال نشده ، ایمیل ارسال شده یا کاربر وارد کرده
        //                {
        //                    logger.LogInformation("mobile is empty, email has been filled.");

        //                    CardOnMobileEmail cardOnMobileEmail = new CardOnMobileEmail()
        //                    {
        //                        CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                        ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                        ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                        HashedCardNumber = card.CardNumber.ToHash512(),
        //                        MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                        IsDefault = false,
        //                        IsLatest = true,
        //                        Email_Id = GetDefaultEmailId()
        //                    };


        //                    selectedEmail = dc.Emails.FirstOrDefault(a => a.Mail == email);
        //                    if (selectedEmail != null) //قبلا وجود داشته
        //                        cardOnMobileEmail.Email_Id = selectedEmail.Id;
        //                    else //قبلا وجود نداشته
        //                    {
        //                        var saveEmailResult = SaveEmail(email, mob.MobileNumber, isFromMerchant);
        //                        if (saveEmailResult.IsSuccess)
        //                            cardOnMobileEmail.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                    }


        //                    InsertCardOnMobile(cardOnMobileEmail);
        //                }


        //                if (!string.IsNullOrEmpty(mobile) && selectedMobile == null) //موبایل ارسال شده و جدیده 
        //                {
        //                    logger.LogInformation("no mobile and no card");
        //                    var insertMobResult = InsertMobile(mobile);

        //                    if (insertMobResult.IsSuccess)
        //                    {
        //                        selectedMobile = dc.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                        mobileId = selectedMobile.id;
        //                    }
        //                    else
        //                        throw new LocalException("no mobile saved in database", MessageText.INVALID_DATA_CODE, insertMobResult.Result);


        //                    CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                    {
        //                        CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                        ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                        ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                        HashedCardNumber = card.CardNumber.ToHash512(),
        //                        MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                        Mobile_Id = mobileId,
        //                        IsDefault = false,
        //                        IsLatest = true,
        //                        Email_Id = GetDefaultEmailId()
        //                    };

        //                    if (email.ToSafeString() != string.Empty) //ایمیل ارسال شده
        //                    {
        //                        selectedEmail = dc.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobileId);
        //                        if (selectedEmail != null) //قبلا وجود داشته
        //                            cardInfo.Email_Id = selectedEmail.Id;
        //                        else //قبلا وجود نداشته
        //                        {
        //                            var saveEmailResult = SaveEmail(email, selectedMobile.MobileNumber, isFromMerchant);
        //                            if (saveEmailResult.IsSuccess)
        //                                cardInfo.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                        }
        //                    }

        //                    InsertCardOnMobile(cardInfo);
        //                }
        //                else if (!string.IsNullOrEmpty(mobile) && selectedMobile != null) //موبایل ارسال شده و قبلا ثبت شده
        //                {
        //                    CardOnMobileEmail selectedCardOnMobEmail = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.HashedCardNumber == card.CardNumber.ToHash512());
        //                    mobileId = selectedMobile.id;
        //                    if (selectedCardOnMobEmail == null) //کارت وارد شده توسط کاربر قبلا ثبت نشده
        //                    {
        //                        var oldLatestCard = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsLatest);
        //                        if (oldLatestCard != null)
        //                            oldLatestCard.IsLatest = false;
        //                        dc.SubmitChanges();

        //                        CardOnMobileEmail cardInfo = new CardOnMobileEmail()
        //                        {
        //                            CardNumber = Fanap.IPG.Common.Cryptography.EncryptTDES(card.CardNumber),
        //                            ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth),
        //                            ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear),
        //                            HashedCardNumber = card.CardNumber.ToHash512(),
        //                            MaskedCardNumber = card.CardNumber.ToCardNumDisplayFormat(),
        //                            Mobile_Id = mobileId,
        //                            IsDefault = false,
        //                            IsLatest = true,
        //                            Email_Id = GetDefaultEmailId()
        //                        };

        //                        if (email.ToSafeString() != string.Empty) //ایمیل ارسال شده
        //                        {
        //                            selectedEmail = dc.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobileId);
        //                            if (selectedEmail != null) //قبلا وجود داشته
        //                                cardInfo.Email_Id = selectedEmail.Id;
        //                            else //قبلا وجود نداشته
        //                            {
        //                                var saveEmailResult = SaveEmail(email, selectedMobile.MobileNumber, isFromMerchant);
        //                                if (saveEmailResult.IsSuccess)
        //                                    cardInfo.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                            }
        //                        }

        //                        InsertCardOnMobile(cardInfo);

        //                    }
        //                    else if (selectedCardOnMobEmail.IsDeleted && saveIfDeleted)
        //                    {
        //                        var oldLatestCard = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsLatest);

        //                        if (email.ToSafeString() != string.Empty) //ایمیل ارسال شده
        //                        {
        //                            selectedEmail = dc.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobileId);
        //                            if (selectedEmail != null) //قبلا وجود داشته
        //                                selectedCardOnMobEmail.Email_Id = selectedEmail.Id;
        //                            else //قبلا وجود نداشته
        //                            {
        //                                var saveEmailResult = SaveEmail(email, selectedMobile.MobileNumber, isFromMerchant);
        //                                if (saveEmailResult.IsSuccess)
        //                                    selectedCardOnMobEmail.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                            }
        //                        }

        //                        if (oldLatestCard != null)
        //                            oldLatestCard.IsLatest = false;
        //                        selectedCardOnMobEmail.IsLatest = true;

        //                        selectedCardOnMobEmail.IsDeleted = false;

        //                        selectedCardOnMobEmail.ExpMonth = String.IsNullOrEmpty(card.ExpMonth) ? "" : Cryptography.AesEncrypt(card.ExpMonth);
        //                        selectedCardOnMobEmail.ExpYear = String.IsNullOrEmpty(card.ExpYear) ? "" : Cryptography.AesEncrypt(card.ExpYear);
        //                        dc.SubmitChanges();
        //                    }
        //                    else if ((card.ExpYear != "" && card.ExpMonth != ""))
        //                    {
        //                        CardOnMobileEmail oldLatestCard;

        //                        if ((Cryptography.AesDecrypt(selectedCardOnMobEmail.ExpMonth) != card.ExpMonth || Cryptography.AesDecrypt(selectedCardOnMobEmail.ExpYear) != card.ExpYear))
        //                        {
        //                            oldLatestCard = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsLatest);

        //                            if (oldLatestCard != null)
        //                                oldLatestCard.IsLatest = false;
        //                            selectedCardOnMobEmail.IsLatest = true;
        //                            selectedCardOnMobEmail.ExpMonth = Cryptography.AesEncrypt(card.ExpMonth);
        //                            selectedCardOnMobEmail.ExpYear = Cryptography.AesEncrypt(card.ExpYear);
        //                        }
        //                        else
        //                        {
        //                            oldLatestCard = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsLatest);

        //                            if (oldLatestCard != null)
        //                                oldLatestCard.IsLatest = false;
        //                            selectedCardOnMobEmail.IsLatest = true;
        //                        }

        //                        if (email.ToSafeString() != string.Empty) //ایمیل ارسال شده
        //                        {
        //                            selectedEmail = dc.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobileId);
        //                            if (selectedEmail != null) //قبلا وجود داشته
        //                                selectedCardOnMobEmail.Email_Id = selectedEmail.Id;
        //                            else //قبلا وجود نداشته
        //                            {
        //                                var saveEmailResult = SaveEmail(email, selectedMobile.MobileNumber, isFromMerchant);
        //                                if (saveEmailResult.IsSuccess)
        //                                    selectedCardOnMobEmail.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                            }
        //                        }
        //                        dc.SubmitChanges();
        //                    }
        //                    else if (!selectedCardOnMobEmail.IsLatest)
        //                    {
        //                        var oldLatestCard = dc.CardOnMobileEmails.SingleOrDefault(e => e.Mobile_Id == selectedMobile.id && e.IsLatest);

        //                        if (email.ToSafeString() != string.Empty) //ایمیل ارسال شده
        //                        {
        //                            selectedEmail = dc.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobileId);
        //                            if (selectedEmail != null) //قبلا وجود داشته
        //                                selectedCardOnMobEmail.Email_Id = selectedEmail.Id;
        //                            else //قبلا وجود نداشته
        //                            {
        //                                var saveEmailResult = SaveEmail(email, selectedMobile.MobileNumber, isFromMerchant);
        //                                if (saveEmailResult.IsSuccess)
        //                                    selectedCardOnMobEmail.Email_Id = ((Email)saveEmailResult.ResultData).Id;
        //                            }
        //                        }

        //                        if (oldLatestCard != null)
        //                            oldLatestCard.IsLatest = false;
        //                        selectedCardOnMobEmail.IsLatest = true;
        //                        dc.SubmitChanges();
        //                    }
        //                }
        //                result.IsSuccess = true;
        //                result.ResultData = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //            }
        //            logger.LogInformation("Finish SetCardAsLatestCard");
        //            return new
        //            {
        //                result.IsSuccess,
        //                result.Message,
        //                result.RsCode,
        //                result.ResultData
        //            }.ToJson();
        //        }

        //        private long GetDefaultEmailId()
        //        {
        //            try
        //            {
        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);
        //                return db.Emails.SingleOrDefault(a => a.Mail == "0").Id;
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                throw;
        //            }
        //        }

        //        public string GetDefaultCardNumber(string mobile)
        //        {
        //            logger.LogInformation(string.Format("Start GetDefaultCardNumber mobile :{0}.", mobile));
        //            JsonActionResult<CardOnMobEmail> result = new JsonActionResult<CardOnMobEmail>();
        //            try
        //            {
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);

        //                if (selectedMobile == null)
        //                    throw new LocalException("no mobile maches on GetDefaultCardNumber", Messages.MobileNumberNotFound, "mobile", mobile.ToSafeString());

        //                List<CardOnMobileEmail> defaultCards = db.CardOnMobileEmails.Where(e => e.Mobile_Id == selectedMobile.id && (e.IsDefault || e.IsLatest)).ToList();
        //                if (defaultCards.Count > 1)
        //                    throw new LocalException("too many default cards.", Messages.DuplicateItem);

        //                CardOnMobEmail defaultCardNumber = new CardOnMobEmail()
        //                {
        //                    CardNumber = defaultCards[0].CardNumber.Decrypt3DES(),
        //                    MaskedCardNumber = defaultCards[0].MaskedCardNumber,
        //                    ExpYear = Cryptography.AesDecrypt(defaultCards[0].ExpYear),
        //                    ExpMonth = Cryptography.AesDecrypt(defaultCards[0].ExpMonth),
        //                    CardType = (string.IsNullOrEmpty(Cryptography.AesDecrypt(defaultCards[0].ExpMonth)) ? CardOnMobileType.WithOutExpDate : CardOnMobileType.WithExpDate),
        //                    PayvandOrder = 0,
        //                    IsLatest = defaultCards[0].IsLatest,
        //                    IsDefault = defaultCards[0].IsDefault,
        //                    IsDeleted = defaultCards[0].IsDeleted
        //                };
        //                result.IsSuccess = true;
        //                result.ResultData = defaultCardNumber;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //            }
        //            logger.LogInformation("Finish GetDefaultCardNumber");
        //            return new
        //            {
        //                result.IsSuccess,
        //                result.Message,
        //                result.RsCode,
        //                result.ResultData
        //            }.ToJson();
        //        }

        //        public string DeleteCardOnMobile(string mobile, string cardNumber)
        //        {
        //            logger.LogInformation(string.Format("Start DeleteCardOnMobile mobile :{0} , cardNumbr {1}.", mobile, cardNumber.ToCardNumDisplayFormat()));
        //            JsonActionResult<Boolean> result = new JsonActionResult<Boolean>();
        //            try
        //            {
        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.SingleOrDefault(e => e.MobileNumber == mobile);
        //                if (selectedMobile == null)
        //                    throw new LocalException("no mobile maches on DeleteCardOnMobile", Messages.MobileNumberNotFound, "mobile", mobile.ToSafeString());


        //                var deletingCard = db.CardOnMobileEmails.SingleOrDefault(e => e.HashedCardNumber == cardNumber.ToHash512() && e.Mobile_Id == selectedMobile.id);
        //                if (deletingCard == null)
        //                    throw new LocalException("no card maches on DeleteCardOnMobile", Messages.CardNumberNotFound, "CardNumber", cardNumber.ToCardNumDisplayFormat());

        //                deletingCard.IsDefault = false;
        //                deletingCard.IsLatest = false;
        //                deletingCard.IsDeleted = true;
        //                db.SubmitChanges();

        //                result.IsSuccess = true;
        //                result.ResultData = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //            }
        //            logger.LogInformation("Finish DeleteCardOnMobile");
        //            return new
        //            {
        //                result.Message,
        //                result.RsCode,
        //                result.IsSuccess,
        //                result.ResultData
        //            }.ToJson();
        //        }

        //        public IJsonActionResult GetMpayTransactions(string parameters)
        //        {
        //            logger.LogInformation(string.Format("start of GetMpayTransactions. parameters:{0}", parameters));
        //            var result = new JsonActionResult();

        //            try
        //            {
        //                ClientAuth();

        //                var ps = parameters.JsonDeserialize<GetMpayTrxParamsModel>();
        //                if (ps == null)
        //                    throw new LocalException("cannot deserilize input parameters.", Messages.InvalidData);

        //                logger.LogInformation(string.Format("deserilized params=> fromDate:{0}, toDate:{1},transKind:{2}, reportType:{3} ,clientIP:{4},terminal:{5},appType:{6},ps.CardNumber:{7}", ps.FromDate, ps.ToDate, ps.TransKind, ps.ReportType, ps.ClientIP, ps.Terminal, ps.AppType, ps.CardNumber));

        //                if (ps.ToDate.Subtract(ps.FromDate).TotalDays > Settings.GetMpayTrxDays)
        //                    throw new LocalException("date range is too long!", Messages.InvalidDateRange);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var res = db.GetMpayTransactions(ps.FromDate, ps.ToDate, ps.TransKind, ps.ReportType, ps.AppType, ps.CardNumber);
        //                var resList = res.ToList();

        //                result.ResultData = new
        //                {
        //                    Data = resList,
        //                    Count = resList.Count()
        //                };

        //                if (resList.Any())
        //                {
        //                    result.IPGMessage = Messages.SuccessResult;
        //                    result.IsSuccess = true;
        //                }
        //                else result.IPGMessage = Messages.NoSearchResult;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        public IJsonActionResult GetMpayUsers(string parameters)
        //        {
        //            logger.LogInformation(string.Format("start of GetMpayUsers. parameters:{0}", parameters));
        //            var result = new JsonActionResult();

        //            try
        //            {
        //                ClientAuth();

        //                var ps = parameters.JsonDeserialize<GetMpayUsersModel>();
        //                if (ps == null)
        //                    throw new LocalException("cannot deserilize input parameters.", Messages.InvalidData);

        //                logger.LogInformation(string.Format("deserilized parameters: Mobile:{0},RegistrationDate:{1},State:{2},UDID:{3},UserName:{4}", ps.Mobile, ps.RegistrationDate, ps.State, ps.UDID, ps.UserName));

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var res = from m in db.MPaymentUsers select m;

        //                if (ps.Mobile.ToSafeString() != "") res = res.Where(a => a.Mobile == ps.Mobile);
        //                if (ps.RegistrationDate.ToSafeString() != "") res = res.Where(a => a.RegisterDate == ps.RegistrationDate);
        //                if (ps.State.ToSafeString() != "") res = res.Where(a => a.State == ps.State.ToSafeInt());
        //                if (ps.UserName.ToSafeString() != "") res = res.Where(a => a.UserName == ps.UserName);
        //                if (ps.UDID.ToSafeString() != "") res = res.Where(a => a.UDID == ps.UDID);

        //                result.ResultData = new
        //                {
        //                    Data = res.Select(a => new
        //                    {
        //                        Mobile = a.Mobile,
        //                        UserName = a.UserName,
        //                        UDID = a.UDID,
        //                        RegistrationDate = (DateTime)a.RegisterDate,
        //                        State = a.State
        //                    }).ToList(),
        //                    Count = !res.Any() ? 0 : res.Count()
        //                };

        //                if (res.Any())
        //                {
        //                    result.IPGMessage = Messages.SuccessResult;
        //                    result.IsSuccess = true;
        //                }
        //                else result.IPGMessage = Messages.NoSearchResult;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.IsSuccess = false;
        //                result.IPGMessage = Messages.UnknownError;
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        public ActionResult SaveEmail(string email, string mobile, bool isFromMerchant)
        //        {
        //            logger.LogInformation(string.Format("start of SaveEmail, email:{0}, mobile:{1} isFromMerchant:{2}", email, mobile, isFromMerchant));
        //            var result = new ActionResult();

        //            try
        //            {
        //                var db = ConnectionFactory.GetDBCon();
        //                Mobile mob;

        //                if (mobile == string.Empty)
        //                    mob = db.Mobiles.SingleOrDefault(a => a.MobileNumber == "0");
        //                else
        //                    mob = db.Mobiles.SingleOrDefault(a => a.MobileNumber == mobile);

        //                long mobId = -1;

        //                if (mob != null)
        //                    mobId = mob.id;
        //                else
        //                {
        //                    var insertMobResult = InsertMobile(mobile);
        //                    if (insertMobResult.IsSuccess)
        //                        mobId = ((Mobile)insertMobResult.ResultData).id;
        //                }

        //                var m = db.Emails.SingleOrDefault(a => a.Mail == email && a.MobileId == mobId);

        //                if (m != null)
        //                {
        //                    result.ResultData = m;
        //                    result.IsSuccess = true;
        //                }
        //                else
        //                {
        //                    var newEmail = new Email()
        //                    {
        //                        Mail = email,
        //                        IsFromMerchant = isFromMerchant,
        //                        MobileId = mobId
        //                    };

        //                    db.Emails.InsertOnSubmit(newEmail);
        //                    db.SubmitChanges();
        //                    result.ResultData = newEmail;
        //                    result.IsSuccess = true;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                logger.LogError(ex);
        //            }

        //            return result;
        //        }

        //        public ActionResult SendConfirmation(long origReferenceNumber, DateTime origTransactionDate, string clientIP, ModernTerminal terminal, string appName = null)
        //        {
        //            logger.LogInformation(string.Format("SendConfirmation started, origReferenceNumber:{0} , origTransactionDate :{1}", origReferenceNumber, origTransactionDate));
        //            ActionResult result = new ActionResult();
        //            ReturnMessage responseMessage = null;

        //            Transaction transaction = null;
        //            GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //            string transactionDate = "";

        //            try
        //            {
        //                ClientAuth();

        //                var origTransaction = (from t in db.Transactions
        //                                       where t.ReferenceNumber == origReferenceNumber && t.TransactionDate == origTransactionDate
        //                                       select new
        //                                       {
        //                                           Trx = t
        //                                       }).FirstOrDefault();

        //                if (origTransaction == null)
        //                    throw new LocalException($"orig trx not found RN:{origReferenceNumber} , Trxdate:{origTransactionDate}", Messages.TransactionNotFound);

        //                long merchId = 0;
        //                var thisTerm = db.Terminals.FirstOrDefault(a => a.TermID == origTransaction.Trx.TermID);
        //                if (thisTerm == null)
        //                {
        //                    if (origTransaction.Trx.TermID == Utility.GetIPGTerminalId())
        //                        merchId = Utility.GetIPGMerchantId();
        //                    else
        //                        throw new LocalException("NO merchant for this terminal", MessageText.MERCHANT_DOSE_NOT_EXISTS, MessageResult.InternalError, "transactionDate", transactionDate, "refrenceNumber", origReferenceNumber);
        //                }
        //                else
        //                    merchId = thisTerm.MerchID;


        //                var confirmationMessage = new ConfirmationMessage()
        //                {
        //                    OrigReferenceNumber = origReferenceNumber,
        //                    OrigTransactionDate = Utility.ToFormatedString(origTransactionDate),
        //                    OrigSeqCounter = origTransaction.Trx.SeqCounter,
        //                    CardNumber = origTransaction.Trx.CardNumber.Decrypt3DES(),
        //                    MerchantCode = merchId,
        //                    TerminalCode = thisTerm.TermID,
        //                    ModernTerminalType = terminal,
        //                    IP = clientIP,
        //                    AppName = appName
        //                };

        //                responseMessage = MessageManager.Send(confirmationMessage);
        //                result.SeqNumber = confirmationMessage.SeqCounter;
        //                result.TransDate = confirmationMessage.TransactionDate;
        //                result.RefrenceNumber = confirmationMessage.ReferenceNumber;
        //                result.Result = (responseMessage != null)
        //                    ? responseMessage.MainResult : string.IsNullOrEmpty(transactionDate)
        //                          ? MessageResult.NotSend : MessageResult.Null;


        //                if (responseMessage != null && responseMessage.MainResult == MessageResult.Success)
        //                    result.IsSuccess = true;

        //                result.Message = responseMessage?.Message + "#" + responseMessage?.ResultMessage;

        //                if (!string.IsNullOrEmpty(confirmationMessage.TransactionDate))
        //                {
        //                    transaction = new Transaction(origTransaction.Trx.CardNumber.Decrypt3DES())
        //                    {
        //                        ReferenceNumber = (int)confirmationMessage.ReferenceNumber,
        //                        TransactionDate = Convert.ToDateTime(confirmationMessage.TransactionDate),
        //                        SeqCounter = confirmationMessage.SeqCounter,
        //                        CardNumber = origTransaction.Trx.CardNumber,
        //                        IsSuccess = ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)confirmationMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        ClientIP = origTransaction.Trx.ClientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = thisTerm.TermID,
        //                        //UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null ,
        //                        InvoiceUID = origTransaction.Trx.InvoiceUID,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                }
        //                else
        //                {
        //                    transaction = new Transaction(origTransaction.Trx.CardNumber.Decrypt3DES())
        //                    {
        //                        ReferenceNumber = (int)confirmationMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = confirmationMessage.SeqCounter,
        //                        CardNumber = origTransaction.Trx.CardNumber,
        //                        IsSuccess = false,
        //                        TransKind = (int)confirmationMessage.Code,
        //                        Result = -2,
        //                        ClientIP = origTransaction.Trx.ClientIP,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = thisTerm.TermID,
        //                        //UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null,
        //                        InvoiceUID = origTransaction.Trx.InvoiceUID
        //                    };
        //                }



        //                //if (!string.IsNullOrEmpty(confirmMsg.TransactionDate))
        //                //{
        //                //    transaction = new Transaction(origTransaction.Trx.CardNumber.Decrypt3DES())
        //                //    {
        //                //        ReferenceNumber = (int)confirmMsg.ReferenceNumber,
        //                //        TransactionDate = !string.IsNullOrEmpty(confirmMsg.TransactionDate) ? Convert.ToDateTime(confirmMsg.TransactionDate) : DateTime.Now,
        //                //        SeqCounter = confirmMsg.SeqCounter,
        //                //        CardNumber = origTransaction.Trx.CardNumber,
        //                //        IsSuccess = !string.IsNullOrEmpty(confirmMsg.TransactionDate) ((responseMessage != null) && (responseMessage.MainResult == MessageResult.Success)),
        //                //        TransKind = (int)confirmMsg.Code,
        //                //        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                //        ClientIP = origTransaction.Trx.ClientIP,
        //                //        MTerminalTyp = (byte?)terminal,
        //                //        TermID = thisTerm.TermID,
        //                //        UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null ,
        //                //        InvoiceUID = origTransaction.Trx.InvoiceUID
        //                //    };
        //                //}
        //                //else
        //                //{
        //                //    transaction = new Transaction(origTransaction.Trx.CardNumber.Decrypt3DES())
        //                //    {
        //                //        ReferenceNumber = (int)confirmMsg.ReferenceNumber,
        //                //        TransactionDate = DateTime.Now,
        //                //        SeqCounter = confirmMsg.SeqCounter,
        //                //        CardNumber = origTransaction.Trx.CardNumber,
        //                //        IsSuccess = false,
        //                //        TransKind = (int)confirmMsg.Code,
        //                //        Result = -2,
        //                //        ClientIP = origTransaction.Trx.ClientIP,
        //                //        MTerminalTyp = (byte?)terminal,
        //                //        TermID = thisTerm.TermID,
        //                //        UnqReferenceNumber = (responseMessage != null) ? responseMessage.UnqReferenceNumber : null,
        //                //        InvoiceUID = origTransaction.Trx.InvoiceUID
        //                //    };
        //                //}
        //                Utility.SetTransactionToDB(transaction, null);

        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //            }
        //            catch (LocalException ex)
        //            {
        //                logger.LogWarning(ex);
        //                result.Message = ex.ResultMessage;
        //                result.IsSuccess = false;
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("origReferenceNumber", origReferenceNumber);
        //                ex.Data.SafeAdd("origTransactionDate", origTransactionDate);
        //                logger.LogError(ex, "SendConfirmation");

        //                if (!result.IsSuccess)
        //                    result.Message = MessageText.UNKNOWN_ERROR;
        //            }

        //            logger.LogInformation(string.Format("SendConfirmation finished, origReferenceNumber:{0}", origReferenceNumber));
        //            return result;
        //        }

        //        public ActionResult GetInvoiceInformation(long InvoiceUID)
        //        {
        //            var result = new ActionResult();

        //            try
        //            {
        //                logger.LogInformation($"try to GetInvoiceInformation, InvoiceUID:{InvoiceUID}");
        //                ClientAuth();
        //                var db = ConnectionFactory.GetDBCon(QueryKind.Report);

        //                var invoice = db.Invoices.SingleOrDefault(a => a.InvoiceUID == InvoiceUID);

        //                if (invoice == null)
        //                    throw new LocalException("invoice not found", MessageText.INVOICE_NOT_FIND);

        //                string merchName = db.Merchants.SingleOrDefault(a => a.MerchID == invoice.MerchID)?.Name;

        //                var terminal = db.Terminals.SingleOrDefault(a => a.TermID == invoice.TermID && a.MerchID == invoice.MerchID);

        //                result.ResultData = new
        //                {
        //                    invoice.InvoiceUID,
        //                    invoice.InvoiceNumber,
        //                    invoice.InvoiceDate,
        //                    invoice.Amount,
        //                    invoice.MerchID,
        //                    invoice.TermID,
        //                    MerchantName = merchName,
        //                    Base64LogoData = terminal.SmallLogo != null && terminal.SmallLogo.Length > 0 ? Convert.ToBase64String(terminal.SmallLogo.ToArray()) : null,
        //                    IsTwoStep = terminal.TwoStep
        //                };

        //                result.IsSuccess = true;
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.Message = ex.ResultMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                result.Message = MessageText.UNKNOWN_ERROR;
        //                logger.LogError(ex);
        //            }

        //            logger.LogInformation($"End of GetInvoiceInformation");
        //            return result;
        //        }

        //        public JsonActionResult GetMaskedCards(string mobileNumber)
        //        {
        //            logger.LogInformation($"GetMaskedCards mobileNumber : {mobileNumber}");
        //            var jResult = new JsonActionResult();
        //            string result = string.Empty;
        //            try
        //            {
        //                string CorrectedMobileNumber = mobileNumber.CorrectMobileNumberFormat();
        //                if (string.IsNullOrWhiteSpace(CorrectedMobileNumber))
        //                    throw new LocalException("mobileNumber is not valid", Messages.WrongInputParameters);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.Where(e => e.MobileNumber == CorrectedMobileNumber).Select(e => e.id).SingleOrDefault();
        //                if (selectedMobile == 0)
        //                {
        //                    jResult.IsSuccess = false;
        //                    jResult.IPGMessage = Messages.MobileNumberNotFound;
        //                }
        //                else
        //                {
        //                    var cards = db.CardOnMobileEmails.Where(e => e.Mobile_Id == selectedMobile && !e.IsDeleted).OrderBy(e => e.Id).Select(e => new { MaskedCardNumber = e.MaskedCardNumber, HasExpDate = !(e.ExpYear == "" || e.ExpMonth == ""), IsLatest = e.IsLatest, IsDefault = e.IsDefault }).ToList().Select((e, index) => new { MaskedCardNumber = e.MaskedCardNumber, HasExpDate = e.HasExpDate, Index = index, IsLatest = e.IsLatest, IsDefault = e.IsDefault }).ToList();

        //                    if (cards.Count == 0)
        //                    {
        //                        jResult.IPGMessage = Messages.NoSearchResult;
        //                        jResult.IsSuccess = false;
        //                    }
        //                    else
        //                    {
        //                        jResult.IsSuccess = true;
        //                        jResult.IPGMessage = Messages.SuccessResult;
        //                        jResult.ResultData = cards;
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                jResult.IsSuccess = false;
        //                jResult.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                jResult.IsSuccess = false;
        //                jResult.IPGMessage = Messages.UnknownError;
        //                logger.LogError(ex);
        //            }
        //            logger.LogInformation($"GetMaskedCards Finished");
        //            //result = jResult.ToApiRsult().ToJson();
        //            return jResult;
        //        }

        //        public JsonActionResult GetSpecificCardNumberData(int index, string mobileNumber)
        //        {
        //            logger.LogInformation($"GetSpecificCardNumberData : {mobileNumber} , index : {index}");
        //            string result = string.Empty;
        //            var jResult = new JsonActionResult();
        //            try
        //            {

        //                string CorrectedMobileNumber = mobileNumber.CorrectMobileNumberFormat();
        //                if (string.IsNullOrWhiteSpace(CorrectedMobileNumber))
        //                    throw new LocalException("mobileNumber is not valid", Messages.WrongInputParameters);

        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                var selectedMobile = db.Mobiles.Where(e => e.MobileNumber == CorrectedMobileNumber).Select(e => e.id).SingleOrDefault();
        //                if (selectedMobile == 0)
        //                {
        //                    jResult.IsSuccess = false;
        //                    jResult.IPGMessage = Messages.MobileNumberNotFound;
        //                }
        //                else
        //                {
        //                    var encryptedSelectedCards = db.CardOnMobileEmails.Where(e => e.Mobile_Id == selectedMobile && !e.IsDeleted).OrderBy(e => e.Id).Select(e => new { CardNumber = e.CardNumber, Month = e.ExpMonth, Year = e.ExpYear }).ToList();
        //                    if (encryptedSelectedCards.Count != 0)
        //                    {
        //                        if (index >= encryptedSelectedCards.Count || index < 0)
        //                        {
        //                            jResult.IPGMessage = Messages.WrongInputParameters;
        //                            jResult.IsSuccess = false;
        //                        }
        //                        else
        //                        {
        //                            var decryptedSelectedCard = new
        //                            {
        //                                CardNumber = encryptedSelectedCards[index].CardNumber.Decrypt3DES(),
        //                                Year = string.IsNullOrWhiteSpace(encryptedSelectedCards[index].Year) ? "" : Cryptography.AesDecrypt(encryptedSelectedCards[index].Year),
        //                                Month = string.IsNullOrWhiteSpace(encryptedSelectedCards[index].Month) ? "" : Cryptography.AesDecrypt(encryptedSelectedCards[index].Month)
        //                            };
        //                            jResult.IsSuccess = true;
        //                            jResult.IPGMessage = Messages.SuccessResult;
        //                            jResult.ResultData = decryptedSelectedCard;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        jResult.IPGMessage = Messages.WrongInputParameters;
        //                        jResult.IsSuccess = false;
        //                    }
        //                }
        //            }
        //            catch (LocalException ex)
        //            {
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                ex.Data.SafeAdd("index", index);
        //                jResult.IsSuccess = false;
        //                jResult.IPGMessage = ex.IPGMessage;
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("mobileNumber", mobileNumber);
        //                ex.Data.SafeAdd("index", index);
        //                jResult.IsSuccess = false;
        //                jResult.IPGMessage = Messages.UnknownError;
        //                logger.LogError(ex);
        //            }
        //            logger.LogInformation($"GetSpecificCardNumberData Finished");
        //            return jResult;
        //        }

        //        public ActionResult IsInsuredByPasargad(string billId)
        //        {
        //            ActionResult result = new ActionResult();
        //            try
        //            {
        //                logger.LogInformation(string.Format("Start IsInsuredByPasargad billId : {0}, ", billId));

        //                if (String.IsNullOrWhiteSpace(billId))
        //                    throw new LocalException("BillId Is NullOrWhiteSpace", Messages.InvalidBillIdentification, MessageResult.IncorrectBillPayId);

        //                result.IsSuccess = Utility.IsInsurancePayment(billId);
        //                if (!result.IsSuccess)
        //                    throw new LocalException("BillId Is not insured", Messages.InvalidBillIdentification, MessageResult.IncorrectBillPayId);
        //            }
        //            catch (LocalException ex)
        //            {
        //                result.IsSuccess = false;
        //                result.Message = ex.ResultMessage;
        //                result.Result = ex.ResultCode;
        //                ex.Data.SafeAdd("billId", billId);
        //                logger.LogWarning(ex, "IsInsuredByPasargad");

        //            }
        //            catch (Exception ex)
        //            {
        //                ex.Data.SafeAdd("billId", billId);
        //                logger.LogError(ex, "Error On IsInsuredByPasargad");
        //            }

        //            return result;
        //        }

        //        public ActionResult DoCardAuthorize(string cardNumber, string pin2, string cvv2, int expYear, int expMonth, string email, string clientIp, ModernTerminal terminal, string appName)
        //        {
        //            ActionResult result = new ActionResult();
        //            logger.LogInformation(($"Start DoCardAuthorize cardNumber : {cardNumber.MaskForbiddenValues()},terminal:{terminal}, appName:{appName}"));
        //            CardAuthorizeMessage cardAuthorizeMessage = null;
        //            CardAuthorizeRM responseMessage = null;
        //            Transaction transaction = null;
        //            ClientAuth();
        //            bool loadCardResult;
        //            try
        //            {

        //                if (!Utility.CheckCardValues(cardNumber, pin2, cvv2, expMonth, expYear, 0, false, 0, terminal))
        //                    throw new LocalException("Invalid card information", MessageText.GetMessageText(MessageText.INVALID_CARD_INFORMATION_CODE, UiLanguages.Fa), MessageResult.IncorrectCardNumber);

        //                cardAuthorizeMessage = new CardAuthorizeMessage()
        //                {
        //                    AppName = appName,
        //                    CardNumber = cardNumber,
        //                    Cvv2 = cvv2,
        //                    Pin2 = pin2,
        //                    ExpireYear = expYear.ToString(),
        //                    ExpireMonth = expMonth.ToString(),
        //                    ModernTerminalType = terminal,
        //                    Email = email,
        //                    IP = clientIp,
        //                };

        //                responseMessage = (CardAuthorizeRM)MessageManager.Send(cardAuthorizeMessage);
        //                result.SeqNumber = cardAuthorizeMessage.SeqCounter;
        //                result.RefrenceNumber = cardAuthorizeMessage.ReferenceNumber;
        //                result.TransDate = cardAuthorizeMessage.TransactionDate;

        //                result.Result = (responseMessage != null)
        //                    ? responseMessage.MainResult
        //                    : string.IsNullOrEmpty(cardAuthorizeMessage.TransactionDate)
        //                        ? MessageResult.NotSend
        //                        : MessageResult.Null;



        //                GatewayDBDataContext db = ConnectionFactory.GetDBCon();
        //                if (!string.IsNullOrEmpty(cardAuthorizeMessage.TransactionDate))
        //                    transaction = new Transaction(cardNumber)
        //                    {
        //                        ReferenceNumber = (int)cardAuthorizeMessage.ReferenceNumber,
        //                        TransactionDate =
        //                            Convert.ToDateTime(cardAuthorizeMessage.TransactionDate),
        //                        SeqCounter = cardAuthorizeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardNumber),
        //                        IsSuccess = ((responseMessage != null) &&
        //                             (responseMessage.MainResult == MessageResult.Success)),
        //                        TransKind = (int)cardAuthorizeMessage.Code,
        //                        Result = (short?)(responseMessage != null ? (int)responseMessage.MainResult : -1),
        //                        Amount = 0,
        //                        ClientIP = clientIp,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = cardAuthorizeMessage.TerminalCode,
        //                        UnqReferenceNumber = responseMessage != null ? responseMessage.UnqReferenceNumber : ""

        //                    };
        //                else
        //                    transaction = new Transaction(cardNumber)
        //                    {
        //                        ReferenceNumber = (int)cardAuthorizeMessage.ReferenceNumber,
        //                        TransactionDate = DateTime.Now,
        //                        SeqCounter = cardAuthorizeMessage.SeqCounter,
        //                        CardNumber = CCrypto.EncryptTDES(cardNumber),
        //                        IsSuccess = false,
        //                        TransKind = (int)cardAuthorizeMessage.Code,
        //                        Result = -2,
        //                        Amount = 0,
        //                        ClientIP = clientIp,
        //                        MTerminalTyp = (byte?)terminal,
        //                        TermID = cardAuthorizeMessage.TerminalCode
        //                    };

        //                var transDetail = new TransactionDetail(transaction)
        //                {
        //                    Email = email,
        //                    MerchantCode = cardAuthorizeMessage.MerchantCode,
        //                    TerminalCode = cardAuthorizeMessage.TerminalCode,
        //                    AppName = cardAuthorizeMessage.AppName
        //                };

        //                //db.TransactionDetails.InsertOnSubmit(transDetail);
        //                //db.Transactions.InsertOnSubmit(transaction);
        //                //db.SubmitChanges();
        //                Utility.SetTransactionToDB(transaction, transDetail);

        //            }
        //            catch (LocalException ex)
        //            {
        //                ex.Data.SafeAdd("email", email);
        //                ex.Data.SafeAdd("clientIp", clientIp);
        //                ex.Data.SafeAdd("terminal", terminal);
        //                ex.Data.SafeAdd("cardNumber", cardNumber.MaskForbiddenValues());
        //                logger.LogWarning(ex);
        //            }
        //            catch (Exception ex)
        //            {

        //                ex.Data.SafeAdd("email", email);
        //                ex.Data.SafeAdd("clientIp", clientIp);
        //                ex.Data.SafeAdd("terminal", terminal);
        //                ex.Data.SafeAdd("cardNumber", cardNumber.MaskForbiddenValues());
        //                logger.LogError(ex);
        //            }

        //            if (responseMessage != null)
        //            {
        //                if (result.Result == MessageResult.Success)
        //                {
        //                    result.IsSuccess = true;
        //                    result.Message = responseMessage.Message + "#" + responseMessage.ResultMessage;
        //                }
        //                else
        //                {
        //                    result.IsSuccess = false;
        //                    result.Message = responseMessage.ResultMessage;
        //                }
        //            }
        //            else
        //            {
        //                result.Message = MessageText.GetMessageText(MessageText.SWITCH_DOSE_NOT_ANSWER_CODE, UiLanguages.Fa);
        //                result.IsSuccess = false;
        //            }
        //            logger.LogInformation(($"Finish DoCardAuthorize"));
        //            return result;
        //        }
    }
}

