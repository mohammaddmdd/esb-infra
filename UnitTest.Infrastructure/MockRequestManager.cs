using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Cms;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.RequestHandler;

namespace UnitTest.Infrastructure
{

    public class MockRequestManager : IRequestManager
    {
        public static RequestManager Initialize()
        {

            var logRequestManager = new Mock<ILogger<RequestManager>>().Object;

            // Initialize Imapper  
            var mockMapper = new MapperConfiguration(cfg =>
            {

            });
            var mapper = mockMapper.CreateMapper();

            return new RequestManager(MockServiceContext.Initialize()
                , MockSubscriptionThrottleService.Initialize()
                , MockBackendService.Initialize()
                , new FakeClientKeyStore(), logRequestManager, new LogOptions(),
              mapper, MockCryptographyService.Initialize(),
                new MockQueueConfiguration(), new MockHttpClientFactory(),
                MockRequestCacheService.Initialize(), null, MockActiveMQueueAddQueue.Initialize(), null);
        }


        public Task AddRequestLogSync(RequestLog requestLog)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestLogAsync(RequestLog requestLog)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> GetClientServiceAccess(RequestResponseModel requestResponseModel)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> SetClientServiceAccessByOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CheckClientInfoServiceAccess(RequestResponseModel requestResponse, string gateType)
        {
            throw new NotImplementedException();
        }

        public Task<ModuleModel> CheckRouting(HttpMethodType methodType, byte[] requestBodyBytes, HttpContext context = null)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetClientByApiKeyAsync(string apiKey)
        {
            throw new NotImplementedException();
        }

        public async Task<ClientModel> GetClientByIdAsync(int clientId)
        {
            var client = new ClientModel();
            client.Id = clientId;
            client.PublicKey = "Mock public key";
            client.CryptographyResponsePublicKey = @"<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            return client;
        }

        public (string moduleSection, string pathAndQuery) GetPathAndQuery(Uri uri)
        {
            throw new NotImplementedException();
        }

        public async Task<Message> GetResultMessageByRsCode(int rsCode)
        {

            switch (rsCode)
            {
                case 0: return new Message { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case 1: return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case 2: return new Message { RsCode = 2, FaMessage = "تراکنش اصلاحيه ارسالي قبلا ارسال شده و موفقيت آميز بوده است", EnMessage = "The modification transaction has been already sent successfuly.", Title = "AlreadyReversed" };
                case 3: return new Message { RsCode = 3, FaMessage = "تراکنش ارسالي معتبر نيست", EnMessage = "The outgoing transaction is not valid.", Title = "ErrorTransactionInvalid" };
                case 4: return new Message { RsCode = 4, FaMessage = "تراکنش ارسالي معتبر نيست", EnMessage = "The outgoing transaction is not valid.", Title = "NoDestinationFound" };
                case 5: return new Message { RsCode = 5, FaMessage = "مبلغ ارسالي در تراکنش برگشت/اصلاحيه نادرست است", EnMessage = "The price of reverse/modification transaction is not correct", Title = "IncorrectAmount" };
                case 6: return new Message { RsCode = 6, FaMessage = "رکورد تراکنش برگشت/اصلاحيه پيدا نشد", EnMessage = "The record of the reverse/modification transaction was not found.", Title = "RecordNotFound" };
                case 7: return new Message { RsCode = 7, FaMessage = "اطلاعات کارت وارد شده نامعتبر است", EnMessage = "Card is not valid", Title = "NotApproval" };
                case 8: return new Message { RsCode = 8, FaMessage = "کارت مفقود شده يا مسدود موقت است", EnMessage = "Card has been lost or blocked temporarily", Title = "LostCard" };
                case 9: return new Message { RsCode = 9, FaMessage = "کارت دزديده يا مسدود دائم است", EnMessage = "Card has been stolen or blocked permanently", Title = "StolenCard" };
                case 10: return new Message { RsCode = 10, FaMessage = "رمز اينترنتي وارد شده صحيح نيست", EnMessage = "The input pin2 is not correct.", Title = "IncorrectPin2" };
                case 11: return new Message { RsCode = 11, FaMessage = "تراکنش درخواستي براي اين کارت مجاز نيست", EnMessage = "Requested transaction is not valid for this card", Title = "ServiceNotAllowedOnCard" };
                case 12: return new Message { RsCode = 12, FaMessage = "تراکنش درخواستي براي اين پذيرنده معتبر نيست", EnMessage = "Requested transaction is not valid for this merchant", Title = "CardNotAllowedOnTerminal" };
                case 13: return new Message { RsCode = 13, FaMessage = "مبلغ تراکنش ها بيش از سقف تعيين شده است", EnMessage = "Transactions prices are more than maximum price", Title = "InvalidAmount" };
                case 14: return new Message { RsCode = 14, FaMessage = "کارت محدود شده است", EnMessage = "The card has been limited", Title = "RestrictedCard" };
                case 15: return new Message { RsCode = 15, FaMessage = "تعداد تراکنش درخواستي بيش از سقف تعيين شده است", EnMessage = "The number of transactions are more than maximum allowed.", Title = "RestrictedWithdrawalNo" };
                case 16: return new Message { RsCode = 16, FaMessage = "تعداد رمز غلط از حد مجاز گذشته است", EnMessage = "The number of incorrect passwords has exceeded allowed retries.", Title = "AllowablePinExceeded" };
                case 17: return new Message { RsCode = 17, FaMessage = "مبلغ Interchange نامعتبر است.", EnMessage = "Interchange amount is not valid.", Title = "IncorrectInterghangeAmount" };
                case 18: return new Message { RsCode = 18, FaMessage = "روز کاري نامعتبر است", EnMessage = "Invalid working day", Title = "InvalidWorkingDay" };
                case 19: return new Message { RsCode = 19, FaMessage = "کارت غير فعال مي باشد", EnMessage = "Card is inactive", Title = "InactiveCard" };
                case 20: return new Message { RsCode = 20, FaMessage = "خطاي داخلي سيستم بانکي", EnMessage = "Internal banking system error", Title = "InternalError" };
                case 21: return new Message { RsCode = 21, FaMessage = "هيچ پاسخي از بانک شما دريافت نشد", EnMessage = "No response from your bank", Title = "NoResponse" };
                case 22: return new Message { RsCode = 22, FaMessage = "هيچ پاسخي از بانک شما دريافت نشد", EnMessage = "No response from your bank", Title = "TimeOut" };
                case 23: return new Message { RsCode = 23, FaMessage = "درخواست داده شده قبلا ارسال شده است", EnMessage = "Request has been already sent", Title = "DuplicateMessage" };
                case 24: return new Message { RsCode = 24, FaMessage = "کارت شارژ با مبلغ درخواستي شما تمام شده است", EnMessage = "Charge card with the given amount is not available", Title = "AllChargeSold" };
                case 25: return new Message { RsCode = 25, FaMessage = "کارت با مبلغ درخواستي شما اختصاص داده نشد. لطفاً مجدداً تلاش کنيد.", EnMessage = "Card with your requested amount was not issued.please try again later.", Title = "ChargeNotAvalable" };
                case 26: return new Message { RsCode = 26, FaMessage = "موجودي حساب شما براي انجام تراکنش کافي نيست", EnMessage = "your account balance is not enough to do this transaction.", Title = "InsufficiantAmount" };
                case 27: return new Message { RsCode = 27, FaMessage = "کد بانک صادر کننده کارت شما نامعتبر است", EnMessage = "Your card issuer's bank code is not valid.", Title = "InvalidIssuer" };
                case 28: return new Message { RsCode = 28, FaMessage = "تراکنش قبلي شما در حال انجام است لطفا مجدداً تلاش کنيد", EnMessage = "Your previous transaction is being processed.Please try again later.", Title = "IncompletedTransaction" };
                case 29: return new Message { RsCode = 29, FaMessage = "کارت وارد شده در سيستم بانکي وجود ندارد", EnMessage = "There is not such a card in the banking system.", Title = "CardNumberNotFound" };
                case 30: return new Message { RsCode = 30, FaMessage = "اطلاعات كارت وارد شده نامعتبر است", EnMessage = "Card is not valid", Title = "IncorrectCardNumber" };
                case 31: return new Message { RsCode = 31, FaMessage = "مبلغ کمتر از حد مجاز است", EnMessage = "The minimum transaction amount for the none Pasargad cards is 1000 rials.", Title = "LowTransactionAmount" };
                case 32: return new Message { RsCode = 32, FaMessage = " رمز کارت وارد شده صحيح نمي باشد", EnMessage = "Incorrect pin2", Title = "IncorrectPin1" };
                case 33: return new Message { RsCode = 33, FaMessage = "شناسه قبض نامعتبر مي باشد", EnMessage = "Bill identification is not valid", Title = "InvalidOnlineBillRef" };
                case 34: return new Message { RsCode = 34, FaMessage = "مهلت پرداخت قبض مورد نظر به اتمام رسيده است", EnMessage = "The deadline of the bill payment has been missed.", Title = "OutDatedBillRef" };
                case 35: return new Message { RsCode = 35, FaMessage = "شرکت مورد نظر طرف قرارداد با بانک پاسارگاد نمي باشد  ", EnMessage = "This organization have no contract with Pasargad bank", Title = "InvalidCompany" };
                case 36: return new Message { RsCode = 36, FaMessage = "حساب کارت مشخص نيست", EnMessage = "Card's deposit number is not specified.", Title = "IncorrectAccountNumber" };
                case 37: return new Message { RsCode = 37, FaMessage = "شماره حساب غير فعال مي باشد", EnMessage = "The deposit number is inactive", Title = "InactiveAccount" };
                case 38: return new Message { RsCode = 38, FaMessage = "تاريخ انقضاي کارت سپري شده است", EnMessage = "The card has been expired.", Title = "ExpiredCard" };
                case 39: return new Message { RsCode = 39, FaMessage = "پذيرنده کارت نامعتبر است", EnMessage = "The card's merchant is not valid.", Title = "InvalidMerchant" };
                case 40: return new Message { RsCode = 40, FaMessage = "قبض قبلا پرداخت شده است", EnMessage = "The bill has been paid before.", Title = "BillAlreadyPaid" };
                case 41: return new Message { RsCode = 41, FaMessage = "شناسه قبض / پرداخت نامعتبر است", EnMessage = "The bill/payment identification is not valid", Title = "IncorrectBillPayId" };
                case 42: return new Message { RsCode = 42, FaMessage = "کارت مقصد قابليت واريز اينترنتي را ندارد", EnMessage = "Transfering money to the destination card is not available", Title = "IncorrectDesCardNumber" };
                case 43: return new Message { RsCode = 43, FaMessage = "شباي ارسالي در تراکنش معتبر نمي باشد", EnMessage = "Sheba number in the transaction is not valid", Title = "InvalidShebaNumberInTransaction" };
                case 44: return new Message { RsCode = 44, FaMessage = "اطلاعات ارسالي مربوط به خريد کالاي ايراني داراي اشکال است", EnMessage = "The given information to buy Iranian stuff is not correct.", Title = "InvalidInfoInIranianBuy" };
                case 45: return new Message { RsCode = 45, FaMessage = "مبلغ تراکنش صحيح نمي باشد", EnMessage = "Transaction price is not valid.", Title = "InvalidTransactionPrice" };
                case 46: return new Message { RsCode = 46, FaMessage = "جهت انجام عملیات تغییر رمز کارت اجباری است", EnMessage = "Changing card's pin is mandatory", Title = "MandatoryChangePin" };
                case 47: return new Message { RsCode = 47, FaMessage = " درخواست شما براي اوپراتور مورد نظر ارسال شده در صورتي که به مدت يک ساعت شماره شما شارژ نشد با شماره 23505 تماس بگيريد", EnMessage = "Your request has been sent to the desired operator, if your number does not get charged during one hour, please call 23505.", Title = "TopupUnknownResult" };
                case 800: return new Message { RsCode = 800, FaMessage = "خطا در تنظیمات!", EnMessage = "ErrorInSettings", Title = "ErrorInSettings" };
                case 801: return new Message { RsCode = 801, FaMessage = "درخواست نامعتبر است.", EnMessage = "InvalidHHHHHRequest", Title = "InvalidRequest" };
                case 802: return new Message { RsCode = 802, FaMessage = "ماژول مورد نظر تعریف نشده است", EnMessage = "NotFoundApiEndpointType", Title = "NotFoundApiEndpointType" };
                case 803: return new Message { RsCode = 803, FaMessage = "دوره‏ی زمانی تعریف نشده است.", EnMessage = "NotFoundRulePeriodType", Title = "NotFoundRulePeriodType" };
                case 804: return new Message { RsCode = 804, FaMessage = "مدت زمان پردازش پیام منقضی شده است", EnMessage = "RequestTimeout", Title = "RequestTimeout" };
                case 805: return new Message { RsCode = 805, FaMessage = "خطا در فراخوانی سرویس", EnMessage = "ErrorInCallingService", Title = "ErrorInCallingService" };
                case 806: return new Message { RsCode = 806, FaMessage = "خطا در پیاده‏سازی ContentEncoding!", EnMessage = "ContentEncodingError", Title = "ContentEncodingError" };
                case 807: return new Message { RsCode = 807, FaMessage = "خطا در پیاده‏سازی AcceptEncoding!", EnMessage = "AcceptEncodingError", Title = "AcceptEncodingError" };
                case 808: return new Message { RsCode = 808, FaMessage = "خطا در اتصال به صف درخواست‏ها!", EnMessage = "MQIsNotConnected", Title = "MQIsNotConnected" };
                case 809: return new Message { RsCode = 809, FaMessage = "درخواست مورد نظر یافت نشد.", EnMessage = "NotFoundRequest", Title = "NotFoundRequest" };
                case 810: return new Message { RsCode = 810, FaMessage = "مجوز دسترسی وجود ندارد.  ", EnMessage = "NotExistedPermission", Title = "NotExistedPermission" };
                case 811: return new Message { RsCode = 811, FaMessage = "خطا در رمزگشایی", EnMessage = "DecryptionError", Title = "DecryptionError" };
                case 812: return new Message { RsCode = 812, FaMessage = "ContentType درخواست ارسالی نامعتبر است.", EnMessage = "InvalidContentType", Title = "InvalidContentType" };
                case 813: return new Message { RsCode = 813, FaMessage = "درخواست غیرمجاز است.", EnMessage = "UnauthorizedRequest", Title = "UnauthorizedRequest" };
                case 814: return new Message { RsCode = 814, FaMessage = "کلاینت فعال یافت نشد.", EnMessage = "NotFoundActiveClient", Title = "NotFoundActiveClient" };
                case 815: return new Message { RsCode = 815, FaMessage = "خطا در احراز هویت", EnMessage = "AuthenticationFailed", Title = "AuthenticationFailed" };
                case 816: return new Message { RsCode = 816, FaMessage = "درخواست‏های ناهمگام پشتیبانی نمی‏شود", EnMessage = "AsyncRequestNotSupported", Title = "AsyncRequestNotSupported" };
                case 817: return new Message { RsCode = 817, FaMessage = "کلید رمزگشایی ارسال نشده است", EnMessage = "EncryptionKeyMissing", Title = "EncryptionKeyMissing" };
                case 818: return new Message { RsCode = 818, FaMessage = "IV ارسال نشده است", EnMessage = "EncryptionIVMissing", Title = "EncryptionIVMissing" };
                case 819: return new Message { RsCode = 819, FaMessage = "کلید رمزگشایی نامعتبر است", EnMessage = "InvalidEncryptionKey", Title = "InvalidEncryptionKey" };
                case 820: return new Message { RsCode = 820, FaMessage = "IV نامعتبر نشده است", EnMessage = "InvalidEncryptionIV", Title = "InvalidEncryptionIV" };
                case 821: return new Message { RsCode = 821, FaMessage = "درخواست نامعتبر است.", EnMessage = "InvalidEncryptedBody", Title = "InvalidEncryptedBody" };
                case 1000: return new Message { RsCode = 1000, FaMessage = "کيوسک ارسال کننده اطلاعات قابل شناسايي نيست.", EnMessage = "The sender kiosk cannot be identified.", Title = "KioskNotValid" };
                case 1001: return new Message { RsCode = 1001, FaMessage = "فاکتور ارسالي شما پيدا نشد", EnMessage = "Sent invoice was not found", Title = "InvoiceNotFind" };
                case 1002: return new Message { RsCode = 1002, FaMessage = "فروشگاه ارسال کننده اطلاعات قابل شناسايي نيست.", EnMessage = "The shop is not recognizable", Title = "MerchantNotValid" };
                case 1003: return new Message { RsCode = 1003, FaMessage = "فروشگاه درخواست دهنده در سيستم تعريف نشده است.", EnMessage = "The requesting shop is not defined", Title = "MerchantDoseNotExists" };
                case 1004: return new Message { RsCode = 1004, FaMessage = "پذیرنده درخواست دهنده در سيستم تعريف نشده است.", EnMessage = "The requesting merchant is not defined", Title = "MerchantParentDoseNotExists" };
                case 1005: return new Message { RsCode = 1005, FaMessage = "تاريخ اعتبار اطلاعات فرستاده شده گذشته است.", EnMessage = "Data has been expired.", Title = "StampOutDated" };
                case 1006: return new Message { RsCode = 1006, FaMessage = "مبلغ ارسال شده براي فاکتور با مبلغ قبلي همخواني ندارد.", EnMessage = "The invoice price is not the same as the previous price.", Title = "InvalidInvoiceAmount" };
                case 1007: return new Message { RsCode = 1007, FaMessage = "درخواست خريد اين فاکتور هنوز ارسال نشده است.", EnMessage = "Buy order for this invoice has not been issued yet.", Title = "PaymentNotExists" };
                case 1008: return new Message { RsCode = 1008, FaMessage = "اين فاکتور قبلاً پرداخت شده است.", EnMessage = "This invoice has been paid before.", Title = "PaymentAlreadyFinished" };
                case 1009: return new Message { RsCode = 1009, FaMessage = "اين فاکتور قبلاً برگشت داده شده است.", EnMessage = "This factor has been paid back before.", Title = "PaymentAlreadyRefunded" };
                case 1010: return new Message { RsCode = 1010, FaMessage = "اطلاعات ارسال شده از جانب فروشگاه با فرمت استاندارد سازگار نيست.", EnMessage = "Information sent from the shop is not compatible with the standard format.", Title = "ActionNotRecognize" };
                case 1011: return new Message { RsCode = 1011, FaMessage = "هيچ پاسخي از بانک شما دريافت نشد.", EnMessage = "No reposonse from your bank", Title = "SwitchDoseNotAnswer" };
                case 1012: return new Message { RsCode = 1012, FaMessage = "نام کاربري مورد نظر تکراري است", EnMessage = "The user name is duplicate.", Title = "DuplicateUserName" };
                case 1013: return new Message { RsCode = 1013, FaMessage = "اين شماره کارت قبلا در سيستم ثبت شده است", EnMessage = "This card number has been already registered in the system.", Title = "DuplicateCardNumber" };
                case 1014: return new Message { RsCode = 1014, FaMessage = "دسترسي غير مجاز به سايت پرداخت اينترنتي", EnMessage = "Unauthorized access to payment's site on the Internet.", Title = "BadArgumentSended" };
                case 1015: return new Message { RsCode = 1015, FaMessage = "نام کاربري يا رمز عبور اشتباه است", EnMessage = "Username or password is wrong", Title = "UsernameOrPasswordIsWrong" };
                case 1016: return new Message { RsCode = 1016, FaMessage = "موردي يافت نشد", EnMessage = "No result", Title = "NoSearchResult" };
                case 1017: return new Message { RsCode = 1017, FaMessage = "رمز وارد شده اشتباه است", EnMessage = "Password is wrong", Title = "WrongPassword" };
                case 1018: return new Message { RsCode = 1018, FaMessage = "نام کاربري مورد نظر مسدود مي باشد", EnMessage = "The username is blocked.", Title = "BlockedUsername" };
                case 1019: return new Message { RsCode = 1019, FaMessage = "کاربري با اين مشخصات يافت نشد", EnMessage = "No user was found with this information.", Title = "CustomerDoesNotExist" };
                case 1020: return new Message { RsCode = 1020, FaMessage = "تعداد کارت درخواستي بيشتر از حد مجاز است", EnMessage = "The number of requested cards are more than allowed number.", Title = "NotAllowedChargCardCount" };
                case 1021: return new Message { RsCode = 1021, FaMessage = "دسترسي به عمليات درخواستي براي شما فعال نمي باشد", EnMessage = "You are not allowed to do this operation", Title = "NotAllowedOperation" };
                case 1022: return new Message { RsCode = 1022, FaMessage = "كد اعتبار سنجي نامعتبر است", EnMessage = "The identification code is not valid.", Title = "InvalidAuthenticatekey" };
                case 1023: return new Message { RsCode = 1023, FaMessage = "امكان به روز رساني ريز پرداخت هاي فاكتور ارسالي وجود ندارد", EnMessage = "Updating the status of the requested subpayments are not possible", Title = "SubPaymentsUpdateNotAllowed" };
                case 1024: return new Message { RsCode = 1024, FaMessage = "ليست ريزپرداخت هاي ارسالي با فرمت استاندارد سازگار نيست", EnMessage = "The list of subpayments are not compatible with the standard format.", Title = "IncorrectSubPaymentListFormat" };
                case 1025: return new Message { RsCode = 1025, FaMessage = "مبلغ كارت درخواستي معتبر نمي باشد", EnMessage = "The input price for this card is not valid.", Title = "InvalidCyberCardAmount" };
                case 1026: return new Message { RsCode = 1026, FaMessage = "ريزپرداخت ارسالي پيدا نشد", EnMessage = "Requested sub payment was not found", Title = "SubPaymentNotExist" };
                case 1027: return new Message { RsCode = 1027, FaMessage = "نام كاربري مورد نظر قبلا فعال شده است", EnMessage = "The user name has been activated before", Title = "UserNameAlreadyActivated" };
                case 1028: return new Message { RsCode = 1028, FaMessage = "نام كاربري مورد نظر فعال نشده است", EnMessage = "The requested user name has not been activated.", Title = "UserNameNotActive" };
                case 1029: return new Message { RsCode = 1029, FaMessage = "فاكتور ارسالي قابل برگشت نمي‌باشد", EnMessage = "The sent invoice cannot be reversed", Title = "RefundNotAllowed" };
                case 1030: return new Message { RsCode = 1030, FaMessage = "اين فاكتور قبلا ارسال شده است", EnMessage = "This invoice has been received  before.", Title = "DuplicateInvoice" };
                case 1031: return new Message { RsCode = 1031, FaMessage = "عمليات به اتمام رسيد", EnMessage = "The operation finished.", Title = "EndOfOperation" };
                case 1032: return new Message { RsCode = 1032, FaMessage = "USSDCode وارد شده معنبر نمی باشد", EnMessage = "The input USSDCode is not valid.", Title = "InvalidUssdCode" };
                case 1033: return new Message { RsCode = 1033, FaMessage = "به دليل بروز خطا در پرداخت‌هاي قبلي عمليات انجام نشد", EnMessage = "Operation faliure due to previous error.", Title = "PreviousErrorStopedOperation" };
                case 1034: return new Message { RsCode = 1034, FaMessage = "رمز اينترنتي وارد شده بايد حداقل {0} رقم باشد", EnMessage = "Pin2 should be at least {0} characters.", Title = "MinPin2LengthNotMeet" };
                case 1035: return new Message { RsCode = 1035, FaMessage = "شماره تلفن همراه مورد نظر داراي كيف پول الكترونيكي نمي باشد", EnMessage = "The mobile number does not have any electronic wallet", Title = "MobileNumberNotFound" };
                case 1036: return new Message { RsCode = 1036, FaMessage = "چند حساب کاربري با اطلاعات وارد شده پيدا شده است.", EnMessage = "Multiple accounts have been found with the given information", Title = "DuplicateUser" };
                case 1037: return new Message { RsCode = 1037, FaMessage = "زمان ورود شما پايان يافته است", EnMessage = "Your log-in time is over.", Title = "BadSessionKey" };
                case 1038: return new Message { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case 1039: return new Message { RsCode = 1039, FaMessage = "به دليل مسائل امنيتي نام کاربري شما مسدود شد", EnMessage = "For the security reasons your account was blocked.", Title = "UserNameHasBeenBlocked" };
                case 1040: return new Message { RsCode = 1040, FaMessage = "نام کاربري مورد نظر يافت نشد", EnMessage = "User name was not found", Title = "WrongUserName" };
                case 1041: return new Message { RsCode = 1041, FaMessage = "هم اکنون قادر به گزارش گيري نمي باشيد لطفا دقايقي بعد تلاش کنيد", EnMessage = "You are not able to use the reports at the moment.Please retry in some minutes later.", Title = "GetReportNotAllowed" };
                case 1042: return new Message { RsCode = 1042, FaMessage = "دستگاه مورد نظر در سيستم تعريف نشده است.", EnMessage = "This device has not been defined in the system.", Title = "KioskDoseNotExists" };
                case 1043: return new Message { RsCode = 1043, FaMessage = "کارت مجازي با اين مشخصات يافت نشد", EnMessage = "There is no cyber card with this information.", Title = "CybercardNotFound" };
                case 1044: return new Message { RsCode = 1044, FaMessage = "کارت مجازي با اين شماره کارت مبدا خريداري نشده است", EnMessage = "No cyber card has  been purchased with this card number", Title = "CcardWithSrcIdentifierNotFound" };
                case 1045: return new Message { RsCode = 1045, FaMessage = "دستگاه کيوسک مورد نظر قبلا ثبت شده است.", EnMessage = "This kiosk has been already registered. ", Title = "KioskAlreadyExist" };
                case 1046: return new Message { RsCode = 1046, FaMessage = "اطلاعات فروشگاه درخواست کننده تراکنش، کامل تعريف نشده است.", EnMessage = "The information of the requesting shop is not complete", Title = "TerminalIncompleteInfo" };
                case 1047: return new Message { RsCode = 1047, FaMessage = "به علت انجام عمليات پاياني روز، قادر به انجام تراکنش نمي باشيد.", EnMessage = "because of doing the end of day operation , you cannot complete any transactions.", Title = "TerminalRestrictTime" };
                case 1048: return new Message { RsCode = 1048, FaMessage = "تاريخ قرارداد فروشگاه نامعتبر است.", EnMessage = "The shop's contract date is not valid", Title = "MerchantIsOutOfDate" };
                case 1049: return new Message { RsCode = 1049, FaMessage = "شناسه قبض نادرست است", EnMessage = "Bill identification is not correct.", Title = "InvalidBillIdentification" };
                case 1050: return new Message { RsCode = 1050, FaMessage = "فاکتور ارسالي قابل تاييد نمي باشد", EnMessage = "The sent invoice cannot be confirmed.", Title = "InvalidInvoiceToVerify" };
                case 1051: return new Message { RsCode = 1051, FaMessage = "فرمت شماره موبايل شما در سيستم بانکي صحيح نيست", EnMessage = "Your mobile number format is not correct.", Title = "InvalidMobileNumberFormat" };
                case 1052: return new Message { RsCode = 1052, FaMessage = "دسترسي ها با موفقيت ثبت شدند", EnMessage = "Permissions have been set successfuly.", Title = "IpgDashboardUserAccessChangesSavedSuccessfuly" };
                case 1053: return new Message { RsCode = 1053, FaMessage = "خطا در ارسال پيامک تاييد", EnMessage = "Error in sending verification message", Title = "ErrorInSendingVericifationSms" };
                case 1054: return new Message { RsCode = 1054, FaMessage = "دامنه ارسال کننده سفارش خرید در سیستم {0}  ثبت نشده است.", EnMessage = "The requested domain is not defind in the {0} system.", Title = "MerchantUrlIsInvalid" };
                case 1055: return new Message { RsCode = 1055, FaMessage = "شناسه يکتاي تراکنش يافت نشد", EnMessage = "Transaction ID not found", Title = "TransactionIdNotFound" };
                case 1056: return new Message { RsCode = 1056, FaMessage = "شناسه يکتاي تراکنش تکراري است", EnMessage = "duplicate transaction ID", Title = "DuplicateTransactionId" };
                case 1057: return new Message { RsCode = 1057, FaMessage = "شماره حساب واردشده در ليست ريزپرداخت نادرست است.", EnMessage = "Invalid Account Number", Title = "WrongInputAccountInSubPayment" };
                case 1058: return new Message { RsCode = 1058, FaMessage = "تراکنش موفقی با این اطلاعات جهت ارسال تراکنش بازگشتی یافت نشد", EnMessage = "There is no successful tran with these information to generate reverse for it", Title = "NoSuccessTransToRefund" };
                case 1059: return new Message { RsCode = 1059, FaMessage = "در سامانه تنها يک شماره کارت براي اين موبايل ثبت شده است، از حذف کاربري استفاده نماييد. ", EnMessage = "Just one CardNumber register one payvand cant delete.", Title = "JustOneCardAddCannotDelete" };
                case 1060: return new Message { RsCode = 1060, FaMessage = "لطفاً دوباره تلاش کنید", EnMessage = "Please try again", Title = "TryAgain" };
                case 1061: return new Message { RsCode = 1061, FaMessage = "کاربر جاری کارت ثبت شده ای در سیستم ندارد ", EnMessage = "There is no subscribed card for this user", Title = "CardNumberListIsEmpty" };
                case 1062: return new Message { RsCode = 1062, FaMessage = "اطلاعات كارت درخواستي نامعتبر است", EnMessage = "The requested card's data is not valid.", Title = "InvalidCardRequested" };
                case 1063: return new Message { RsCode = 1063, FaMessage = "شناسه پرداخت نادرست است", EnMessage = "Payment identification is not correct.", Title = "InvalidPaymentIdentification" };
                case 1064: return new Message { RsCode = 1064, FaMessage = "اطلاعات تکراري", EnMessage = "duplicate information", Title = "DuplicateItem" };
                case 1065: return new Message { RsCode = 1065, FaMessage = "بازه زماني انتخاب شده بايد کمتر از {0} {1} باشد.", EnMessage = "Selected period should be less than {0}{1} ", Title = "OutOfDate" };
                case 1066: return new Message { RsCode = 1066, FaMessage = "متاسفانه، اطلاعات ارسال شده نامعتبر است", EnMessage = "Unfortunately,sent data is not valid.", Title = "InvalidData" };
                case 1067: return new Message { RsCode = 1067, FaMessage = "درخواست تکراري است. لطفا براي اطلاع از انجام شدن درخواست، صورتحساب خود را ملاحظه کنيد و يا از قسمت پيگيري سايت (با ثبت کارت مورد نظر) استفاده نماييد", EnMessage = "Duplicate request received. To be aware of your request's status, please check your invoice or sign ", Title = "DuplicateRequest" };
                case 1068: return new Message { RsCode = 1068, FaMessage = "به دليل قوانين بانک مرکزي شما از IP خارج از ايران قادر به استفاده از سرويس هاي بانک نمي باشيد", EnMessage = "According to (the) central bank rules, the website's services are not accessible with an(foregin) IP", Title = "ForbiddenVisit" };
                case 1069: return new Message { RsCode = 1069, FaMessage = "حجم فايل ارسالي بزرگتر از مقدار استاندارد مي باشد", EnMessage = "Uploaded file size is larger than the standard size.", Title = "FileWrongSize" };
                case 1070: return new Message { RsCode = 1070, FaMessage = "نوع فايل ارسالي اشتباه مي باشد", EnMessage = "Sent file type is not correct.", Title = "FileWrongType" };
                case 1071: return new Message { RsCode = 1071, FaMessage = "کد تاييد وارد شده صحيح نيست ", EnMessage = "Verification code is not correct.", Title = "CyberCardVerificationMismatch" };
                case 1072: return new Message { RsCode = 1072, FaMessage = "اطلاعات فرستاده شده از جانب فروشگاه با فرمت استاندارد همخوانی ندارد", EnMessage = "Received data from the shop is not compatible with the standard format.", Title = "InvalidMerchantDataFormat" };
                case 1073: return new Message { RsCode = 1073, FaMessage = "مبلغ وارد شده صحيح نيست. مبالغ زير {0} ريال نامعتبر مي باشد.", EnMessage = "The input price is not valid.The prices below {0} are not possible", Title = "InsufficientInvoiceAmount" };
                case 1074: return new Message { RsCode = 1074, FaMessage = "مدت زمان مجاز خرید پایان یافته است", EnMessage = "Allowed payment time is over.", Title = "DoPaymentTimeout" };
                case 1075: return new Message { RsCode = 1075, FaMessage = "عمليات پرداخت انجام نشد", EnMessage = "The payment operation faild.", Title = "UnsuccessPayment" };
                case 1076: return new Message { RsCode = 1076, FaMessage = @"استفاده از کاراکترهای <> & % در هيچ يک از ورودي ها مجاز نيست", EnMessage = @"The characters < >  & % is not permitted in any of the entries", Title = "ForbiddenCharacters" };
                case 1077: return new Message { RsCode = 1077, FaMessage = "سامانه پيوند پاسخگو  نميباشد", EnMessage = "No response from payvand", Title = "NoResponseFromPayvand" };
                case 1078: return new Message { RsCode = 1078, FaMessage = "خطا در دریافت ‍‍‍‍پاسخ از سامانه پیوند", EnMessage = "Wrong payvand result", Title = "WrongPayvandResult" };
                case 1079: return new Message { RsCode = 1079, FaMessage = "شماره سپرده نادرست است", EnMessage = "The deposit's number is not valid.", Title = "InvalidDepositNumber" };
                case 1080: return new Message { RsCode = 1080, FaMessage = "خطا در ارسال اطلاعات به اکسل", EnMessage = "Error in sending data to Microsoft Excel.", Title = "ErrorInExportToExcel" };
                case 1081: return new Message { RsCode = 1081, FaMessage = "تعداد سطرهاي گزارش بيش از {0} است و امکان ارسال به اکسل 2003 موجود نيست.لطفا از ارسال به اکسل 2007 استفاده نماييد", EnMessage = "Number of results is more than {0} records and cannot be exported to Micosoft Excel 2003. Please sel", Title = "Excel2003LimitationOfNumberOfRows" };
                case 1082: return new Message { RsCode = 1082, FaMessage = "ورود به سيستم با مشكل مواجه شده است", EnMessage = "Error in Logging in/Logging in to the system has been encountered an error.", Title = "ErrorInLoggingIn" };
                case 1083: return new Message { RsCode = 1083, FaMessage = "کد امنيتي وارد شده صحيح نمي باشد", EnMessage = "The security code is not correct", Title = "CaptchaIsWrong" };
                case 1084: return new Message { RsCode = 1084, FaMessage = "خطا در بازيابي دسترسي هاي زير سيستم", EnMessage = "Error in retreiving subsystems permissions.", Title = "ErrorInGettingDashboardSubsystemAccesses" };
                case 1085: return new Message { RsCode = 1085, FaMessage = "تاریخ انتخابی قابل قبول نمی باشد", EnMessage = "Selected date is not valid", Title = "InvalidDatetime" };
                case 1086: return new Message { RsCode = 1086, FaMessage = "کاربر مورد نظر یافت نشد .", EnMessage = "No customer has found", Title = "OcpNullCustomer" };
                case 1087: return new Message { RsCode = 1087, FaMessage = "شماره مشتری تکراری می باشد", EnMessage = "Duplicate Customer", Title = "OcpDuplicateCustomerId" };
                case 1088: return new Message { RsCode = 1088, FaMessage = "سامانه احراز هویت پاسخگو  نمي باشد", EnMessage = "No response from  SSO", Title = "OcpNullSsoResponse" };
                case 1089: return new Message { RsCode = 1089, FaMessage = "تاریخ پرداخت اقساط از تاریخ قرارداد کاربر بزرگتر می باشد", EnMessage = "Installment Contract Date Violation", Title = "OcpInstallmentContractDateViolation" };
                case 1090: return new Message { RsCode = 1090, FaMessage = "تمامی فیلد های لیست اقساط ، تسویه و پیش پرداخت اجباری می باشند ", EnMessage = " Null Installment And Settlement Data Code", Title = "OcpNullInstallmentAndSettlementData" };
                case 1091: return new Message { RsCode = 1091, FaMessage = "شما در طرح پرداخت آنلاین اقساطی ثبت نام نکرده اید. جهت ثبت نام در طرح به یکی از شعب بانک پاسارگاد مراجعه فرمائید. جهت آشنا شدن با طرح به راهنمای موجود در صفحه  <a href='HELP.aspx' >دستورالعمل «طرح خرید آنلاین اقساطی» برای خریدار  </a>مراجعه فرمایید ", EnMessage = "You are not registered in OCP plan. For registering please visit one of Pasargad Bank Branches.", Title = "OcpNotRegisteredUserInPlan" };
                case 1092: return new Message { RsCode = 1092, FaMessage = "اعتبار فعلی  شما در طرح خرید اقساطی {0} ریال می باشد و نمیتوانید این فاکتور را پرداخت نمایید", EnMessage = "Your current credit balance in OCP plan is <b>{0}<b/> and you can not pay this invoice", Title = "OcpNotEnoughCredit" };
                case 1093: return new Message { RsCode = 1093, FaMessage = "کاربر مورد نظر اعتبار ندارد", EnMessage = "This customer has no credit!", Title = "OcpCustomerHasNoCredit" };
                case 1094: return new Message { RsCode = 1094, FaMessage = "لیست اقساط ارسالی با فرمت استاندارد سازگار نیست", EnMessage = "Invalid installment format", Title = "OcpInvalidInstallmentFormat" };
                case 1095: return new Message { RsCode = 1095, FaMessage = "لیست تسویه های ارسالی با فرمت استاندارد سازگار نیست", EnMessage = "Invalid presettlement format", Title = "OcpInvalidSettlementFormat" };
                case 1096: return new Message { RsCode = 1096, FaMessage = "احراز هویت شما منقضی شده است .", EnMessage = "Your single sign-on has been expired", Title = "OcpSsoSessionExpired" };
                case 1097: return new Message { RsCode = 1097, FaMessage = "اعتبار نمی تواند منفی باشد.", EnMessage = "Credit should not become negative in most cases", Title = "OcpNegativeCredit" };
                case 1098: return new Message { RsCode = 1098, FaMessage = "صفحه احراز هویت دیگری باز می باشد. لطفا بعد از تکمیل فرایند ورود از آن دوباره برای احراز هویت این فاکتور اقدام کنید و یا از دکمه کنسل کردن درخواست قبلی استفاده کنید ", EnMessage = "more than one sso login request with no response is not supported. please login from that page or cancel all your previous request by clicking on below page", Title = "OcpSsoMoreThanOneNotReturnedResponseIsNotSupported" };
                case 1099: return new Message { RsCode = 1099, FaMessage = " مبلغ  مانده مجموع اقساط برای پرداخت مانده کارمزد بانک کافی نیست ", EnMessage = "There is not enough remaining amount of installments for paying commission", Title = "OcpUpdateInstallmentInvalidTotalAmountForCommissionError" };
                case 1100: return new Message { RsCode = 1100, FaMessage = "فاکتور تسویه زودتر از موعد شده است و قابل تغییر نیست", EnMessage = "Invoice is presettled and any change is not allowed", Title = "OcpUpdatePresettlementChangeNotAllowedError" };
                case 1101: return new Message { RsCode = 1101, FaMessage = "فاصله ای نامناسب در ترتیب تعداد اقساط پرداخت شده در پیش پرداخت ها وجود دارد", EnMessage = "any gap between presettlement PaidInstallmentsCount is not allowed", Title = "OcpUpdatePresettlementInvalidPaidsOrderError" };
                case 1102: return new Message { RsCode = 1102, FaMessage = "مبلغ حداقل یک پیش پرداخت برای پرداخت کارمزد بانک کافی نمیباشد", EnMessage = "There is not enough amount of at least one presettltmenet for paying Bank commission", Title = "OcpUpdatePresettlementInvalidTotalAmountForCommissionError" };
                case 1103: return new Message { RsCode = 1103, FaMessage = "تعداد کل اقساط با تعداد لیست تسویه برابر نیست", EnMessage = "number of installments should be equal to number of presettlements", Title = "OcpUpdatePresettlementInstallmentCountMismatchError" };
                case 1104: return new Message { RsCode = 1104, FaMessage = "مبالغ پیش پرداخت ها به ترتیب تعداد اقساط پرداخت شده باید نزولی باشند", EnMessage = "Amount of presettlements must be decremental when ordered by PaidInstallmentsCount param", Title = "OcpUpdatePresettlementInvalidAmountOrderError" };
                case 1105: return new Message { RsCode = 1105, FaMessage = "شرکت صادر کننده قبض طرف قرارداد با بانک نمي باشد", EnMessage = "The issuer organization of the bill has not any contracts with the bank.", Title = "InvalidBillCompany" };
                case 1106: return new Message { RsCode = 1106, FaMessage = "فاکتور اقساطی قابل بروز رسانی نیست", EnMessage = "OCP update is not allowed", Title = "OcpUpdateIsNotAllowed" };
                case 1107: return new Message { RsCode = 1107, FaMessage = "مبلغ ورودي صحيح نيست", EnMessage = "The input price is not correct.", Title = "InvalidInputAmount" };
                case 1108: return new Message { RsCode = 1108, FaMessage = "تراکنش یافت نشد", EnMessage = "Transaction fot found", Title = "TransactionNotFound" };
                case 1109: return new Message { RsCode = 1109, FaMessage = "تراکنش از نوع انتقال وجه کارت به کارت نیست", EnMessage = "Transaction type is not trasnfer from card to card", Title = "TransactionIsNotPayorder" };
                case 1110: return new Message { RsCode = 1110, FaMessage = "cvv2 خالی است", EnMessage = "Cvv2 is empty", Title = "Cvv2IsEmpty" };
                case 1111: return new Message { RsCode = 1111, FaMessage = "ماه انقضاء کارت نامعتبر است", EnMessage = "Invalid Exp month", Title = "ExpMonthIsInvalid" };
                case 1112: return new Message { RsCode = 1112, FaMessage = "سال انقضاء کارت نامعتبر است", EnMessage = "Invalid Exp year", Title = "ExpYearIsInvalid" };
                case 1113: return new Message { RsCode = 1113, FaMessage = "cvv2 نامعتبر است", EnMessage = "Cvv2 is wrong", Title = "Cvv2IsWrong" };
                case 1114: return new Message { RsCode = 1114, FaMessage = "طول رشته نامعتبر است", EnMessage = "Invalid string Length", Title = "InvalidBase64Length" };
                case 1115: return new Message { RsCode = 1115, FaMessage = "امضا نامعتبر است", EnMessage = "Invalid signature", Title = "InvalidSign" };
                case 1116: return new Message { RsCode = 1116, FaMessage = "طول بازه زمانی بیش از حد مجاز است", EnMessage = "Invalid date range", Title = "InvalidDateRange" };
                case 1117: return new Message { RsCode = 1117, FaMessage = "تاریخ پایان می بایست بزرگتر از تاریخ شروع باشد", EnMessage = "End date should be greater than Start date", Title = "EndDateShouldBeGreaterThanStartDate" };
                case 1118: return new Message { RsCode = 1118, FaMessage = "صورتحساب تایید شده قابل برگشت نیست", EnMessage = "Confirmed invoice cannot be reveresed", Title = "ConfirmedInvoiceIsNotAllowed" };
                case 1119: return new Message { RsCode = 1119, FaMessage = "خطای سيستمی", EnMessage = "Internal system error", Title = "RedisError" };
                case 1120: return new Message { RsCode = 1120, FaMessage = "فاكتور ارسالی قابل برگشت نمی‌باشد چون مقدار خواسته شده برای برگشت بیشتر از مقدار قابل برگشت که برابر با مجموع مبالغ پرداخت شده است می باشد", EnMessage = "The sent invoice cannot be reversed because refundable amount is lower than invoice amount", Title = "RefundNotAllowedHighAmount" };
                case 1121: return new Message { RsCode = 1121, FaMessage = "رکوردی با کلید یکسان در دیتابیس موجود می باشد", EnMessage = "a record with same primary key already exists", Title = "DuplicateKeyExists" };
                case 1122: return new Message { RsCode = 1122, FaMessage = "رکوردی یافت نشد", EnMessage = "No record was found.", Title = "RecordNotFoundGeneral" };
                case 1123: return new Message { RsCode = 1123, FaMessage = "خطای سرویس", EnMessage = "Error in proccessing request.", Title = "ServiceInternalError" };
                case 1124: return new Message { RsCode = 1124, FaMessage = "هیچ پیش پرداختی برای این فاکتور پیدا نشد", EnMessage = "invoice primary transfer data  is null and its value is not zero", Title = "NoPrimaryTransactionFound" };
                case 1125: return new Message { RsCode = 1125, FaMessage = "شماره موبایل قابل قبول نمیباشد", EnMessage = "Invalid Phone Number.", Title = "InvalidPhoneNumber" };
                case 1127: return new Message { RsCode = 1127, FaMessage = "به علت بروز مشکل عملیات بازیابی شماره شبا انجام نشد", EnMessage = "Failed to perform Sheba Number Recovery due to a problem.", Title = "DepositIbanFailed" };
                case 1128: return new Message { RsCode = 1128, FaMessage = "شبا نامعتبر است", EnMessage = "Invalid IBAN.", Title = "InvalidIBAN" };
                case 1129: return new Message { RsCode = 1129, FaMessage = "بانک مقصد نامعتبر است", EnMessage = "Destination bank not found.", Title = "NoBankCodeFound" };
                case 1130: return new Message { RsCode = 1130, FaMessage = "تاریخ شروع نامعتبر است", EnMessage = "Invalid start date.", Title = "InvalidStartDate" };
                case 1131: return new Message { RsCode = 1131, FaMessage = "تاریخ پایان نامعتبر است", EnMessage = "Invalid end date.", Title = "InvalidEndDate" };
                case 1132: return new Message { RsCode = 1132, FaMessage = "شماره مشتری نامعتبر است", EnMessage = "Invalid customer number.", Title = "InvalidCustomerNumber" };
                case 1133: return new Message { RsCode = 1133, FaMessage = "نام گیرنده نامعتبر است", EnMessage = "Invalid destination name.", Title = "InvalidDestName" };
                case 1134: return new Message { RsCode = 1134, FaMessage = "پارامترهای صفحه‌بندی نامعتبر است", EnMessage = "Invalid paging params.", Title = "InvalidPagingParams" };
                case 1135: return new Message { RsCode = 1135, FaMessage = "شماره مشتری یا کد ملی نامعتبر است", EnMessage = "Invalid customer number and identification number.", Title = "InvalidCustomerNumberAndIdentificationNumber" };
                case 1136: return new Message { RsCode = 1136, FaMessage = "تنها یکی از فیلدهای شماره مشتری/کد ملی را وارد نمایید", EnMessage = "Only one parameter should be filled.", Title = "OnlyOneParameterShouldBeFilled" };
                case 1137: return new Message { RsCode = 1137, FaMessage = "نوع سپرده نامعتبر است", EnMessage = "Invalid deposit type.", Title = "InvalidDepositType" };
                case 1138: return new Message { RsCode = 1138, FaMessage = "کد شعبه نامعتبر است", EnMessage = "Invalid branch code.", Title = "InvalidBranchCode" };
                case 1139: return new Message { RsCode = 1139, FaMessage = "فرمت اطلاعات شناسنامه‌ای وارد شده نامعتبر است", EnMessage = "Invalid shenasname info.", Title = "InvalidShenasnameInfo" };
                case 1140: return new Message { RsCode = 1140, FaMessage = "اطلاعات محل سکونت نامتعبر است", EnMessage = "Invalid home address.", Title = "InvalidHomeAddress" };
                case 1141: return new Message { RsCode = 1141, FaMessage = "اطلاعات محل کار  نامتعبر است", EnMessage = "Invalid work address.", Title = "InvalidWorkAddress" };
                case 1142: return new Message { RsCode = 1142, FaMessage = "تحصیلات نامتعبر است", EnMessage = "Invalid education.", Title = "InvalidEducation" };
                case 1143: return new Message { RsCode = 1143, FaMessage = "کد نوع شناسنامه نامعتبر است", EnMessage = "Invalid shenasnameh type.", Title = "InvalidShenasnamehType" };
                case 1144: return new Message { RsCode = 1144, FaMessage = "کد ملی {1} وارد شده برای مشتری {0} نا معتبر است", EnMessage = "Invalid identification number {1} for customer number {0}", Title = "InvalidIdentificationNumberForCustomerNumber" };
                case 1145: return new Message { RsCode = 1145, FaMessage = "شماره سپرده واریز سود نامعتبر است", EnMessage = "Invalid interest deposit number", Title = "InvalidInterestDepositNumber" };
                case 1146: return new Message { RsCode = 1146, FaMessage = "شماره کاربر نامعتبر است", EnMessage = "Invalid banker code", Title = "InvalidBankerCode" };
                case 1147: return new Message { RsCode = 1147, FaMessage = "شماره تلفن نامعتبر می‌باشد", EnMessage = "Invalid phone number", Title = "InvalidContactNumber" };
                case 1148: return new Message { RsCode = 1148, FaMessage = "شماره تماس اجباری است", EnMessage = "Empty contact number", Title = "EmptyContactNumber" };
                case 1149: return new Message { RsCode = 1149, FaMessage = "شماره ارجاع نامعتبر است", EnMessage = "Invalid refrence number", Title = "InvalidRefrenceNumber" };
                case 1150: return new Message { RsCode = 1150, FaMessage = "کد بانک یافت نشد", EnMessage = "BankCode not found", Title = "BankCodeNotFound" };
                case 1151: return new Message { RsCode = 1151, FaMessage = "ارز نامعتبر است", EnMessage = "Invalid swift code", Title = "InvalidSwiftCode" };
                case 1152: return new Message { RsCode = 1152, FaMessage = "شماره نامه نامعتبر است", EnMessage = "Invalid letter number", Title = "InvalidLetterNumber" };
                case 1153: return new Message { RsCode = 1153, FaMessage = "وارد کردن کد سازمان الزامی است", EnMessage = "Invalid organization id", Title = "InvalidOrganizationId" };
                case 1154: return new Message { RsCode = 1154, FaMessage = "شناسه قبض سازمانی نامعتبر می باشد", EnMessage = "Invalid organization payment id", Title = "InvalidOrganizationPaymentId" };
                case 1155: return new Message { RsCode = 1155, FaMessage = "شناسه منحصر به فرد سرویس تکراری است، سند قبلا صادر شده است", EnMessage = "Duplicate uniqueidentifier", Title = "DuplicateUniqueIdentifier" };
                case 1156: return new Message { RsCode = 1156, FaMessage = "ارزش وثیقه نامعتبر است", EnMessage = "Invalid assurance used cost", Title = "InvalidAssuranceUsedCost" };
                case 1157: return new Message { RsCode = 1157, FaMessage = "شماره پرونده وثیقه نامعتبر است", EnMessage = "Invalid assurance identifier", Title = "InvalidAssuranceIdentifier" };
                case 1158: return new Message { RsCode = 1158, FaMessage = "سریال وثیقه نامعتبر است", EnMessage = "Invalid assurance serial", Title = "InvalidAssuranceSerial" };
                case 1159: return new Message { RsCode = 1159, FaMessage = "شماره پرونده یا شماره امهالی نامعتبر است", EnMessage = "Invalid file number", Title = "InvalidFileNumber" };
                case 1160: return new Message { RsCode = 1160, FaMessage = "شماره پیام نا معتبر است", EnMessage = "Invalid UID", Title = "InvalidUID" };
                case 1161: return new Message { RsCode = 1161, FaMessage = "سپرده مورد نظر وجود ندارد", EnMessage = "Deposit not exist", Title = "DepositNotExist" };
                case 1162: return new Message { RsCode = 1162, FaMessage = "سپرده مورد نظر غیرفعال است", EnMessage = "Inactive deposit", Title = "InactiveDeposit" };
                case 1163: return new Message { RsCode = 1163, FaMessage = "ارز انتخابی برای پرداخت نامعتبر است", EnMessage = "Illegal currency for deposit", Title = "IllegalCurrencyForDeposit" };
                case 1164: return new Message { RsCode = 1164, FaMessage = "سپرده مبدا حق برداشت ندارد", EnMessage = "No withdraw right for deposit", Title = "NoWithdrawRightForDeposit" };
                case 1165: return new Message { RsCode = 1165, FaMessage = "سپرده مبدا اجازه حق برداشت ندارد", EnMessage = "Invalid deposit state withdraw blocked", Title = "InvalidDepositStateWithdrawBlocked" };
                case 1166: return new Message { RsCode = 1166, FaMessage = "اجازه برداشت از این نوع سپرده وجود ندارد", EnMessage = "Invalid withdraw tool", Title = "InvalidWithdrawTool" };
                case 1167: return new Message { RsCode = 1167, FaMessage = "سپرده بسته است", EnMessage = "Deposit state is closed", Title = "DepositStateIsClosed" };
                case 1168: return new Message { RsCode = 1168, FaMessage = "سپرده مسدود است", EnMessage = "Invalid deposit state blocked", Title = "InvalidDepositStateBlocked" };
                case 1169: return new Message { RsCode = 1169, FaMessage = "سپرده عملیاتی نیست", EnMessage = "Deposit is not operational", Title = "DepositIsNotOperational" };
                case 1170: return new Message { RsCode = 1170, FaMessage = "ارز سپرده نامعتبر است", EnMessage = "Invalid currency", Title = "InvalidCurrency" };
                case 1171: return new Message { RsCode = 1171, FaMessage = "نوع سپرده نامعتبر است", EnMessage = "Invalid transfer money type", Title = "InvalidTransferMoneyType" };
                case 1172: return new Message { RsCode = 1172, FaMessage = "سپرده مقصد حق واریز ندارد", EnMessage = "No deposit right for deposit", Title = "NoDepositRightForDeposit" };
                case 1173: return new Message { RsCode = 1173, FaMessage = "کد سرفصل اشتباه است", EnMessage = "Invalid topic", Title = "InvalidTopic" };
                case 1174: return new Message { RsCode = 1174, FaMessage = "موجودی حساب از ماکزیمم بیشتر خواهد شد", EnMessage = "ExcessMoneyError", Title = "ExcessMoneyError" };
                case 1175: return new Message { RsCode = 1175, FaMessage = "تمبر حساب کافی نیست", EnMessage = "Insufficient stamp", Title = "InsufficientStamp" };
                case 1176: return new Message { RsCode = 1176, FaMessage = "شماره قبض تکراری است", EnMessage = "Duplicate transfer money bill", Title = "DuplicateTransferMoneyBill" };
                case 1177: return new Message { RsCode = 1177, FaMessage = "این سند برگشت خورده و نمی توان آنرا برگشت زد", EnMessage = "Document already canceled", Title = "DocumentAlreadyCanceled" };
                case 1178: return new Message { RsCode = 1178, FaMessage = "اثرانگشت ارسالی نامعتبر است", EnMessage = "Invalid FingerPrint", Title = "InvalidFingerPrint" };
                case 1179: return new Message { RsCode = 1179, FaMessage = "شماره مشتری با کد ملی/ ثبت {0} به شماره سپرده {1} دسترسی ندارد", EnMessage = "Customer {0} has no access to deposit {1}", Title = "CustomerHasNoAccessToDeposit" };
                case 1180: return new Message { RsCode = 1180, FaMessage = "شماره موبایل متعلق به این مشتری نیست", EnMessage = "Customer no match mobile number", Title = "CustomerNoMatchMobileNumber" };
                case 1181: return new Message { RsCode = 1181, FaMessage = "جزئیات سند خالی است", EnMessage = "Invalid document details", Title = "InvalidDocumentDetails" };
                case 1182: return new Message { RsCode = 1182, FaMessage = "شرح سند اجباری است", EnMessage = "Invalid document title", Title = "InvalidDocumentTitle" };
                case 1183: return new Message { RsCode = 1183, FaMessage = "شرح بند سند اجباری است", EnMessage = "Invalid document comment", Title = "InvalidDocumentComment" };
                case 1184: return new Message { RsCode = 1184, FaMessage = "بند سند بدهکار وجود ندارد", EnMessage = "Invalid debtor", Title = "InvalidDebtor" };
                case 1185: return new Message { RsCode = 1185, FaMessage = "بند سند بستانکار وجود ندارد", EnMessage = "Invalid creditor", Title = "InvalidCreditor" };
                case 1186: return new Message { RsCode = 1186, FaMessage = "سند تراز نیست. اختلاف در مبلغ بدهکار و بستانکار وجود دارد", EnMessage = "Invalid creditor and debtor amount", Title = "InvalidCreditorAndDebtorAmount" };
                case 1187: return new Message { RsCode = 1187, FaMessage = "شماره سپرده یا حساب نامعتبر است", EnMessage = "Invalid deposit", Title = "InvalidDeposit" };
                case 1188: return new Message { RsCode = 1188, FaMessage = "مبلغ بازپرداخت نامعتبر است", EnMessage = "Invalid installment repayment amount", Title = "InvalidInstallmentRepaymentAmount" };
                case 1189: return new Message { RsCode = 1189, FaMessage = "نوع بازپرداخت نامعتبر است", EnMessage = "Invalid installment repayment type", Title = "InvalidInstallmentRepaymentType" };
                case 1190: return new Message { RsCode = 1190, FaMessage = "شماره سند نمی تواند خالی باشد", EnMessage = "Document number is empty", Title = "DocumentNumberIsEmpty" };
                case 1191: return new Message { RsCode = 1191, FaMessage = "سندی با این مشخصات در سیستم وجود ندارد", EnMessage = "Invalid document number", Title = "InvalidDocumentNumber" };
                case 1192: return new Message { RsCode = 1192, FaMessage = "ارزی با این مشخصات پیدا نشد", EnMessage = "Currency rate not found", Title = "CurrencyRateNotFound" };
                case 1193: return new Message { RsCode = 1193, FaMessage = "شناسه ارز نامعتبر است", EnMessage = "Invalid currency ID", Title = "InvalidCurrencyID" };
                case 1194: return new Message { RsCode = 1194, FaMessage = "مقدار نامعتبر است", EnMessage = "Invalid value", Title = "InvalidValue" };
                case 1195: return new Message { RsCode = 1195, FaMessage = "مقدار متفاوت است", EnMessage = "Value is different", Title = "DifferentValue" };
                case 1196: return new Message { RsCode = 1196, FaMessage = "خطای دیتابیس", EnMessage = "Database Error", Title = "DatabaseError" };
                case 1197: return new Message { RsCode = 1197, FaMessage = "خطای سرویس", EnMessage = "Service Error", Title = "ServiceError" };
                case 1198: return new Message { RsCode = 1198, FaMessage = "موجودی کافی نیست", EnMessage = "Not Enough Money Error", Title = "NotEnoughMoneyError" };
                case 1199: return new Message { RsCode = 1199, FaMessage = "ارور نامشخص بیزینس", EnMessage = "Unknown Business Error", Title = "UnknownBusinessError " };
                case 1200: return new Message { RsCode = 1200, FaMessage = "باکس تکراری", EnMessage = "Duplicate Box", Title = "DuplicateBox" };
                case 1201: return new Message { RsCode = 1201, FaMessage = "قفل تارگت بالانس شماره حساب پیدا نشد", EnMessage = "Account Load Banalance Lock Target Failed", Title = "AccountLoadBanalanceLockTargetFailed" };
                case 1202: return new Message { RsCode = 1202, FaMessage = "تارگت بالانس شماره حساب پیدا نشد", EnMessage = "Account Load Banalance Target Not Found", Title = "AccountLoadBanalanceTargetNotFound" };
                case 1203: return new Message { RsCode = 1203, FaMessage = "سند غیر بالاتس در تبدیل", EnMessage = "Unbalanced Document In Conversion", Title = "UnbalancedDocumentInConversion" };
                case 1204: return new Message { RsCode = 1204, FaMessage = "مقدار تراکنش گروهی ناکافی", EnMessage = "Insufficient Usergroup Transaction Amount", Title = "InsufficientUsergroupTransactionAmount" };
                case 1205: return new Message { RsCode = 1205, FaMessage = "مقدار تراکنش گروهی منتظر افزایش", EnMessage = "Waiting Request Of Increase Usergroup Transaction Amount", Title = "WaitingRequestOfIncreaseUsergroupTransactionAmount" };
                case 1206: return new Message { RsCode = 1206, FaMessage = "مقدار تراکنش گروهی مورد تایید افزایش", EnMessage = "Approved Request Of Increase Usergroup Transaction Amount", Title = "ApprovedRequestOfIncreaseUsergroupTransactionAmount" };
                case 1207: return new Message { RsCode = 1207, FaMessage = "فرمت تاریخ نامعتبر", EnMessage = "Invalid Date Format", Title = "InvalidDateFormat" };
                case 1208: return new Message { RsCode = 1208, FaMessage = "چک وجود ندارد", EnMessage = "Cheque Does Not Exist", Title = "ChequeDoesNotExist" };
                case 1209: return new Message { RsCode = 1209, FaMessage = "کد پرسنلی نامعتبر است", EnMessage = "Invalid PersonnelCode", Title = "InvalidPersonnelCode" };
                case 1210: return new Message { RsCode = 1210, FaMessage = "شناسه موسسه کیوسک نامعتبر است", EnMessage = "Invalid kiosk OrganizationCode", Title = "InvalidKioskOrganizationCode" };
                case 1211: return new Message { RsCode = 1211, FaMessage = "شناسه موسسه بن کارت نامعتبر است", EnMessage = "Invalid bon card OrganizationId", Title = "InvalidBonCardOrganizationId" };
                case 1212: return new Message { RsCode = 1212, FaMessage = "شناسه ترمینال)کیوسک( صادر کننده نامعتبر است", EnMessage = "Invalid kiosk TerminalId", Title = "InvalidKioskTerminalId" };
                case 1213: return new Message { RsCode = 1213, FaMessage = "وضعيت کارت معتبر نمي باشد", EnMessage = "Invalid card status", Title = "InvalidCardStatus" };
                case 1214: return new Message { RsCode = 1214, FaMessage = "کارت نامعتبر است", EnMessage = "Card not found", Title = "CardNotFound" };
                case 1215: return new Message { RsCode = 1215, FaMessage = "شماره حساب اصلی نامعتبر است", EnMessage = "Invalid main account number", Title = "InvalidMainAccountNumber" };
                case 1216: return new Message { RsCode = 1216, FaMessage = "شماره چک نامعتبر است", EnMessage = "Invalid Cheque Number", Title = "InvalidChequeNumber" };
                case 1217: return new Message { RsCode = 1217, FaMessage = "چک در دفترچه چک يافت نشد", EnMessage = "Cheque Not Found In Chequebook", Title = "ChequeNotFoundInChequebook" };
                case 1218: return new Message { RsCode = 1218, FaMessage = "وضعيت چک قابل تغيير نيست", EnMessage = "Could Not Change Cheque State", Title = "CouldNotChangeChequeState" };
                case 1219: return new Message { RsCode = 1219, FaMessage = "وضعيت چک نامعتبر است", EnMessage = "Invalid Cheque State", Title = "InvalidChequeState" };
                case 1220: return new Message { RsCode = 1220, FaMessage = "چک ارسال شده است", EnMessage = "Cheque Has Been Sent", Title = "ChequeHasBeenSent" };
                case 1221: return new Message { RsCode = 1221, FaMessage = "چک گم شده است", EnMessage = "Cheque Has Been Lost", Title = "ChequeHasBeenLost" };
                case 1222: return new Message { RsCode = 1222, FaMessage = "چک نامعتبر شده است", EnMessage = "Cheque Has Been Invalidated", Title = "ChequeHasBeenInvalidated" };
                case 1223: return new Message { RsCode = 1223, FaMessage = "وضعيت فيزيکي چک معتبر نيست", EnMessage = "Physical Cheque State Is Not Valid", Title = "PhysicalChequeStateIsNotValid" };
                case 1224: return new Message { RsCode = 1224, FaMessage = "چک عملياتي نيست", EnMessage = "Cheque Is Not Operational", Title = "ChequeIsNotOperational" };
                case 1225: return new Message { RsCode = 1225, FaMessage = "چک در شعبه فعلي وجود ندارد", EnMessage = "Cheque Does Not Exist In Current Branch", Title = "ChequeDoesNotExistInCurrentBranch" };
                case 1226: return new Message { RsCode = 1226, FaMessage = "هيچ چکي امکان مسدود شدن ندارد", EnMessage = "No Cheque Can Be Blocked", Title = "NoChequeCanBeBlocked" };
                case 1227: return new Message { RsCode = 1227, FaMessage = "هيچ چکي امکان آزاد سازي ندارد", EnMessage = "No Cheque Can Be Unblocked", Title = "NoChequeCanBeUnblocked" };
                case 1228: return new Message { RsCode = 1228, FaMessage = "دفترچه چک متعلق به سپرده مورد نظر نيست", EnMessage = "Chequebook Does Not Belong To Committed Deposit", Title = "ChequebookDoesNotBelongToCommittedDeposit" };
                case 1229: return new Message { RsCode = 1229, FaMessage = "شماره چک تکراري است", EnMessage = "Repeated Cheque Number", Title = "RepeatedChequeNumber" };
                case 1230: return new Message { RsCode = 1230, FaMessage = "مشخصه تغيير چک نامعتبر است", EnMessage = "Invalid Cheque Change Attribute", Title = "InvalidChequeChangeAttribute" };
                case 1231: return new Message { RsCode = 1231, FaMessage = "آخرين وضعيت چک نامعتبر است", EnMessage = "Invalid Cheque Last State", Title = "InvalidChequeLastState" };
                case 1232: return new Message { RsCode = 1232, FaMessage = "وضعيت کد چک نامعتبر است", EnMessage = "Invalid Cheque State Code", Title = "InvalidChequeStateCode" };
                case 1233: return new Message { RsCode = 1233, FaMessage = "وضعيت چک قابل استفاده نيست", EnMessage = "Cheque State Is Not Usable", Title = "ChequeStateIsNotUsable" };
                case 1234: return new Message { RsCode = 1234, FaMessage = "جريان کنترل نامعتبر است", EnMessage = "Invalid Control Flow", Title = "InvalidControlFlow" };
                case 1235: return new Message { RsCode = 1235, FaMessage = "چک متعلق به  سپرده موردنظر نيست", EnMessage = "Cheque Does Not Belong To Committed Deposit", Title = "ChequeDoesNotBelongToCommittedDeposit" };
                case 1236: return new Message { RsCode = 1236, FaMessage = "چک بلوکه شده است", EnMessage = "Cheque Is Block", Title = "ChequeIsBlock" };
                case 1237: return new Message { RsCode = 1237, FaMessage = "مبلغ سپرده تعهد شده موجودي کافي ندارد", EnMessage = "Cheque Committed Deposit Doesnot Have Enough Amount", Title = "ChequeCommittedDepositDoesnotHaveEnoughAmount" };
                case 1238: return new Message { RsCode = 1238, FaMessage = "چک مورد تاييد موجود نيست", EnMessage = "Not Exist Certified Cheque", Title = "NotExistCertifiedCheque" };
                case 1239: return new Message { RsCode = 1239, FaMessage = "اطلاعات تصحيح خالي است", EnMessage = "Empty Correction Info", Title = "EmptyCorrectionInfo" };
                case 1240: return new Message { RsCode = 1240, FaMessage = "اطلاعات تصحيح قابل وارد کردن نيست", EnMessage = "Could Not Enter Correction Info", Title = "CouldNotEnterCorrectionInfo" };
                case 1241: return new Message { RsCode = 1241, FaMessage = "چند اطلاعات تصحيح قابل وارد کردن نيست", EnMessage = "Could Not Enter Multiple Correction Info", Title = "CouldNotEnterMultipleCorrectionInfo" };
                case 1242: return new Message { RsCode = 1242, FaMessage = "استعلام صياد قبل از سپردن چک ضروري است", EnMessage = "Sayad Inquiry Is Required Before Cheque Deposit", Title = "SayadInquiryIsRequiredBeforeChequeDeposit" };
                case 1243: return new Message { RsCode = 1243, FaMessage = "شماره سريال صياد خالي است", EnMessage = "Empty Sayad Serial Number", Title = "EmptySayadSerialNumber" };
                case 1244: return new Message { RsCode = 1244, FaMessage = "سپردن چک براي استعلام ناموفق سريال صياد ممکن نيست", EnMessage = "Can Not Deposit Cheque For Unsuccessfull Sayad Serial Inquiry", Title = "CanNotDepositChequeForUnsuccessfullSayadSerialInquiry" };
                case 1245: return new Message { RsCode = 1245, FaMessage = "بانک صاحب چک معتبر نيست", EnMessage = "Invalid Cheque Owner Bank", Title = "InvalidChequeOwnerBank" };
                case 1246: return new Message { RsCode = 1246, FaMessage = "شعبه صاحب چک معتبر نيست", EnMessage = "Invalid Cheque Owner Branch", Title = "InvalidChequeOwnerBranch" };
                case 1247: return new Message { RsCode = 1247, FaMessage = "شماره چک تکراري مي باشد", EnMessage = "Duplicate Cheque Number", Title = "DuplicateChequeNumber" };
                case 1248: return new Message { RsCode = 1248, FaMessage = "وضعيت چک براي سپرده معتبر نيست", EnMessage = "Invalid Cheque State For Deposit", Title = "InvalidChequeStateForDeposit" };
                case 1249: return new Message { RsCode = 1249, FaMessage = "ارز چک معتبر نيست", EnMessage = "Invalid Cheque Currency", Title = "InvalidChequeCurrency" };
                case 1250: return new Message { RsCode = 1250, FaMessage = "تاريخ چک براي سپرده معتبر نيست", EnMessage = "Invalid Cheque Date For Deposit", Title = "InvalidChequeDateForDeposit" };
                case 1252: return new Message { RsCode = 1252, FaMessage = "مقدار چک نامعتبر است", EnMessage = "Invalid Cheque Amount", Title = "InvalidChequeAmount" };
                case 1253: return new Message { RsCode = 1253, FaMessage = "چک در سيستم موجود است", EnMessage = "Cheque Exist In System", Title = "ChequeExistInSystem" };
                case 1254: return new Message { RsCode = 1254, FaMessage = "اطلاعات چک نامعتبر است", EnMessage = "Invalid Cheque Info", Title = "InvalidChequeInfo" };
                case 1255: return new Message { RsCode = 1255, FaMessage = "سايز نام بدهکار چک نامعتبر است", EnMessage = "Invalid Length Cheque Debtor Name", Title = "InvalidLengthChequeDebtorName" };
                case 1256: return new Message { RsCode = 1256, FaMessage = "حرف نامعتبر", EnMessage = "Invalid Character", Title = "InvalidCharacter" };
                case 1257: return new Message { RsCode = 1257, FaMessage = "سپرده گذاري موسسه نمي تواند گواهي عدم پرداخت را داشته باشد", EnMessage = "Institute Deposition Can Not Has Nonpayment Certificate", Title = "InstituteDepositionCanNotHasNonpaymentCertificate" };
                case 1258: return new Message { RsCode = 1258, FaMessage = "نوع مشتري صاحب چک نامعتبر است", EnMessage = "Invalid Cheque Owner Customer Type", Title = "InvalidChequeOwnerCustomerType" };
                case 1259: return new Message { RsCode = 1259, FaMessage = "نوع دريافت چک نامعتبر است", EnMessage = "Invalid Cheque Acquire Type", Title = "InvalidChequeAcquireType" };
                case 1260: return new Message { RsCode = 1260, FaMessage = "سپرده دريافت چک نامعتبر است", EnMessage = "Invalid Cheque Acquire Deposit", Title = "InvalidChequeAcquireDeposit" };
                case 1261: return new Message { RsCode = 1261, FaMessage = "مجموع مقادير سپرده هاي چک نامعتبر است", EnMessage = "Invalid Sum Of Cheque Deposit Amounts", Title = "InvalidSumOfChequeDepositAmounts" };
                case 1262: return new Message { RsCode = 1262, FaMessage = "شماره شبا براي چک نوع سپرده گذاري دولتي لازم است", EnMessage = "Acquire Iban Is Required For Deposit Government Cheque Acquire Type", Title = "AcquireIbanIsRequiredForDepositGovernmentChequeAcquireType" };
                case 1263: return new Message { RsCode = 1263, FaMessage = "شماره قبض براي چک نوع سپرده گذاري دولتي لازم است", EnMessage = "Bill Number Is Required For Deposit Government Cheque Acquire Type", Title = "BillNumberIsRequiredForDepositGovernmentChequeAcquireType" };
                case 1264: return new Message { RsCode = 1264, FaMessage = "اطلاعات چک حامل نامعتبر است", EnMessage = "Invalid Carrier Cheque Info", Title = "InvalidCarrierChequeInfo" };
                case 1265: return new Message { RsCode = 1265, FaMessage = "اطلاعات چک حامل براي دريافت نوع چک دولتي نامعتبر است", EnMessage = "Invalid Carrier Cheque Info For Government Cheque Acquire Type", Title = "InvalidCarrierChequeInfoForGovernmentChequeAcquireType" };
                case 1266: return new Message { RsCode = 1266, FaMessage = "حساب صاحب چک معتبر نيست", EnMessage = "Invalid Cheque Owner Account", Title = "InvalidChequeOwnerAccount" };
                case 1267: return new Message { RsCode = 1267, FaMessage = "شماره شبا براي چک نوع سپرده گذاري دولتي لازم است", EnMessage = "Iban Inquiry Is Required For Deposit Government Cheque Acquire Type", Title = "IbanInquiryIsRequiredForDepositGovernmentChequeAcquireType" };
                case 1268: return new Message { RsCode = 1268, FaMessage = "شماره چک سپرده گذاري تکراري با همان شماره قبض تکراري است", EnMessage = "Duplicate Deposited Cheque Number With Same Bill Number", Title = "DuplicateDepositedChequeNumberWithSameBillNumber" };
                case 1269: return new Message { RsCode = 1269, FaMessage = "نوع صدور گواهي بانس نامعتبر است", EnMessage = "Invalid Bounce Certificate Issue Type", Title = "InvalidBounceCertificateIssueType" };
                case 1270: return new Message { RsCode = 1270, FaMessage = "نوع دريافت سپرده نامعتبر است", EnMessage = "Invalid Deposit Acquire Type", Title = "InvalidDepositAcquireType" };
                case 1271: return new Message { RsCode = 1271, FaMessage = "نوع مشتري صاحب چک نامعتبر است", EnMessage = "Invalid Owner Customer Type", Title = "InvalidOwnerCustomerType" };
                case 1272: return new Message { RsCode = 1272, FaMessage = "استعلام  صياد نامعتبر است", EnMessage = "Invalid Sayad Inquiry", Title = "InvalidSayadInquiry" };
                case 1273: return new Message { RsCode = 1273, FaMessage = "استعلام شباي دولتي انجام نشد", EnMessage = "Government Iban Inquiry Failed", Title = "GovernmentIbanInquiryFailed" };
                case 1274: return new Message { RsCode = 1274, FaMessage = "نمي توان وضعيت چک را با مبلغ مورد نظر تعيين کرد", EnMessage = "Can Not Determine Cheque State With Unclaimed Amount", Title = "CanNotDetermineChequeStateWithUnclaimedAmount" };
                case 1275: return new Message { RsCode = 1275, FaMessage = "نمي توان چک را بانس کرد", EnMessage = "Can Not Bounce Cheque", Title = "CanNotBounceCheque" };
                case 1276: return new Message { RsCode = 1276, FaMessage = "آدرس IP نامعتبر است", EnMessage = "Invalid Ip Address", Title = "InvalidIpAddress" };
                case 1278: return new Message { RsCode = 1278, FaMessage = "کد پستي نامعتبر است", EnMessage = "Invalid Postal Code", Title = "InvalidPostalCode" };
                case 1279: return new Message { RsCode = 1279, FaMessage = "عملکرد براي نوع مشتري نامعتبر است", EnMessage = "Invalid Operation For Customer Type", Title = "InvalidOperationForCustomerType" };
                case 1280: return new Message { RsCode = 1280, FaMessage = "آدرس مشتري نامعتبر است", EnMessage = "Invalid Address For Customer", Title = "InvalidAddressForCustomer" };
                case 1281: return new Message { RsCode = 1281, FaMessage = "شغل براي مشتري نامعتبر است", EnMessage = "Invalid Job For Customer", Title = "InvalidJobForCustomer" };
                case 1282: return new Message { RsCode = 1282, FaMessage = "عمليات نامعتبر است", EnMessage = "Invalid Operation", Title = "InvalidOperation" };
                case 1283: return new Message { RsCode = 1283, FaMessage = "شناسه آدرس نامعتبر است", EnMessage = "Invalid Address Id", Title = "InvalidAddressId" };
                case 1284: return new Message { RsCode = 1284, FaMessage = "شناسه جاب نامعتبر است", EnMessage = "Invalid Job Id", Title = "InvalidJobId" };
                case 1285: return new Message { RsCode = 1285, FaMessage = "شماره جاب نامعتبر", EnMessage = "Invalid Job Number", Title = "InvalidJobNumber" };
                case 1286: return new Message { RsCode = 1286, FaMessage = "شماره آدرس نامعتبر است", EnMessage = "Invalid Address Number", Title = "InvalidAddressNumber" };
                case 1287: return new Message { RsCode = 1287, FaMessage = "جاب تکراري يافت شد", EnMessage = "Duplicate Job Found", Title = "DuplicateJobFound" };
                case 1288: return new Message { RsCode = 1288, FaMessage = "جاب اجباري است", EnMessage = "Mandatory Job", Title = "MandatoryJob" };
                case 1289: return new Message { RsCode = 1289, FaMessage = "شرح جاب اجباري هست", EnMessage = "Mandatory Job Description", Title = "MandatoryJobDescription" };
                case 1290: return new Message { RsCode = 1290, FaMessage = "دين نامعتبر است", EnMessage = "Invalid Religion", Title = "InvalidReligion" };
                case 1291: return new Message { RsCode = 1291, FaMessage = "شماره تماس مشتري نامعتبر است", EnMessage = "Invalid Customer Contact Number", Title = "InvalidCustomerContactNumber" };
                case 1292: return new Message { RsCode = 1292, FaMessage = "شماره تلفن همراه نامعتبر است", EnMessage = "Invalid Cellphone Number", Title = "InvalidCellphoneNumber" };
                case 1293: return new Message { RsCode = 1293, FaMessage = "نوع شرکت نامعتبر است", EnMessage = "Invalid Company Type", Title = "InvalidCompanyType" };
                case 1294: return new Message { RsCode = 1294, FaMessage = "شماره کارمند نامعتبر  است", EnMessage = "Invalid Employee Number", Title = "InvalidEmployeeNumber" };
                case 1295: return new Message { RsCode = 1295, FaMessage = "سطح آموزشي نامعتبر است", EnMessage = "Invalid Educational Level", Title = "InvalidEducationalLevel" };
                case 1296: return new Message { RsCode = 1296, FaMessage = "بخش اقتصادي نامعتبر است", EnMessage = "Invalid Economical Section", Title = "InvalidEconomicalSection" };
                case 1297: return new Message { RsCode = 1297, FaMessage = "تاريخ ازدواج نامعتبر است", EnMessage = "Invalid Marriage Date", Title = "InvalidMarriageDate" };
                case 1298: return new Message { RsCode = 1298, FaMessage = "وضعيت ازدواج نامعتبر است", EnMessage = "Invalid Marriage Status", Title = "InvalidMarriageStatus" };
                case 1299: return new Message { RsCode = 1299, FaMessage = "ارتباط جنسي نامعتبر است", EnMessage = "Invalid Sex", Title = "InvalidSex" };
                case 1300: return new Message { RsCode = 1300, FaMessage = "طول شماره تماس مشتري نامعتبر است", EnMessage = "Invalid Customer Contact Number Length", Title = "InvalidCustomerContactNumberLength" };
                case 1301: return new Message { RsCode = 1301, FaMessage = "امضاي نامعتبر يافت شد", EnMessage = "Invalid Signature Found", Title = "InvalidSignatureFound" };
                case 1302: return new Message { RsCode = 1302, FaMessage = "مشتري خالي نامعتبر است", EnMessage = "Invalid Empty Customer", Title = "InvalidEmptyCustomer" };
                case 1303: return new Message { RsCode = 1303, FaMessage = "رتبه باشگاه نامعتبر است", EnMessage = "Invalid Clubrank", Title = "InvalidClubrank" };
                case 1304: return new Message { RsCode = 1304, FaMessage = "سطح رتبه باشگاه نامعتبر است", EnMessage = "Invalid Clubrank Level", Title = "InvalidClubrankLevel" };
                case 1305: return new Message { RsCode = 1305, FaMessage = "نوع مشتري نامعتبر است", EnMessage = "Invalid Customer Type", Title = "InvalidCustomerType" };
                case 1306: return new Message { RsCode = 1306, FaMessage = "دي سي نمي تواند جستجو کند", EnMessage = "Dc Can Not Search", Title = "DcCanNotSearch" };
                case 1307: return new Message { RsCode = 1307, FaMessage = "دي سي نمي تواند مشاهده کند", EnMessage = "Dc Can Not View", Title = "DcCanNotView" };
                case 1308: return new Message { RsCode = 1308, FaMessage = "دي سي نمي تواند واريز کند", EnMessage = "Dc Can Not Deposit", Title = "DcCanNotDeposit" };
                case 1309: return new Message { RsCode = 1309, FaMessage = "دي سي نمي تواند برداشت کند", EnMessage = "Dc Can Not Withdraw", Title = "DcCanNotWithdraw" };
                case 1310: return new Message { RsCode = 1310, FaMessage = "مقدار کل بدهي کمتر از مقدار چک است", EnMessage = "Total Debtor Amount Less Than Cheque Amount", Title = "TotalDebtorAmountLessThanChequeAmount" };
                case 1311: return new Message { RsCode = 1311, FaMessage = "مقدار کل اعتبار دهنده بدهکار صفر است", EnMessage = "Zero Debtor Creditor Item Total Amount", Title = "ZeroDebtorCreditorItemTotalAmount" };
                case 1312: return new Message { RsCode = 1312, FaMessage = "مقدار کل اعتبار دهنده بدهکار با مقدار ثابت تطابق ندارد", EnMessage = "Debtor Creditor Item Total Amount Inconsistency With Fixed Amount", Title = "DebtorCreditorItemTotalAmountInconsistencyWithFixedAmount" };
                case 1313: return new Message { RsCode = 1313, FaMessage = "فيلد خالي است", EnMessage = "Empty Field", Title = "EmptyField" };
                case 1314: return new Message { RsCode = 1314, FaMessage = "مقدار کل اعتبار دهنده بدهکار با مقدار چک مسافرتي تطابق ندارد", EnMessage = "Debtor Creditor Item Total Amount Inconsistency With Travel Cheque Amount", Title = "DebtorCreditorItemTotalAmountInconsistencyWithTravelChequeAmount" };
                case 1315: return new Message { RsCode = 1315, FaMessage = "سپرده براي سود مقصد  استفاده شده است", EnMessage = "Deposit Used For Interest Destination", Title = "DepositUsedForInterestDestination" };
                case 1316: return new Message { RsCode = 1316, FaMessage = "تعداد اقلام سپرده نامعتبر است", EnMessage = "Invalid Deposit Items Count", Title = "InvalidDepositItemsCount" };
                case 1317: return new Message { RsCode = 1317, FaMessage = "نوع تبديل سپرده نامعتبر است", EnMessage = "Invalid Transformation Deposit Type", Title = "InvalidTransformationDepositType" };
                case 1318: return new Message { RsCode = 1318, FaMessage = "تاريخ بستن سپرده نامعتبر است", EnMessage = "Invalid Deposit Close Date", Title = "InvalidDepositCloseDate" };
                case 1319: return new Message { RsCode = 1319, FaMessage = "اطلاعات حساب سپرده نامعتبر است", EnMessage = "Invalid Deposit Account Info", Title = "InvalidDepositAccountInfo" };
                case 1320: return new Message { RsCode = 1320, FaMessage = "سند در دوره مورد نظر تأييد نشده است", EnMessage = "Unconfirmed Document In Given Period", Title = "UnconfirmedDocumentInGivenPeriod" };
                case 1321: return new Message { RsCode = 1321, FaMessage = "عدد نامعتبر است", EnMessage = "Invalid Number", Title = "InvalidNumber" };
                case 1322: return new Message { RsCode = 1322, FaMessage = "نرخ بهره نامعتبر است", EnMessage = "Invalid Interest Rate", Title = "InvalidInterestRate" };
                case 1323: return new Message { RsCode = 1323, FaMessage = "جريمه بيشتر از مبلغ قابل برداشت سپرده است", EnMessage = "Penalty Is More Than Deposit Withdrawable Amount", Title = "PenaltyIsMoreThanDepositWithdrawableAmount" };
                case 1324: return new Message { RsCode = 1324, FaMessage = "مبلغ سپرده به مشتري پرداخت نشده است", EnMessage = "Not Paid Deposit Amount To Customer", Title = "NotPaidDepositAmountToCustomer" };
                case 1325: return new Message { RsCode = 1325, FaMessage = "نمي توان مبلغي را براي سپرده بسته واريز کرد", EnMessage = "Can Not Deposit Amount To Closing Deposit", Title = "CanNotDepositAmountToClosingDeposit" };
                case 1326: return new Message { RsCode = 1326, FaMessage = "نمي توانيد مبلغ اعشار بهره را واريز کنيد", EnMessage = "Can Not Deposit Interest Float Number", Title = "CanNotDepositInterestFloatNumber" };
                case 1327: return new Message { RsCode = 1327, FaMessage = "صندوق در درخواست سرويس نمي تواند بدهکار باشد", EnMessage = "Box Can Not Be Debtor In Service Call", Title = "BoxCanNotBeDebtorInServiceCall" };
                case 1328: return new Message { RsCode = 1328, FaMessage = "صندوق در درخواست سرويس نمي تواند بستانکار باشد", EnMessage = "Box Can Not Be Creditor In Service Call", Title = "BoxCanNotBeCreditorInServiceCall" };
                case 1329: return new Message { RsCode = 1329, FaMessage = "شناسه زمانبندي شده پرداخت نامعتبر است", EnMessage = "Invalid Scheduled Payment Identifier", Title = "InvalidScheduledPaymentIdentifier" };
                case 1330: return new Message { RsCode = 1330, FaMessage = "پرداخت زمانبندي شده غيرفعال است", EnMessage = "Scheduled Payment Is Inactive", Title = "ScheduledPaymentIsInactive" };
                case 1331: return new Message { RsCode = 1331, FaMessage = "تاريخ بستن سپرده نامعتبر است", EnMessage = "Invalid Close Deposit Date", Title = "InvalidCloseDepositDate" };
                case 1332: return new Message { RsCode = 1332, FaMessage = "حالت سپرده نامعتبر است", EnMessage = "Invalid Deposit State", Title = "InvalidDepositState" };
                case 1333: return new Message { RsCode = 1333, FaMessage = "نوع بستن سپرده نامعتبر است", EnMessage = "Invalid Deposit Closure Type", Title = "InvalidDepositClosureType" };
                case 1334: return new Message { RsCode = 1334, FaMessage = "سپرده مقصد حق واريز ندارد", EnMessage = "Invalid Close Deposit Document State", Title = "InvalidCloseDepositDocumentState" };
                case 1335: return new Message { RsCode = 1335, FaMessage = "تعداد نامعتبر سپرده بسته شده در روز", EnMessage = "Invalid Count Of Close Deposit In Day", Title = "InvalidCountOfCloseDepositInDay" };
                case 1336: return new Message { RsCode = 1336, FaMessage = "پرداخت زمان بندي شده نامعتبر است", EnMessage = "Invalid Scheduled Payment", Title = "InvalidScheduledPayment" };
                case 1337: return new Message { RsCode = 1337, FaMessage = "اطلاعات اس ام اس سپرده يافت نشد", EnMessage = "Not Found Deposit Sms Info", Title = "NotFoundDepositSmsInfo" };
                case 1338: return new Message { RsCode = 1338, FaMessage = "اطلاعات اس ام اس سپرده قفل مي باشد", EnMessage = "Lock Acquisition In Deposit Sms Info", Title = "LockAcquisitionInDepositSmsInfo" };
                case 1339: return new Message { RsCode = 1339, FaMessage = "مبلغ بدهکار در اطلاعات اس ام اس سپرده تعريف نشده است", EnMessage = "Not Defined Debtor Amount In Deposit Sms Info", Title = "NotDefinedDebtorAmountInDepositSmsInfo" };
                case 1340: return new Message { RsCode = 1340, FaMessage = "مبلغ وام دهنده در اطلاعات اس ام اس سپرده تعريف نشده است", EnMessage = "Not Defined Creditor Amount In Deposit Sms Info", Title = "NotDefinedCreditorAmountInDepositSmsInfo" };
                case 1341: return new Message { RsCode = 1341, FaMessage = "نوع ارتباط مشتري در اطلاعات اس ام اس سپرده نامعتبراست", EnMessage = "Invalid Customer Relation Type In Deposit Sms Info", Title = "InvalidCustomerRelationTypeInDepositSmsInfo" };
                case 1342: return new Message { RsCode = 1342, FaMessage = "بخش مشتري در اطلاعات اس ام اس سپرده نامعتبر است", EnMessage = "Invalid Customer Portion In Deposit Sms Info", Title = "InvalidCustomerPortionInDepositSmsInfo" };
                case 1343: return new Message { RsCode = 1343, FaMessage = "مشتري در سپرده ارتباطات مشتري يافت نشد", EnMessage = "Not Found Customer In Deposit Customer Relations", Title = "NotFoundCustomerInDepositCustomerRelations" };
                case 1344: return new Message { RsCode = 1344, FaMessage = "شماره مشتري در اس ام اس هاي سپرده تکراري است", EnMessage = "Duplicate Customer Number In Deposit Sms Info", Title = "DuplicateCustomerNumberInDepositSmsInfo" };
                case 1345: return new Message { RsCode = 1345, FaMessage = "شماره تلفن مشتري در اطلاعات اس ام اس سپرده تکراري است", EnMessage = "Duplicate Customer Phone Number In Deposit Sms Info", Title = "DuplicateCustomerPhoneNumberInDepositSmsInfo" };
                case 1346: return new Message { RsCode = 1346, FaMessage = "بيش از دو گواهي مانده حساب وجود دارد", EnMessage = "More Than Two Account Balance Certificate", Title = "MoreThanTwoAccountBalanceCertificate" };
                case 1347: return new Message { RsCode = 1347, FaMessage = "وارد کردن شماره سريال ضروري است", EnMessage = "Entering Serial Number Is Required", Title = "EnteringSerialNumberIsRequired" };
                case 1348: return new Message { RsCode = 1348, FaMessage = "دسترسي غير مجاز براي مشاهده سپرده", EnMessage = "Iiligal Access For View Deposit", Title = "IiligalAccessForViewDeposit" };
                case 1349: return new Message { RsCode = 1349, FaMessage = "طول کد شبا نامعتبر است", EnMessage = "Invalid Iban Length", Title = "InvalidIbanLength" };
                case 1350: return new Message { RsCode = 1350, FaMessage = "کد بانکي شبا نامعتبر است", EnMessage = "Invalid Iban Bank Code", Title = "InvalidIbanBankCode" };
                case 1351: return new Message { RsCode = 1351, FaMessage = "رقم چک اعتبار شبا نامعتبر است", EnMessage = "Invalid Iban Check Digit", Title = "InvalidIbanCheckDigit" };
                case 1352: return new Message { RsCode = 1352, FaMessage = "وضعيت نامعتبر سپرده مسدود شده است", EnMessage = "Invalid Deposit State Deposit Blocked", Title = "InvalidDepositStateDepositBlocked" };
                case 1353: return new Message { RsCode = 1353, FaMessage = "شماره قبض واريز وجه براي استعلام شباي دولتي لازم است", EnMessage = "Transfer Money Bill Number Is Required For Government Iban Inquiry", Title = "TransferMoneyBillNumberIsRequiredForGovernmentIbanInquiry" };
                case 1354: return new Message { RsCode = 1354, FaMessage = "نمي توان مبلغ سپرده را با مبلغ اعلام شده ببنديد", EnMessage = "Can Not Close Deposit With Unclaimed Amount", Title = "CanNotCloseDepositWithUnclaimedAmount" };
                case 1355: return new Message { RsCode = 1355, FaMessage = "حساب اعلام نشده يافت نشد", EnMessage = "Not Found Unclaimed Account", Title = "NotFoundUnclaimedAccount" };
                case 1356: return new Message { RsCode = 1356, FaMessage = "مبلغ حساب اعلام نشده صفر است", EnMessage = "Unclaimed Account Amount Is Zero", Title = "UnclaimedAccountAmountIsZero" };
                case 1357: return new Message { RsCode = 1357, FaMessage = "اطلاعات مربوط به شعبه نامعتبر است", EnMessage = "Invalid Branch Info", Title = "InvalidBranchInfo" };
                case 1358: return new Message { RsCode = 1358, FaMessage = "نمي توانيد اتصال را براي تحقيق در مورد شبا برقرار کنيد", EnMessage = "Can Not Establish Connection For Iban Inquiry", Title = "CanNotEstablishConnectionForIbanInquiry" };
                case 1359: return new Message { RsCode = 1359, FaMessage = "سپرده داراي حساب اعلام نشده است", EnMessage = "Deposit Has Unclaimed Account", Title = "DepositHasUnclaimedAccount" };
                case 1360: return new Message { RsCode = 1360, FaMessage = "شناسه منحصر به فرد پرونده بهره همکاران سپرده نامعتبر است", EnMessage = "Invalid Deposit Coworker Interest File Unique Identifier", Title = "InvalidDepositCoworkerInterestFileUniqueIdentifier" };
                case 1361: return new Message { RsCode = 1361, FaMessage = "شناسه اعتبار سپرده نامعتبر است", EnMessage = "Invalid Credit Deposit Identifier", Title = "InvalidCreditDepositIdentifier" };
                case 1362: return new Message { RsCode = 1362, FaMessage = "حالت سپرده بسته شده نامعتبر است", EnMessage = "Invalid Deposit State Closed", Title = "InvalidDepositStateClosed" };
                case 1363: return new Message { RsCode = 1363, FaMessage = "کد اقتصادي بخش سپرده گذاري اعتبار نامعتبر است", EnMessage = "Invalid Credit Deposit Economical Section Code", Title = "InvalidCreditDepositEconomicalSectionCode" };
                case 1364: return new Message { RsCode = 1364, FaMessage = "کد وام سپرده اعتباري نامعتبر است", EnMessage = "Invalid Credit Deposit Loan Code", Title = "InvalidCreditDepositLoanCode" };
                case 1365: return new Message { RsCode = 1365, FaMessage = "کد Isic سپرده اعتباري نامعتبر است", EnMessage = "Invalid Credit Deposit Isic Code", Title = "InvalidCreditDepositIsicCode" };
                case 1366: return new Message { RsCode = 1366, FaMessage = "اطلاعات ارزي سپرده نامعتبر است", EnMessage = "Invalid Deposit Currency Info", Title = "InvalidDepositCurrencyInfo" };
                case 1367: return new Message { RsCode = 1367, FaMessage = "براي به روزرساني حداقل مبلغ روزها با واحد انفورماتيک تماس بگيريد", EnMessage = "Contact The Informatics Unit To Update Minimum Days Amount", Title = "ContactTheInformaticsUnitToUpdateMinimumDaysAmount" };
                case 1368: return new Message { RsCode = 1368, FaMessage = "سپرده عملياتي نيست", EnMessage = "Not Operational Deposit", Title = "NotOperationalDeposit" };
                case 1369: return new Message { RsCode = 1369, FaMessage = "مبلغ براي سپرده فرم برداشت کافي  نيست", EnMessage = "Insufficient Amount For Withdraw Form Deposit", Title = "InsufficientAmountForWithdrawFormDeposit" };
                case 1370: return new Message { RsCode = 1370, FaMessage = "مقدار با مقدار آيتم متناقض است", EnMessage = "Amount Inconsistent With Item Amount", Title = "AmountInconsistentWithItemAmount" };
                case 1371: return new Message { RsCode = 1371, FaMessage = "مبلغ انتقال براي آيتم باکس مجاز نيست", EnMessage = "Transfer Amount Not Allowed For Box Item", Title = "TransferAmountNotAllowedForBoxItem" };
                case 1372: return new Message { RsCode = 1372, FaMessage = "اطلاعات سپرده براي آيتم باکس مجاز نيست", EnMessage = "Deposit Info Not Allowed For Box Item", Title = "DepositInfoNotAllowedForBoxItem" };
                case 1373: return new Message { RsCode = 1373, FaMessage = "انديس نامعتبر", EnMessage = "Invalid Index", Title = "InvalidIndex" };
                case 1374: return new Message { RsCode = 1374, FaMessage = "کد الگوي سند مشترک نامعتبر است", EnMessage = "Invalid Shared Document Template Code", Title = "InvalidSharedDocumentTemplateCode" };
                case 1375: return new Message { RsCode = 1375, FaMessage = "صورتحساب پول انتقال نامعتبر است", EnMessage = "Invalid Transfer Money Bill", Title = "InvalidTransferMoneyBill" };
                case 1376: return new Message { RsCode = 1376, FaMessage = "نوع استثناء نامعتبر است", EnMessage = "Invalid Exception Type", Title = "InvalidExceptionType" };
                case 1377: return new Message { RsCode = 1377, FaMessage = "استثناء سند", EnMessage = "Document Exception", Title = "DocumentException" };
                case 1378: return new Message { RsCode = 1378, FaMessage = "تعداد نامعتبر سپرده هاي خارجي", EnMessage = "Invalid Num Of External Deposits", Title = "InvalidNumOfExternalDeposits" };
                case 1379: return new Message { RsCode = 1379, FaMessage = "مبلغ انتقال پول نامعتبر است", EnMessage = "Invalid Transfer Money Amount", Title = "InvalidTransferMoneyAmount" };
                case 1380: return new Message { RsCode = 1380, FaMessage = "لغو سند تکراري است", EnMessage = "Duplicate Document Cancellation", Title = "DuplicateDocumentCancellation" };
                case 1381: return new Message { RsCode = 1381, FaMessage = "اطلاعات سپرده نامعتبر است", EnMessage = "Invalid Deposit Info", Title = "InvalidDepositInfo" };
                case 1382: return new Message { RsCode = 1382, FaMessage = "اطلاعات نرخ بهره براي واريز نامعتبر است", EnMessage = "Invalid Interest Info For Deposit", Title = "InvalidInterestInfoForDeposit" };
                case 1383: return new Message { RsCode = 1383, FaMessage = "سپرده ذخيره شده براي برداشت مجاز نيست", EnMessage = "Not Allowed Stored Deposit For Withdraw", Title = "NotAllowedStoredDepositForWithdraw" };
                case 1384: return new Message { RsCode = 1384, FaMessage = "تعداد موارد وام دهنده بدهکار سرريز شده است", EnMessage = "Number Of Debtor Creditor Items Overflow", Title = "NumberOfDebtorCreditorItemsOverflow" };
                case 1385: return new Message { RsCode = 1385, FaMessage = "اطلاعات نامه ناقص است", EnMessage = "Incomplete Letter Information", Title = "IncompleteLetterInformation" };
                case 1386: return new Message { RsCode = 1386, FaMessage = "علت لتر بلاک نامعتبر است", EnMessage = "Invalid Block Letter Cause", Title = "InvalidBlockLetterCause" };
                case 1387: return new Message { RsCode = 1387, FaMessage = "لغو اسناد اعلام شده", EnMessage = "Notissued Document Cancellation", Title = "NotissuedDocumentCancellation" };
                case 1388: return new Message { RsCode = 1388, FaMessage = "سپرده مبلغي براي مسدود کردن تمام ارزها ندارد", EnMessage = "Deposit Doesnot Have Amount For Blocking Per All Currencies", Title = "DepositDoesnotHaveAmountForBlockingPerAllCurrencies" };
                case 1389: return new Message { RsCode = 1389, FaMessage = "رمز عبور اضافي براي مسدود کردن سپرده", EnMessage = "Redundant Password For Blocking Deposit", Title = "RedundantPasswordForBlockingDeposit" };
                case 1390: return new Message { RsCode = 1390, FaMessage = "تاريخ دريافت نامه نامعتبر است", EnMessage = "Invalid Letter Receipt Date", Title = "InvalidLetterReceiptDate" };
                case 1391: return new Message { RsCode = 1391, FaMessage = "تاريخ آخرين مهلت نامه نامعتبر است", EnMessage = "Invalid Letter Deadline Date", Title = "InvalidLetterDeadlineDate" };
                case 1392: return new Message { RsCode = 1392, FaMessage = "مقدار بلوک نامعتبر است", EnMessage = "Invalid Block Amount", Title = "InvalidBlockAmount" };
                case 1393: return new Message { RsCode = 1393, FaMessage = "سپرده مبلغ کافي براي رفع مسدوديت تمام ارزها ندارد", EnMessage = "Deposit Doesnot Have Amount For Unblocking Per All Currencies", Title = "DepositDoesnotHaveAmountForUnblockingPerAllCurrencies" };
                case 1394: return new Message { RsCode = 1394, FaMessage = "مقدار انسداد قفل نامعتبر است", EnMessage = "Invalid Unblock Amount", Title = "InvalidUnblockAmount" };
                case 1395: return new Message { RsCode = 1395, FaMessage = "مقدار انسداد بيشتر از مقدار قابل انسداد با اين رمز عبور است", EnMessage = "Unblock Amount Is More Than Unblockable Amount With This Password", Title = "UnblockAmountIsMoreThanUnblockableAmountWithThisPassword" };
                case 1396: return new Message { RsCode = 1396, FaMessage = "رمز عبور انسداد قفل نامعتبر است", EnMessage = "Invalid Unblock Password", Title = "InvalidUnblockPassword" };
                case 1397: return new Message { RsCode = 1397, FaMessage = "امضاي کافي براي برداشتن موجود نيست", EnMessage = "Not Enough Signatures For Withdraw", Title = "NotEnoughSignaturesForWithdraw" };
                case 1398: return new Message { RsCode = 1398, FaMessage = "هيچ فرمولي در تاريخ نيست", EnMessage = "No Formula In Date", Title = "NoFormulaInDate" };
                case 1399: return new Message { RsCode = 1399, FaMessage = "مقدار انتشار بيش از مبلغ آزاد شده با اين رمز عبور است", EnMessage = "Release Amount Is More Than Released Amount With This Password", Title = "ReleaseAmountIsMoreThanReleasedAmountWithThisPassword" };
                case 1400: return new Message { RsCode = 1400, FaMessage = "مشتري در ليست سياه قرار دارد", EnMessage = "Customer Is In Black List", Title = "CustomerIsInBlackList" };
                case 1401: return new Message { RsCode = 1401, FaMessage = "موارد سوييچ خارج از محدوده است", EnMessage = "Out Of Bound Switch Items", Title = "OutOfBoundSwitchItems" };
                case 1402: return new Message { RsCode = 1402, FaMessage = "هيچ آيتم سندي و يا هيچ قالب سندي موجود نيست", EnMessage = "Zero Document Items Or No Document Template", Title = "ZeroDocumentItemsOrNoDocumentTemplate" };
                case 1403: return new Message { RsCode = 1403, FaMessage = "نوع نامعتبر بدون سپرده بدون حساب بدون سرفصل", EnMessage = "Invalid Type No Deposit No Account No Topic", Title = "InvalidTypeNoDepositNoAccountNoTopic" };
                case 1404: return new Message { RsCode = 1404, FaMessage = "خطا در زير سيستم سپرده", EnMessage = "Error In Deposit Subsystem", Title = "ErrorInDepositSubsystem" };
                case 1405: return new Message { RsCode = 1405, FaMessage = "خطا در اتصال بانک اطلاعاتي", EnMessage = "Error In Connecting Database", Title = "ErrorInConnectingDatabase" };
                case 1406: return new Message { RsCode = 1406, FaMessage = "عنصر دسته يافت نشد", EnMessage = "Category Element Not Found", Title = "CategoryElementNotFound" };
                case 1407: return new Message { RsCode = 1407, FaMessage = "شماره وثيقه معتبر نيست", EnMessage = "Invalid Accurance Number", Title = "InavlidAccuranceNumber" };
                case 1408: return new Message { RsCode = 1408, FaMessage = "نمي توان برداشت کرد", EnMessage = "Can Not Withdraw", Title = "CanNotWithdraw" };
                case 1409: return new Message { RsCode = 1409, FaMessage = "نمي توان واريز کرد", EnMessage = "Can Not Deposit", Title = "CanNotDeposit" };
                case 1410: return new Message { RsCode = 1410, FaMessage = "اطلاعات سهام نامعتبر است", EnMessage = "Invalid Stock Info", Title = "InvalidStockInfo" };
                case 1411: return new Message { RsCode = 1411, FaMessage = "اطلاعات بانکي نامعتبر است", EnMessage = "Invalid Bank Info", Title = "InvalidBankInfo" };
                case 1412: return new Message { RsCode = 1412, FaMessage = "اطلاعات پيش نويس نامعتبر است", EnMessage = "Invalid Draft Info", Title = "InvalidDraftInfo" };
                case 1413: return new Message { RsCode = 1413, FaMessage = "پيش نويس اطلاعات تکراري است", EnMessage = "Duplicate Draft Info", Title = "DuplicateDraftInfo" };
                case 1414: return new Message { RsCode = 1414, FaMessage = "مشتري غيرفعال است", EnMessage = "Inactive Customer", Title = "InactiveCustomer" };
                case 1415: return new Message { RsCode = 1415, FaMessage = "نمي توان نوع سپرده گذاري را تمديد کرد", EnMessage = "Can Not Extend Deposittype", Title = "CanNotExtendDeposittype" };
                case 1416: return new Message { RsCode = 1416, FaMessage = "بدون حق ديدن سپرده", EnMessage = "No View Deposit Right", Title = "NoViewDepositRight" };
                case 1417: return new Message { RsCode = 1417, FaMessage = "طول نامعتبر", EnMessage = "Invalid Length", Title = "InvalidLength" };
                case 1418: return new Message { RsCode = 1418, FaMessage = "شماره تراکنش نامعتبر است", EnMessage = "Invalid Transaction Number", Title = "InvalidTransactionNumber" };
                case 1419: return new Message { RsCode = 1419, FaMessage = "تعداد آيتم هاي اسناد براي انتقال پول خارجي نامعتبر  است", EnMessage = "Invalid Num Of Document Items For External Transfer Money", Title = "InvalidNumOfDocumentItemsForExternalTransferMoney" };
                case 1420: return new Message { RsCode = 1420, FaMessage = "مشتري بر خط نيست", EnMessage = "Customer Is In Not Alive", Title = "CustomerIsInNotAlive" };
                case 1421: return new Message { RsCode = 1421, FaMessage = "تاريخ انحلال سپرده خارجي نامعتبر است", EnMessage = "Invalid External Deposit Expire Date", Title = "InvalidExternalDepositExpireDate" };
                case 1422: return new Message { RsCode = 1422, FaMessage = "بانک سپرده خارجي نامعتبر است", EnMessage = "Invalid External Deposit Bank", Title = "InvalidExternalDepositBank" };
                case 1423: return new Message { RsCode = 1423, FaMessage = "شماره سپرده تکراري است", EnMessage = "Duplicate Deposit Number", Title = "DuplicateDepositNumber" };
                case 1424: return new Message { RsCode = 1424, FaMessage = "کد سازمان سپرده گذاري نامعتبر است", EnMessage = "Invalid Deposit Organization Code", Title = "InvalidDepositOrganizationCode" };
                case 1425: return new Message { RsCode = 1425, FaMessage = "کد سازمان سپرده گذاري تعريف نشده است", EnMessage = "Not Defined Deposit Organization Code", Title = "NotDefinedDepositOrganizationCode" };
                case 1426: return new Message { RsCode = 1426, FaMessage = "ساختار قبض سپرده خالي است", EnMessage = "Empty Deposit Bill Structure", Title = "EmptyDepositBillStructure" };
                case 1427: return new Message { RsCode = 1427, FaMessage = "ساختار قبض سپرده نامعتبر است", EnMessage = "Invalid Deposit Bill Structure", Title = "InvalidDepositBillStructure" };
                case 1428: return new Message { RsCode = 1428, FaMessage = "نوع بررسي سپرده خالي است", EnMessage = "Empty Deposit Check Type", Title = "EmptyDepositCheckType" };
                case 1429: return new Message { RsCode = 1429, FaMessage = "رابطه مشتري با سپرده خالي است", EnMessage = "Empty Deposit Customer Relation", Title = "EmptyDepositCustomerRelation" };
                case 1430: return new Message { RsCode = 1430, FaMessage = "رابطه مشتري با سپرده نامعتبر است", EnMessage = "Invalid Deposit Customer Relation", Title = "InvalidDepositCustomerRelation" };
                case 1431: return new Message { RsCode = 1431, FaMessage = "معرف سپرده تعريف نشده است", EnMessage = "Not Defined Deposit Introducer", Title = "NotDefinedDepositIntroducer" };
                case 1432: return new Message { RsCode = 1432, FaMessage = "اطلاعات سپرده نزديک نامعتبر است", EnMessage = "Invalid Deposit Close Info", Title = "InvalidDepositCloseInfo" };
                case 1433: return new Message { RsCode = 1433, FaMessage = "اطلاعات پشتيبان سپرده نامعتبر است", EnMessage = "Invalid Deposit Supporter Info", Title = "InvalidDepositSupporterInfo" };
                case 1434: return new Message { RsCode = 1434, FaMessage = "نمي توانيد سپرده را ببنديد", EnMessage = "Can Not Close Deposit", Title = "CanNotCloseDeposit" };
                case 1435: return new Message { RsCode = 1435, FaMessage = "سپرده با بهره پرداخت نشده است", EnMessage = "Deposit With Not Paid Off Interest", Title = "DepositWithNotPaidOffInterest" };
                case 1436: return new Message { RsCode = 1436, FaMessage = "شعبه براي سپرده نزديک نامعتبر  است", EnMessage = "Invalid Branch For Close Deposit", Title = "InvalidBranchForCloseDeposit" };
                case 1437: return new Message { RsCode = 1437, FaMessage = "نمي توانيد سپرده موافقت نامه را ببنديد", EnMessage = "Can Not Close Covenant Deposit", Title = "CanNotCloseCovenantDeposit" };
                case 1438: return new Message { RsCode = 1438, FaMessage = "نمي توانيد سپرده را براي استفاده در زير سيستم ال سي ببنديد", EnMessage = "Can Not Close Deposit For Usage In Lc Subsystem", Title = "CanNotCloseDepositForUsageInLcSubsystem" };
                case 1439: return new Message { RsCode = 1439, FaMessage = "نمي توانيد سپرده را براي استفاده در زير سيستم وام ببنديد", EnMessage = "Can Not Close Deposit For Usage In Loan Subsystem", Title = "CanNotCloseDepositForUsageInLoanSubsystem" };
                case 1440: return new Message { RsCode = 1440, FaMessage = "استثناء دسترسي", EnMessage = "Access Exception", Title = "AccessException" };
                case 1441: return new Message { RsCode = 1441, FaMessage = "استثناء داده نامعتبر ", EnMessage = "Data Invalid Exception", Title = "DataInvalidException" };
                case 1442: return new Message { RsCode = 1442, FaMessage = "استثناء داده اجباري", EnMessage = "Data Mandatory Exception", Title = "DataMandatoryException" };
                case 1443: return new Message { RsCode = 1443, FaMessage = "عمليات کامل نشد", EnMessage = "Action Not Complete Exception", Title = "ActionNotCompleteException" };
                case 1444: return new Message { RsCode = 1444, FaMessage = "استثناء اعطا شده", EnMessage = "Granted Exception", Title = "GrantedException" };
                case 1445: return new Message { RsCode = 1445, FaMessage = "استثناء تحريم عمومي شعبه", EnMessage = "Branch General Sanction Exception", Title = "BranchGeneralSanctionException" };
                case 1446: return new Message { RsCode = 1446, FaMessage = "پرونده وام غير منحصر به فرد", EnMessage = "Non Unique Loan File", Title = "NonUniqueLoanFile" };
                case 1447: return new Message { RsCode = 1447, FaMessage = "نمي توان نوع درآمد را حذف کرد", EnMessage = "Can Not Delete Income Type", Title = "CanNotDeleteIncomeType" };
                case 1448: return new Message { RsCode = 1448, FaMessage = "بدون نرخ درآمد", EnMessage = "No Income Rate", Title = "NoIncomeRate" };
                case 1449: return new Message { RsCode = 1449, FaMessage = "بدون تعداد اقساط درآمد", EnMessage = "No Income Installment Count", Title = "NoIncomeInstallmentCount" };
                case 1450: return new Message { RsCode = 1450, FaMessage = "قسط پرداخت شده است", EnMessage = "Installment Is Payed", Title = "InstallmentIsPayed" };
                case 1451: return new Message { RsCode = 1451, FaMessage = "لطفا فايل وام را انتخاب کنيد", EnMessage = "Please Choose Loanfile", Title = "PleaseChooseLoanfile" };
                case 1452: return new Message { RsCode = 1452, FaMessage = "دوره درآمد نادرست", EnMessage = "Incorrect Income Period", Title = "IncorrectIncomePeriod" };
                case 1453: return new Message { RsCode = 1453, FaMessage = "درآمد نادرست براي فروش بدهي", EnMessage = "Incorrect Income For Debt Sale", Title = "IncorrectIncomeForDebtSale" };
                case 1454: return new Message { RsCode = 1454, FaMessage = "اقساط قبلي پرداخت نشده است", EnMessage = "Previous Installments Not Payed", Title = "PreviousInstallmentsNotPayed" };
                case 1455: return new Message { RsCode = 1455, FaMessage = "نمي توان فرمول درآمد را براي تحريم عمومي ارزيابي کرد", EnMessage = "Cannot Evaluate Income Formula For General Sanction", Title = "CannotEvaluateIncomeFormulaForGeneralSanction" };
                case 1456: return new Message { RsCode = 1456, FaMessage = "به دليل مبلغ نمي توانيد قسط دريافت کنيد", EnMessage = "Can Not Receive Installment Because Of Amount", Title = "CanNotReceiveInstallmentBecauseOfAmount" };
                case 1457: return new Message { RsCode = 1457, FaMessage = "شماره سپرده يارانه همان سپرده طلبکار نيست", EnMessage = "Subsidy Deposit Number Is Not Creditor Deposit", Title = "SubsidyDepositNumberIsNotCreditorDeposit" };
                case 1458: return new Message { RsCode = 1458, FaMessage = "پرونده وام نوع وام ندارد", EnMessage = "Loan File Has Not Loan Type", Title = "LoanFileHasNotLoanType" };
                case 1459: return new Message { RsCode = 1459, FaMessage = "نوع وام يارانه منعقد نشده است", EnMessage = "Subsidy Loan Type Has Not Contract", Title = "SubsidyLoanTypeHasNotContract" };
                case 1460: return new Message { RsCode = 1460, FaMessage = "دولت پس از حل و فصل اقساط را دريافت مي کند", EnMessage = "Government Receive Installment After Settle", Title = "GovernmentReceiveInstallmentAfterSettle" };
                case 1461: return new Message { RsCode = 1461, FaMessage = "مقدار نامعتبر فرمول برابر با صفر است", EnMessage = "Invalid Formula Amount Equal To Zero", Title = "InvalidFormulaAmountEqualToZero" };
                case 1462: return new Message { RsCode = 1462, FaMessage = "نمي توانيد در اين شعبه اين عمل را انجام دهيد", EnMessage = "Can Not Do Operation In This Branch", Title = "CanNotDoOperationInThisBranch" };
                case 1463: return new Message { RsCode = 1463, FaMessage = "قسط پرداخت نشده است", EnMessage = "Installment Is Not Payed", Title = "InstallmentIsNotPayed" };
                case 1464: return new Message { RsCode = 1464, FaMessage = "دولت پس از دريافت اقساط، اقساط را دريافت مي کند", EnMessage = "Government Receive Installment After Receive Installment", Title = "GovernmentReceiveInstallmentAfterReceiveInstallment" };
                case 1465: return new Message { RsCode = 1465, FaMessage = "پس از دريافت اقساط دولت تصفيه کنيد", EnMessage = "Settle After Government Receive Installment", Title = "SettleAfterGovernmentReceiveInstallment" };
                case 1466: return new Message { RsCode = 1466, FaMessage = "نمي توانيد فايل وام شعبه را با بخش درآمد تغيير دهيد", EnMessage = "Can Not Change Branch Loanfile With Income Division", Title = "CanNotChangeBranchLoanfileWithIncomeDivision" };
                case 1467: return new Message { RsCode = 1467, FaMessage = "بهره ويژه وارد نشده است", EnMessage = "Special Interest Not Entered", Title = "SpecialInterestNotEntered" };
                case 1468: return new Message { RsCode = 1468, FaMessage = "هيچ بهره اوليه اي را با دريافت مياني انتخاب نکنيد", EnMessage = "Select No Init Interest With Intermediate Receive", Title = "SelectNoInitInterestWithIntermediateReceive" };
                case 1469: return new Message { RsCode = 1469, FaMessage = "فرمول بهره دوره استراحت بايد در نوع وام يارانه صفر باشد", EnMessage = "Break Period Interest Formula Must Be Zero In Subsidy Loan Type", Title = "BreakPeriodInterestFormulaMustBeZeroInSubsidyLoanType" };
                case 1470: return new Message { RsCode = 1470, FaMessage = "شرط يارانه موجود نيست", EnMessage = "Subsidy Condition Not Exists", Title = "SubsidyConditionNotExists" };
                case 1471: return new Message { RsCode = 1471, FaMessage = "شماره سپرده کمک هزينه سپرده طلبکار نيست", EnMessage = "Grant Deposit Number Is Not Creditor Deposit", Title = "GrantDepositNumberIsNotCreditorDeposit" };
                case 1472: return new Message { RsCode = 1472, FaMessage = "خطا در اضافه کردن شرط اعطا", EnMessage = "Error In Add Grantcondition", Title = "ErrorInAddGrantcondition" };
                case 1473: return new Message { RsCode = 1473, FaMessage = "انتخاب مرابحه است يا بهره اوليه نيست", EnMessage = "Select Is Morabehe Or Is No Init Interest", Title = "SelectIsMorabeheOrIsNoInitInterest" };
                case 1474: return new Message { RsCode = 1474, FaMessage = "شرکت بيمه عمر براي فرجه يافت نشد", EnMessage = "Life Insurance Company For Respite Not Found", Title = "LifeInsuranceCompanyForRespiteNotFound" };
                case 1475: return new Message { RsCode = 1475, FaMessage = "حساب وام موجود نيست", EnMessage = "Loan Account Not Exists", Title = "LoanAccountNotExists" };
                case 1476: return new Message { RsCode = 1476, FaMessage = "اطلاعات ناقص ضمانت نامه", EnMessage = "Incomplete Guarantor Info", Title = "IncompleteGuarantorInfo" };
                case 1477: return new Message { RsCode = 1477, FaMessage = "سرفصل بدهکار است و يکي در شعبه است", EnMessage = "Topic Is Debtor And One Per Branch", Title = "TopicIsDebtorAndOnePerBranch" };
                case 1478: return new Message { RsCode = 1478, FaMessage = "تغيير مرحله امکان پذير نيست", EnMessage = "Cannot Change Step", Title = "CannotChangeStep" };
                case 1479: return new Message { RsCode = 1479, FaMessage = "ايجاد وام موقت نامعتبر است", EnMessage = "Invalid Create Respite Loan", Title = "InvalidCreateRespiteLoan" };
                case 1480: return new Message { RsCode = 1480, FaMessage = "شماره تراکنش مطابقت ندارد", EnMessage = "Transaction Number Does Not Match", Title = "TransactionNumberDoesNotMatch" };
                case 1481: return new Message { RsCode = 1481, FaMessage = "همان عمليات در پرونده وام", EnMessage = "Same Operation On Loan File", Title = "SameOperationOnLoanFile" };
                case 1483: return new Message { RsCode = 1483, FaMessage = "فرمول را نمي توان ارزيابي کرد", EnMessage = "Cannot Evaluate Formula", Title = "CannotEvaluateFormula" };
                case 1484: return new Message { RsCode = 1484, FaMessage = "خطا در محاسبه پارامتر", EnMessage = "Error In Parameter Calculation", Title = "ErrorInParameterCalculation" };
                case 1485: return new Message { RsCode = 1485, FaMessage = "وام ساخت تبديل معتبر نيست", EnMessage = "Invalid Create Conversion Loan", Title = "InvalidCreateConversionLoan" };
                case 1486: return new Message { RsCode = 1486, FaMessage = "ارز سپرده نامعتبر است", EnMessage = "Invalid Deposit Currency", Title = "InvalidDepositCurrency" };
                case 1487: return new Message { RsCode = 1487, FaMessage = "استثناء هنگام بروزرساني مورد دريافت اقساطي رخ داده است", EnMessage = "Exception Occured While Updating Installment Receipt Item", Title = "ExceptionOccuredWhileUpdatingInstallmentReceiptItem" };
                case 1488: return new Message { RsCode = 1488, FaMessage = "پرونده وام داراي بيمه عمر موقتي نيست", EnMessage = "Loan File Has Life Insurance Can Not Be Respite", Title = "LoanFileHasLifeInsuranceCanNotBeRespite" };
                case 1489: return new Message { RsCode = 1489, FaMessage = "مکان نامعتبر براي عمليات فعلي", EnMessage = "Invalid Location For Current Operation", Title = "InvalidLocationForCurrentOperation" };
                case 1490: return new Message { RsCode = 1490, FaMessage = "سپرده مجاز به انتخاب بعنوان سپرده مبدا نيست", EnMessage = "Deposit Is Not Allowed To Be Source Deposit", Title = "DepositIsNotAllowedToBeSourceDeposit" };
                case 1491: return new Message { RsCode = 1491, FaMessage = "نمي توانيد پرونده وام را بدون شرط اعطا تغيير دهيد", EnMessage = "Can Not Change Loan File No Grant Condition", Title = "CanNotChangeLoanFileNoGrantCondition" };
                case 1492: return new Message { RsCode = 1492, FaMessage = "درآمد نادرست براي پيش خريد", EnMessage = "Incorrect Income For Buy In Advance", Title = "IncorrectIncomeForBuyInAdvance" };
                case 1493: return new Message { RsCode = 1493, FaMessage = "فرجه براي اين پرونده ممنوع است", EnMessage = "Forbidden Respite For This File", Title = "ForbiddenRespiteForThisFile" };
                case 1494: return new Message { RsCode = 1494, FaMessage = "مرحله فرمول را نمي توان ارزيابي کرد", EnMessage = "Cannot Evaluate Formula Step", Title = "CannotEvaluateFormulaStep" };
                case 1495: return new Message { RsCode = 1495, FaMessage = "پرونده والد بيمه اي ندارد", EnMessage = "Parent File Has Not Insurance", Title = "ParentFileHasNotInsurance" };
                case 1496: return new Message { RsCode = 1496, FaMessage = "بيمه عمر به طور قطع نمي تواند به صورت اقساط باشد", EnMessage = "Life Insurance In Respite Can Not In Installment", Title = "LifeInsuranceInRespiteCanNotInInstallment" };
                case 1497: return new Message { RsCode = 1497, FaMessage = "شرکت بيمه عمر بايد مشابه شرکت بيمه عمر والد باشد", EnMessage = "Life Insurance Company Must Be Same As Parent Life Insurance Company", Title = "LifeInsuranceCompanyMustBeSameAsParentLifeInsuranceCompany" };
                case 1498: return new Message { RsCode = 1498, FaMessage = "با تمديد تاريخ پايان قبل از شروع بدون بيمه عمر", EnMessage = "With Extend End Date Before Start No Life Insurance", Title = "WithExtendEndDateBeforeStartNoLifeInsurance" };
                case 1499: return new Message { RsCode = 1499, FaMessage = "نمي توان مقدار تأييد شده را محاسبه کرد", EnMessage = "Cannot Calculate Approved Amount", Title = "CannotCalculateApprovedAmount" };
                case 1500: return new Message { RsCode = 1500, FaMessage = "خطا در ارزيابي فرمول", EnMessage = "Error In Formula Evaluation", Title = "ErrorInFormulaEvaluation" };
                case 1501: return new Message { RsCode = 1501, FaMessage = "انديس قسط اشتباه است", EnMessage = "Bad Installment Index", Title = "BadInstallmentIndex" };
                case 1502: return new Message { RsCode = 1502, FaMessage = "تعداد قوانين رضايت بخش نيست", EnMessage = "Not Satisfied Rules Amount", Title = "NotSatisfiedRulesAmount" };
                case 1503: return new Message { RsCode = 1503, FaMessage = "مدت زمان تمديد بايد بيشتر از مدت زمان فعلي باشد", EnMessage = "Extend Duration Should Be Greater Than Current Duration", Title = "ExtendDurationShouldBeGreaterThanCurrentDuration" };
                case 1504: return new Message { RsCode = 1504, FaMessage = "خطا در محاسبه تاريخ", EnMessage = "Error In Date Calculation", Title = "ErrorInDateCalculation" };
                case 1505: return new Message { RsCode = 1505, FaMessage = "مقدار تصويه  نادرست", EnMessage = "Incorrect Settle Amount", Title = "IncorrectSettleAmount" };
                case 1506: return new Message { RsCode = 1506, FaMessage = "مقدار قسط مساوي يا بيشتر از مقدار تصويه است", EnMessage = "Installment Amount Equal Or More Than Settle Amount", Title = "InstallmentAmountEqualOrMoreThanSettleAmount" };
                case 1507: return new Message { RsCode = 1507, FaMessage = "بدون تاريخ محاسبه موثر", EnMessage = "No Effective Calc Date", Title = "NoEffectiveCalcDate" };
                case 1508: return new Message { RsCode = 1508, FaMessage = "درصد پيش پرداخت موقت در محدوده نيست", EnMessage = "Respite Pre Payment Percent Not In Range", Title = "RespitePrePaymentPercentNotInRange" };
                case 1509: return new Message { RsCode = 1509, FaMessage = "بهره درصد پيش پرداخت موقت در محدوده نيست", EnMessage = "Respite Interest Pre Payment Percent Not In Range", Title = "RespiteInterestPrePaymentPercentNotInRange" };
                case 1510: return new Message { RsCode = 1510, FaMessage = "نمي توانيد از پرونده تحريم عمومي در پرونده وام موقت استفاده کنيد", EnMessage = "Can Not Use General Sanction In Respite Loan File", Title = "CanNotUseGeneralSanctionInRespiteLoanFile" };
                case 1511: return new Message { RsCode = 1511, FaMessage = "فايل وام در حالت درخواست داراي فرزند موقت است", EnMessage = "Loanfile Has Respite Child In Request State", Title = "LoanfileHasRespiteChildInRequestState" };
                case 1512: return new Message { RsCode = 1512, FaMessage = "پرونده در بدهي است", EnMessage = "File In Debt", Title = "FileInDebt" };
                case 1513: return new Message { RsCode = 1513, FaMessage = "فايل وام داراي کد پرداخت عملياتي نيست", EnMessage = "Loanfile Has Not Operationalbank Paycode", Title = "LoanfileHasNotOperationalbankPaycode" };
                case 1514: return new Message { RsCode = 1514, FaMessage = "وام جريمههاي آتي دارد", EnMessage = "Loan Has Oncoming Future Penalties", Title = "LoanHasOncomingFuturePenalties" };
                case 1515: return new Message { RsCode = 1515, FaMessage = "وام فرزندان بدهي اصلاح شده دارد ", EnMessage = "Loan Has Modified Debt Children", Title = "LoanHasModifiedDebtChildren" };
                case 1516: return new Message { RsCode = 1516, FaMessage = "تاريخ محاسبه موثر آينده", EnMessage = "Future Effective Calc Date", Title = "FutureEffectiveCalcDate" };
                case 1517: return new Message { RsCode = 1517, FaMessage = "تاريخ محاسبه موثر نامعتبر", EnMessage = "Invalid Effective Calc Date", Title = "InvalidEffectiveCalcDate" };
                case 1518: return new Message { RsCode = 1518, FaMessage = "تاريخ مؤثر محاسبه پس از تاريخ پرداخت موقت است", EnMessage = "Effective Calc Date Is After Respite Payment Date", Title = "EffectiveCalcDateIsAfterRespitePaymentDate" };
                case 1519: return new Message { RsCode = 1519, FaMessage = "تاريخ تأثير بيشتر از آخرين کمک هزينه نامعتبر است", EnMessage = "Invalid Effective Date More Than Last Grant", Title = "InvalidEffectiveDateMoreThanLastGrant" };
                case 1520: return new Message { RsCode = 1520, FaMessage = "تاريخ بخشش جريمه در آينده نمي تواند باشد", EnMessage = "Penalty Remission Date Can Not Be In Future", Title = "PenaltyRemissionDateCanNotBeInFuture" };
                case 1521: return new Message { RsCode = 1521, FaMessage = "تاريخ بخشش جريمه بايد بعد از تاريخ پرداخت باشد", EnMessage = "Penalty Remission Date Is After Payment Date", Title = "PenaltyRemissionDateIsAfterPaymentDate" };
                case 1522: return new Message { RsCode = 1522, FaMessage = "تاريخ بخشش جريمه بايد بعد از تاريخ موقت باشد", EnMessage = "Penalty Remission Date Is After Respite Payment Date", Title = "PenaltyRemissionDateIsAfterRespitePaymentDate" };
                case 1523: return new Message { RsCode = 1523, FaMessage = "تاريخ موثر محاسبه قبل از تاريخ اعطاي کمک هزينه", EnMessage = "Effective Calc Date Before Grant Date", Title = "EffectiveCalcDateBeforeGrantDate" };
                case 1524: return new Message { RsCode = 1524, FaMessage = "تاريخ موثر محاسبه قبل از تاريخ شروع", EnMessage = "Effective Calc Date Before Start Date", Title = "EffectiveCalcDateBeforeStartDate" };
                case 1525: return new Message { RsCode = 1525, FaMessage = "اقساط قبلاً دريافت شده است", EnMessage = "Installment Is Received Already", Title = "InstallmentIsReceivedAlready" };
                case 1526: return new Message { RsCode = 1526, FaMessage = "بدون قسط برگشتي", EnMessage = "No Installment Back", Title = "NoInstallmentBack" };
                case 1527: return new Message { RsCode = 1527, FaMessage = "کليه اقساط براي تصويه بايد فعال باشد", EnMessage = "All Of Installment Should Be Active For Settlement", Title = "AllOfInstallmentShouldBeActiveForSettlement" };
                case 1528: return new Message { RsCode = 1528, FaMessage = "تبديل بدهي وام تعريف نشده يا نادرست است", EnMessage = "Loan Debt Conversion Not Defined Or Is False", Title = "LoanDebtConversionNotDefinedOrIsFalse" };
                case 1529: return new Message { RsCode = 1529, FaMessage = "وام تصويه شده است", EnMessage = "Loan Is Settled", Title = "LoanIsSettled" };
                case 1530: return new Message { RsCode = 1530, FaMessage = "قدم بد وام براي پرونده حل و فصل", EnMessage = "Bad Loan Step For Settle File", Title = "BadLoanStepForSettleFile" };
                case 1531: return new Message { RsCode = 1531, FaMessage = "خطاي وام دوره اي نمي تواند با مقدار اصلي خارج شود", EnMessage = "Periodic Loan Error Can Not Settle With Out Main Amount", Title = "PeriodicLoanErrorCanNotSettleWithOutMainAmount" };
                case 1532: return new Message { RsCode = 1532, FaMessage = "خطاي وام دوره اي مبلغ خالص بازگشت", EnMessage = "Periodic Loan Error Return Pure Amount", Title = "PeriodicLoanErrorReturnPureAmount" };
                case 1533: return new Message { RsCode = 1533, FaMessage = "تاريخ تأثير در آينده نامعتبر است", EnMessage = "Invalid Effective Date In Future", Title = "InvalidEffectiveDateInFuture" };
                case 1534: return new Message { RsCode = 1534, FaMessage = "تاريخ خروج نامعتبر است", EnMessage = "Invalid Quit Date", Title = "InvalidQuitDate" };
                case 1535: return new Message { RsCode = 1535, FaMessage = "ابتدا پرونده وام فرزند را تصويه  کنيد", EnMessage = "Settle Child Loan File First", Title = "SettleChildLoanFileFirst" };
                case 1536: return new Message { RsCode = 1536, FaMessage = "وضعيت والد بدهي اصلاح شده نامعتبر است", EnMessage = "Modified Debt Parent Invalid Status", Title = "ModifiedDebtParentInvalidStatus" };
                case 1537: return new Message { RsCode = 1537, FaMessage = "والد بدهي اصلاح شده پرداخت دارد", EnMessage = "Modified Debt Parent Has Payment", Title = "ModifiedDebtParentHasPayment" };
                case 1538: return new Message { RsCode = 1538, FaMessage = "داراي فرم تصويه 285  و برطرف کردن تصويه ممکن نيست", EnMessage = "Impossible Unsettle Has Settle285form", Title = "ImpossibleUnsettleHasSettle285form" };
                case 1539: return new Message { RsCode = 1539, FaMessage = "نمي توان تصويه وام را که داراي سند حذف جريمه است ،برگشت داد", EnMessage = "Can Not Unsettle Loanfile Which Has Penalty Remission Document", Title = "CanNotUnsettleLoanfileWhichHasPenaltyRemissionDocument" };
                case 1540: return new Message { RsCode = 1540, FaMessage = "نمي توان تصويه وام را که داراي وثيقه غيرفعال است، برگشت داد", EnMessage = "Can Not Unsettle Loanfile Which Has Deactive Assurance", Title = "CanNotUnsettleLoanfileWhichHasDeactiveAssurance" };
                case 1541: return new Message { RsCode = 1541, FaMessage = "نمي توان وام را که داراي تخفيف است بعد از تصويه ، برگشت داد", EnMessage = "Can Not Unsettle Loanfile Which Has Discount After Settle", Title = "CanNotUnsettleLoanfileWhichHasDiscountAfterSettle" };
                case 1542: return new Message { RsCode = 1542, FaMessage = "نمي توان تصويه پرونده وام  والد فرزند را برگشت داد", EnMessage = "Can Not Unsettle Child Parent Loan File Is Settled", Title = "CanNotUnsettleChildParentLoanFileIsSettled" };
                case 1543: return new Message { RsCode = 1543, FaMessage = "نمي توان از وثيقه براي برگشت تصويه استفاده کرد", EnMessage = "Cannot Use Assurnace For Unsettle", Title = "CannotUseAssurnaceForUnsettle" };
                case 1544: return new Message { RsCode = 1544, FaMessage = "حداکثر مقدار ماکزيمم تحريم عمومي را برطرف کنيد", EnMessage = "Unsettle Exceed Generalsaction Max Amount", Title = "UnsettleExceedGeneralsactionMaxAmount" };
                case 1545: return new Message { RsCode = 1545, FaMessage = "ابتدا بهره بازپرداخت را لغو کنيد و سپس اقساط را لغو کنيد", EnMessage = "Cancel Refund Interest Then Cancel Installment", Title = "CancelRefundInterestThenCancelInstallment" };
                case 1546: return new Message { RsCode = 1546, FaMessage = "شماره اشتباه", EnMessage = "Bad Number", Title = "BadNumber" };
                case 1547: return new Message { RsCode = 1547, FaMessage = "نمي توانيد تصويه وام را برگشت داد", EnMessage = "Can Not Un Settle Loan", Title = "CanNotUnSettleLoan" };
                case 1548: return new Message { RsCode = 1548, FaMessage = "پيشنهاد وثيقه خالي است", EnMessage = "Assurance Suggestion Is Empty", Title = "AssuranceSuggestionIsEmpty" };
                case 1549: return new Message { RsCode = 1549, FaMessage = "حد مجاز با اين شعبه تعريف نشده است", EnMessage = "Permitted Limit With This Branch Has Not Been Defined", Title = "PermittedLimitWithThisBranchHasNotBeenDefined" };
                case 1550: return new Message { RsCode = 1550, FaMessage = "حد مجاز با اين ارز و تاريخ و مرجع تأييد مشخص نشده است", EnMessage = "Permitted Limit With This Currency And Date And Approval Reference Has Not Been Defined", Title = "PermittedLimitWithThisCurrencyAndDateAndApprovalReferenceHasNotBeenDefined" };
                case 1551: return new Message { RsCode = 1551, FaMessage = "ليست گروه هاي وثيقه خالي است", EnMessage = "Assurance Group List Is Empty", Title = "AssuranceGroupListIsEmpty" };
                case 1552: return new Message { RsCode = 1552, FaMessage = "پيشنهادات وثيقه مشتري در هيچ گروه وثيقه نيست", EnMessage = "Customer Assurance Suggestions Are Not In Any Assurance Group", Title = "CustomerAssuranceSuggestionsAreNotInAnyAssuranceGroup" };
                case 1553: return new Message { RsCode = 1553, FaMessage = "تاريخ اعطاي وام دوره اي نامعتبر است", EnMessage = "Periodic Loan Invalid Period Grant Date", Title = "PeriodicLoanInvalidPeriodGrantDate" };
                case 1554: return new Message { RsCode = 1554, FaMessage = "قيمت کالا صفر است", EnMessage = "Merchandise Price Is Zero", Title = "MerchandisePriceIsZero" };
                case 1555: return new Message { RsCode = 1555, FaMessage = "کالاهاي تجاري بزرگتز از پيش پرداخت است", EnMessage = "Merchandise Gerater Than In Advance Amount", Title = "MerchandiseGeraterThanInAdvanceAmount" };
                case 1556: return new Message { RsCode = 1556, FaMessage = "پيش پرداخت در اين نوع وام نمي تواند تهي باشد", EnMessage = "Pre Payment Cannot Be Null In This Loan Type", Title = "PrePaymentCannotBeNullInThisLoanType" };
                case 1557: return new Message { RsCode = 1557, FaMessage = "چنين نوع وامي  وجود ندارد", EnMessage = "No Such Loantype", Title = "NoSuchLoantype" };
                case 1558: return new Message { RsCode = 1558, FaMessage = "مبلغ بهره نقدي ناچيز است", EnMessage = "Cash Interest Amount Is Null", Title = "CashInterestAmountIsNull" };
                case 1559: return new Message { RsCode = 1559, FaMessage = "قيمت کالا تهي است", EnMessage = "Merchandise Price Is Null", Title = "MerchandisePriceIsNull" };
                case 1560: return new Message { RsCode = 1560, FaMessage = "سود نقدي با قيمت کالا با ميزان مصوب مطابقت ندارد", EnMessage = "Cash Interest With Merchandise Price Does Not Match Approved Amount", Title = "CashInterestWithMerchandisePriceDoesNotMatchApprovedAmount" };
                case 1561: return new Message { RsCode = 1561, FaMessage = "تحريم با شرط اعطا تطابق ندارد", EnMessage = "Sanction Not Satisfy Grantcondition", Title = "SanctionNotSatisfyGrantcondition" };
                case 1562: return new Message { RsCode = 1562, FaMessage = "نمي توان دوره استراحت را محاسبه کرد", EnMessage = "Can Not Calculate Break Period", Title = "CanNotCalculateBreakPeriod" };
                case 1563: return new Message { RsCode = 1563, FaMessage = "هيچ پيشنهادي براي وثيقه نداريد", EnMessage = "No Assurance Suggestion", Title = "NoAssuranceSuggestion" };
                case 1564: return new Message { RsCode = 1564, FaMessage = "درصد نوع وثيقه نمي تواند صفر باشد", EnMessage = "Assurance Type Percent Cannot Be Zero", Title = "AssuranceTypePercentCannotBeZero" };
                case 1565: return new Message { RsCode = 1565, FaMessage = "پيشنهاد نوع وثيقه تکراري است", EnMessage = "Suggestion Duplicate Assurance Type", Title = "SuggestionDuplicateAssuranceType" };
                case 1566: return new Message { RsCode = 1566, FaMessage = "مجموع درصد پيشنهاد وثيقه کمتر از مقدار مورد نياز است", EnMessage = "Suggestion Assurance Percent Sum Less Than Need", Title = "SuggestionAssurancePercentSumLessThanNeed" };
                case 1567: return new Message { RsCode = 1567, FaMessage = "تحريم نرخ ارجح براي سازمان رضايت بخش نيست", EnMessage = "Sanction Not Satisfied Preferred Rate For Organization", Title = "SanctionNotSatisfiedPreferredRateForOrganization" };
                case 1568: return new Message { RsCode = 1568, FaMessage = "نمي توان وام ايجاد کرد", EnMessage = "Cannot Create Loan", Title = "CannotCreateLoan" };
                case 1569: return new Message { RsCode = 1569, FaMessage = "نرخ بهره نمي تواند از صفر کمتر باشد", EnMessage = "Interest Rate Can Not Be Less Than Zero", Title = "InterestRateCanNotBeLessThanZero" };
                case 1570: return new Message { RsCode = 1570, FaMessage = "نرخ ترجيح خطاي وام دوره اي و نرخ کمک هزينه بيشتر از پيش بيني نرخ بهره است", EnMessage = "Periodic Loan Error Prefer Rate And Grant Rate Is Bigger Than Predicate Interest Rate", Title = "PeriodicLoanErrorPreferRateAndGrantRateIsBiggerThanPredicateInterestRate" };
                case 1571: return new Message { RsCode = 1571, FaMessage = "حساب تاييد شده نامعتبر  براي خطاي وام دوره اي ", EnMessage = "Periodic Loan Error Invalid Aprroved Amount", Title = "PeriodicLoanErrorInvalidAprrovedAmount" };
                case 1572: return new Message { RsCode = 1572, FaMessage = "حداقل سهم مشتري صحيح نيست", EnMessage = "Min Portion Customer Share Does Not True", Title = "MinPortionCustomerShareDoesNotTrue" };
                case 1573: return new Message { RsCode = 1573, FaMessage = "اشتراک خالي است", EnMessage = "Share Is Empty", Title = "ShareIsEmpty" };
                case 1574: return new Message { RsCode = 1574, FaMessage = "مرجع تأييد متناقض است", EnMessage = "Inconsistent Approval Reference", Title = "InconsistentApprovalReference" };
                case 1575: return new Message { RsCode = 1575, FaMessage = "تحريم ، نرخ ترجيحي مشتري حالت اعطا را تامين نميکند", EnMessage = "Sanction Not Satisfy Grantcondition Customer Prefer Rate", Title = "SanctionNotSatisfyGrantconditionCustomerPreferRate" };
                case 1576: return new Message { RsCode = 1576, FaMessage = "تحريم ، نرخ ترجيحي دولتي حالت اعطا را تامين نميکند", EnMessage = "Sanction Not Satisfy Grantcondition Government Prefer Rate", Title = "SanctionNotSatisfyGrantconditionGovernmentPreferRate" };
                case 1577: return new Message { RsCode = 1577, FaMessage = "تحريم ، مدت حالت اعطا را تامين نميکند", EnMessage = "Sanction Not Satisfy Grantcondition Duration", Title = "SanctionNotSatisfyGrantconditionDuration" };
                case 1578: return new Message { RsCode = 1578, FaMessage = "تحريم ، نرخ ترجيحي حالت اعطا را تامين نميکند", EnMessage = "Sanction Not Satisfy Grantcondition Prefer Rate", Title = "SanctionNotSatisfyGrantconditionPreferRate" };
                case 1579: return new Message { RsCode = 1579, FaMessage = "زير سيستم مشتري", EnMessage = "Customer Subsystem", Title = "CustomerSubsystem" };
                case 1580: return new Message { RsCode = 1580, FaMessage = "تحريم ، مقدار حالت اعطا را تامين نميکند", EnMessage = "Sanction Not Satisfy Grantcondition Amount", Title = "SanctionNotSatisfyGrantconditionAmount" };
                case 1581: return new Message { RsCode = 1581, FaMessage = "مدت زمان تأييد شده بيشتر از مقدار درخواست شده است", EnMessage = "Approved Duration More Than Requested Amount", Title = "ApprovedDurationMoreThanRequestedAmount" };
                case 1582: return new Message { RsCode = 1582, FaMessage = "مقدار تأييد شده بيشتر از مقدار درخواست شده است", EnMessage = "Approved Amount More Than Requested Amount", Title = "ApprovedAmountMoreThanRequestedAmount" };
                case 1583: return new Message { RsCode = 1583, FaMessage = "تحريم، درصد نرخ ترجيحي حالت موقت را تامين نميکند", EnMessage = "Sanction Not Satisfy Respitecondition Pre Payment Percent", Title = "SanctionNotSatisfyRespiteconditionPrePaymentPercent" };
                case 1584: return new Message { RsCode = 1584, FaMessage = "تحريم، درصد نرخ بهره ترجيحي حالت موقت را تامين نميکند", EnMessage = "Sanction Not Satisfy Respitecondition Interest Pre Payment Percent", Title = "SanctionNotSatisfyRespiteconditionInterestPrePaymentPercent" };
                case 1585: return new Message { RsCode = 1585, FaMessage = "شماره قسط نادرست", EnMessage = "Incorrect Installment Number", Title = "IncorrectInstallmentNumber" };
                case 1586: return new Message { RsCode = 1586, FaMessage = "مشتري غيرفعال است", EnMessage = "Customer Is Deactive", Title = "CustomerIsDeactive" };
                case 1587: return new Message { RsCode = 1587, FaMessage = "مشتري چندين نقش دارد", EnMessage = "Multiple Customer Role", Title = "MultipleCustomerRole" };
                case 1588: return new Message { RsCode = 1588, FaMessage = "دليل اضافه شدن تحريم خالي است", EnMessage = "Reason For Add Sanction Is Empty", Title = "ReasonForAddSanctionIsEmpty" };
                case 1589: return new Message { RsCode = 1589, FaMessage = "فايل دسترسي غير مجاز به شاخه", EnMessage = "Branch Access Denied File", Title = "BranchAccessDeniedFile" };
                case 1590: return new Message { RsCode = 1590, FaMessage = "محصولات آماده نيستند", EnMessage = "Poducts Are Not Ready", Title = "PoductsAreNotReady" };
                case 1591: return new Message { RsCode = 1591, FaMessage = "فايل وام در صورت صدور تأييد  قرارداد دولتي، نمي تواند لغو شود", EnMessage = "Loanfile Is In Issue Contract State Approve Cannot Cancel", Title = "LoanfileIsInIssueContractStateApproveCannotCancel" };
                case 1592: return new Message { RsCode = 1592, FaMessage = "عمليات يکسان در سپرده امتياز برانچ", EnMessage = "Same Operation On Ranch Score Deposit", Title = "SameOperationOnRanchScoreDeposit" };
                case 1593: return new Message { RsCode = 1593, FaMessage = "بخش اقتصادي پرونده وام دارد و نمي تواند والد را تغيير دهد", EnMessage = "Economical Section Has Loan File And Can Not Change Parent", Title = "EconomicalSectionHasLoanFileAndCanNotChangeParent" };
                case 1594: return new Message { RsCode = 1594, FaMessage = "عمليات يکسان در انتقال امتياز درخواست ", EnMessage = "Same Operation On Transfer Score Request", Title = "SameOperationOnTransferScoreRequest" };
                case 1595: return new Message { RsCode = 1595, FaMessage = "سپرده بايد کوتاه مدت يا پس انداز يا جاري باشد", EnMessage = "Deposit Must Be Shortterm Or Saving Or Current", Title = "DepositMustBeShorttermOrSavingOrCurrent" };
                case 1596: return new Message { RsCode = 1596, FaMessage = "درصد ضمانت ضمانت دهنده خالي است", EnMessage = "Guarantor Guarantee Percent Is Null", Title = "GuarantorGuaranteePercentIsNull" };
                case 1597: return new Message { RsCode = 1597, FaMessage = "درصد ضمانت ضمانت دهنده صفر است", EnMessage = "Guarantor Guarantee Percent Is Zero", Title = "GuarantorGuaranteePercentIsZero" };
                case 1598: return new Message { RsCode = 1598, FaMessage = "درصد ضمانت ضمانت دهنده منفي است", EnMessage = "Guarantor Guarantee Percent Is Negative", Title = "GuarantorGuaranteePercentIsNegative" };
                case 1599: return new Message { RsCode = 1599, FaMessage = "درصد ضمانت ضمانت دهنده اعشار و دابل است", EnMessage = "Guarantor Guarantee Percent Is Double", Title = "GuarantorGuaranteePercentIsDouble" };
                case 1600: return new Message { RsCode = 1600, FaMessage = "درصد ضمانت ضمانت دهنده بزرگتر از صد است", EnMessage = "Guarantor Guarantee Percent Is Greater Than 100", Title = "GuarantorGuaranteePercentIsGreaterThan100" };
                case 1601: return new Message { RsCode = 1601, FaMessage = "درصد ضمانت ضمانت دهنده کمتر از صد است", EnMessage = "Guarantor Guarantee Percent Sum Is Less Than 100", Title = "GuarantorGuaranteePercentSumIsLessThan100" };
                case 1602: return new Message { RsCode = 1602, FaMessage = "مقدار استفاده نامعتبر از سپرده", EnMessage = "Invalid Deposit Usage Amount", Title = "InvalidDepositUsageAmount" };
                case 1603: return new Message { RsCode = 1603, FaMessage = "اطلاعات ناقص مشتري", EnMessage = "Incomplete Customer Info", Title = "IncompleteCustomerInfo" };
                case 1604: return new Message { RsCode = 1604, FaMessage = "خطا در تجارت سرويس سما", EnMessage = "Error In Sama Service Business", Title = "ErrorInSamaServiceBusiness" };
                case 1605: return new Message { RsCode = 1605, FaMessage = "لطفا اقساط موقت را انتخاب کنيد", EnMessage = "Please Select Respite Installment", Title = "PleaseSelectRespiteInstallment" };
                case 1606: return new Message { RsCode = 1606, FaMessage = "اعتبار سنجي وضعيت موفق نشد", EnMessage = "Condition Validation Failed", Title = "ConditionValidationFailed" };
                case 1607: return new Message { RsCode = 1607, FaMessage = "مقدار اشترامي مشتري خالي است", EnMessage = "Customer Share Amount Empty", Title = "CustomerShareAmountEmpty" };
                case 1608: return new Message { RsCode = 1608, FaMessage = "نرخ درآمد وام دوره اي نامعتبر  است", EnMessage = "Periodic Loan Invalid Revenue Rate", Title = "PeriodicLoanInvalidRevenueRate" };
                case 1609: return new Message { RsCode = 1609, FaMessage = "منابع نوع وام تعريف نشده است", EnMessage = "Loantype Resource Did Not Define", Title = "LoantypeResourceDidNotDefine" };
                case 1610: return new Message { RsCode = 1610, FaMessage = "موضوع وام غيرفعال است", EnMessage = "Loan Subject Is Deactived", Title = "LoanSubjectIsDeactived" };
                case 1611: return new Message { RsCode = 1611, FaMessage = "موضوع وام تغيير کرده است", EnMessage = "Loan Subject Is Changed", Title = "LoanSubjectIsChanged" };
                case 1612: return new Message { RsCode = 1612, FaMessage = "تاريخ پايان موضوع وام قبل از تاريخ تحويل است", EnMessage = "Loan Subject Mortgage End Date Before Than Delivery Date", Title = "LoanSubjectMortgageEndDateBeforeThanDeliveryDate" };
                case 1613: return new Message { RsCode = 1613, FaMessage = "مقدار قسط صفر است", EnMessage = "Installment Amount Zero", Title = "InstallmentAmountZero" };
                case 1614: return new Message { RsCode = 1614, FaMessage = "نمي تواند بزرگتر از مقدار باشد", EnMessage = "Cannot Bigger Than Amount", Title = "CannotBiggerThanAmount" };
                case 1615: return new Message { RsCode = 1615, FaMessage = "دوره پس از پايان تاريخ است", EnMessage = "Period Is After End Date", Title = "PeriodIsAfterEndDate" };
                case 1616: return new Message { RsCode = 1616, FaMessage = "تاريخ دوره نادرست است", EnMessage = "Incorrect Period Date", Title = "IncorrectPeriodDate" };
                case 1617: return new Message { RsCode = 1617, FaMessage = "تاريخ دوره اشتباه است", EnMessage = "Bad Period Date", Title = "BadPeriodDate" };
                case 1618: return new Message { RsCode = 1618, FaMessage = "بهره نامعتبر است", EnMessage = "Invalid Interest", Title = "InvalidInterest" };
                case 1619: return new Message { RsCode = 1619, FaMessage = "مبلغ اقساط و بهره بايد با مبلغ وام مسکن برابر باشد", EnMessage = "Installment Amount And Interest Should Be Equal Loanfile Amount And Interest", Title = "InstallmentAmountAndInterestShouldBeEqualLoanfileAmountAndInterest" };
                case 1620: return new Message { RsCode = 1620, FaMessage = "لطفا شماره سپرده را وارد کنيد", EnMessage = "Please Enter Deposit Number", Title = "PleaseEnterDepositNumber" };
                case 1621: return new Message { RsCode = 1621, FaMessage = "مبلغ اقساط بايد مبلغ وام مساوي باشد", EnMessage = "Installment Amount Should Be Equal Loanfile Amount", Title = "InstallmentAmountShouldBeEqualLoanfileAmount" };
                case 1622: return new Message { RsCode = 1622, FaMessage = " مقدار گرانت صفر است", EnMessage = "Grant Amount Is Zero", Title = "GrantAmountIsZero" };
                case 1623: return new Message { RsCode = 1623, FaMessage = "تاريخ اعطا و تحريم يکي نيست", EnMessage = "Not Same Grant And Sanction Date", Title = "NotSameGrantAndSanctionDate" };
                case 1624: return new Message { RsCode = 1624, FaMessage = "تعداد اسپرينت  وام دوره اي معتبر نيست", EnMessage = "Periodic Loan Sprint Count Is Not Valid", Title = "PeriodicLoanSprintCountIsNotValid" };
                case 1625: return new Message { RsCode = 1625, FaMessage = "تاريخ انقضاي اسپرينت  وام دوره اي بزرگتر از تاريخ انقضاي والد است ", EnMessage = "Periodic Loan Sprint Expire Date Is Bigger Than Parent Expire Date", Title = "PeriodicLoanSprintExpireDateIsBiggerThanParentExpireDate" };
                case 1626: return new Message { RsCode = 1626, FaMessage = "دوره استراحت خطاي وام دوره اي معتبر نيست", EnMessage = "Periodic Loan Error Break Period Is Not Valid", Title = "PeriodicLoanErrorBreakPeriodIsNotValid" };
                case 1627: return new Message { RsCode = 1627, FaMessage = "دوره استراحت خطاي وام دوره اي  نميتواند از نرخ انويساژ بانک بزرگتر باشد", EnMessage = "Periodic Loan Error Cannot Extend Bank Envisage Rate Is Bigger Than Customer Predicate Rate", Title = "PeriodicLoanErrorCannotExtendBankEnvisageRateIsBiggerThanCustomerPredicateRate" };
                case 1628: return new Message { RsCode = 1628, FaMessage = "بدون تحريم", EnMessage = "No Sanction", Title = "NoSanction" };
                case 1629: return new Message { RsCode = 1629, FaMessage = "وضعيت نامعتبر براي گسترش", EnMessage = "Invalid Status To Extend", Title = "InvalidStatusToExtend" };
                case 1630: return new Message { RsCode = 1630, FaMessage = "هيچ کد وام بانک مرکزي وجود ندارد", EnMessage = "No Central Bank Loan Code", Title = "NoCentralBankLoanCode" };
                case 1631: return new Message { RsCode = 1631, FaMessage = "لطفاً شماره سپرده کمک هزينه را وارد کنيد", EnMessage = "Please Enter Grant Deposit Number", Title = "PleaseEnterGrantDepositNumber" };
                case 1632: return new Message { RsCode = 1632, FaMessage = "کد وام بانک مرکزي نامعتبر است", EnMessage = "Invalid Central Bank Loan Code", Title = "InvalidCentralBankLoanCode" };
                case 1633: return new Message { RsCode = 1633, FaMessage = "کد سوئيفت وجود ندارد****", EnMessage = "No Swift Code*****", Title = "NoSwiftCode" };
                case 1634: return new Message { RsCode = 1634, FaMessage = "نوع دليل نامعتبر است", EnMessage = "Invalid Reason Type", Title = "InvalidReasonType" };
                case 1635: return new Message { RsCode = 1635, FaMessage = "ورود شناسه ي تراکنش ضروريست", EnMessage = "TransactionId is required", Title = "TransactionIdIsRequired" };
                case 1636: return new Message { RsCode = 1636, FaMessage = "رمز وارد شده صحیح نمی باشد", EnMessage = "Incorrect Pin", Title = "IncorrectPin" };
                case 1637: return new Message { RsCode = 1637, FaMessage = "آدرس بازگشت از درگاه معتبر نمی باشد", EnMessage = "Invalid Redirect Address", Title = "InvalidRedirectAddress" };
                case 1638: return new Message { RsCode = 1638, FaMessage = "برای درخواست خرید جاری پرداخت ثبت شده است", EnMessage = "PaymentExistsAlready", Title = "Payment Exists Already" };
                case 1639: return new Message { RsCode = 1639, FaMessage = "برای درخواست خرید مورد نظر یافت نشد", EnMessage = "PaymentNotFound", Title = "Payment Not Found" };
                case 1640: return new Message { RsCode = 1640, FaMessage = "خطای دریافتی از سامانه اعتبارات", EnMessage = "Hredits host exception", Title = "CreditsHostException" };
                case 1641: return new Message { RsCode = 1641, FaMessage = "وضعیت تراکنش نامعتبر است", EnMessage = "InvalidTransactionState", Title = "Invalid Transaction State" };
                case 1642: return new Message { RsCode = 1642, FaMessage = "شماره حساب واسط وجود ندارد", EnMessage = "EscrowAccountNumberNotExists", Title = "Escrow Account Number Not Exists" };
                case 1643: return new Message { RsCode = 1643, FaMessage = "اطلاعات مورد نظر دارای سابقه نمی باشد", EnMessage = "Information has no history", Title = "InformationHasNoHistory" };
                case 1644: return new Message { RsCode = 1644, FaMessage = "شناسه ي تراکنش صحیح نمی باشد", EnMessage = "TransactionId is not correct", Title = "TransactionIdIsNotCorrect" };
                case 1645: return new Message { RsCode = 1645, FaMessage = "مقدار شماره سپرده خالی است", EnMessage = "Empty Deposit Number", Title = "EmptyDepositNumber" };
                case 1646: return new Message { RsCode = 1646, FaMessage = "مقدار کلمه عبور خالی است", EnMessage = "Empty Password", Title = "EmptyPassword" };
                case 1647: return new Message { RsCode = 1647, FaMessage = "مقدار کلمه عبور جدید خالی است", EnMessage = "Empty New Password", Title = "EmptyNewPassword" };
                case 1648: return new Message { RsCode = 1648, FaMessage = "مقدار تایید کلمه عبور خالی است", EnMessage = "Empty Confirmation Password", Title = "EmptyConfirmationPassword" };
                case 1649: return new Message { RsCode = 1649, FaMessage = "مقدار کلمه عبور با تایید کلمه عبور مطابقت ندارد", EnMessage = "Password Confirmation Not Match", Title = "PasswordConfirmationNotMatch" };
                case 1650: return new Message { RsCode = 1650, FaMessage = "فرمت مقادیر وارد شده نامعتبر است", EnMessage = "Invalid value format", Title = "InvalidValueFormat" };
                case 1651: return new Message { RsCode = 1651, FaMessage = "به علت بروز مشکل عملیات شما انجام نشد", EnMessage = "Operation failed because of a problem", Title = "OperationFailedProblem" };
                case 1652: return new Message { RsCode = 1652, FaMessage = "زمان درخواست نادرست است", EnMessage = "The request time is incorrect", Title = "RequestTimeIncorrect" };
                case 1653: return new Message { RsCode = 1653, FaMessage = "در حال حاضر، عملیات دیگری با این شماره در حال انجام است", EnMessage = "Currently, another operation with this number is in progress", Title = "AnotherOperationWithNumberProgress" };
                case 1654: return new Message { RsCode = 1654, FaMessage = "اجازه ی دسترسی به این سپرده برای این کارگزار وجود ندارد", EnMessage = "This server is not allowed to access this deposit", Title = "ServerNotAllowedAccessDeposit" };
                case 1655: return new Message { RsCode = 1655, FaMessage = "مبلغ درخواست شده برای مسدودی، بیش از مبلغ مجاز این کارگزار است", EnMessage = "The amount requested to freeze is more than the authorized amount for this server", Title = "AmountReqToFreezeMoreThanAuthorizedAmount" };
                case 1656: return new Message { RsCode = 1656, FaMessage = "عملیات مسدودی / رفع مسدودی موجودی حساب تکراری است", EnMessage = "Blocking / Unblocking operations is a duplicate account", Title = "BlockingUnblockingIsDuplicate" };
                case 1657: return new Message { RsCode = 1657, FaMessage = "خطایی در دریافت اطلاعات شماره سند روی داد", EnMessage = "There was an error getting the document number information", Title = "ErrorGettingDocument" };
                case 1658: return new Message { RsCode = 1658, FaMessage = "فرمت فایل ارسالی معتبر نمی باشد", EnMessage = "Invalid format file", Title = "InvalidFormatFile" };
                case 1659: return new Message { RsCode = 1659, FaMessage = " فایل ارسالی معتبر نمی باشد", EnMessage = "Invalid Uploaded file", Title = "InvalidUploadedFile" };
                case 1660: return new Message { RsCode = 1660, FaMessage = "شناسه قبض و پرداخت نامعتبر", EnMessage = "Invalid bill and payment ID", Title = "InvalidBillAndPymentID" };
                case 1661: return new Message { RsCode = 1661, FaMessage = "قبض پرداخت نشده است", EnMessage = "The bill has not been paid", Title = "BillNotPaid" };
                case 1662: return new Message { RsCode = 1662, FaMessage = "ارتباط محدود گردیده", EnMessage = "Communication is limited", Title = "CommunicationLimited" };
                case 1663: return new Message { RsCode = 1663, FaMessage = "انجام درخواست امکان‌پذیر نمی باشد", EnMessage = "Unable to process request", Title = "UnableProcessRequest" };
                case 1664: return new Message { RsCode = 1664, FaMessage = "تراکنش تایید شده است", EnMessage = "Transaction approved", Title = "TransactionApproved" };
                case 1665: return new Message { RsCode = 1665, FaMessage = "تراکنش اصلاحیه دارد", EnMessage = "The transaction is patched", Title = "TransactionIsPatched" };
                case 1666: return new Message { RsCode = 1666, FaMessage = "شارژ درخواستی موجود نیست", EnMessage = "The requested charge is not available", Title = "RequestedChargeNotAvailable" };
                case 1667: return new Message { RsCode = 1667, FaMessage = "طبق نوع تعیین شده برای این وثیقه، این سریال نیاز به بیمه ندارد", EnMessage = "SerialDoesntNeedAssurance", Title = "Serial Doesnt Need Assurance" };
                case 1668: return new Message { RsCode = 1668, FaMessage = "ترهین وثیقه انجام نشده است. امکان ثبت بیمه وجود ندارد.", EnMessage = "NoBailBoundsAssuanceRegistrationImpossible", Title = "No Bail Bounds Assuance Registration Impossible" };
                case 1669: return new Message { RsCode = 1669, FaMessage = "تاريخ سررسيد بيمه نامه قبل از تاريخ شروع مي باشد", EnMessage = "BailBoundsDueDateInvalid", Title = "Bail Bounds Due Date Invalid" };
                case 1670: return new Message { RsCode = 1670, FaMessage = "شماره موبايل مشتري تاييد نشده است", EnMessage = "Mobile number is not confirmed", Title = "MobileNumberIsNotConfirmed" };
                case 1671: return new Message { RsCode = 1671, FaMessage = "نوع اعتبارسنجی رمز کارت، ثابت است. امکان تولید رمز پویا وجود ندارد", EnMessage = "Pin validation type is static", Title = "PinValidationTypeIsStatic" };
                case 1672: return new Message { RsCode = 1672, FaMessage = "این وثیقه قابل بیمه کردن نیست", EnMessage = "BailCantBeInsured", Title = "Bail Cant bt Insured" };
                case 1673: return new Message { RsCode = 1673, FaMessage = "شماره مشتری معتبر نیست", EnMessage = "CustomerNumberNotValid", Title = "Customer Number Not Valid" };
                case 1674: return new Message { RsCode = 1674, FaMessage = "شماره تلفن همراه یافت نشد", EnMessage = "NOT_EXIST_MOBILE_NUMBER", Title = "NotExistMobileNumber" };
                case 1675: return new Message { RsCode = 1675, FaMessage = "شماره کارت صحیح نمی باشد", EnMessage = "INVALID_PARAMETER_CARD_NUMBER", Title = "InvalidCardNumber" };
                case 1676: return new Message { RsCode = 1676, FaMessage = "کد ملی صحیح نمی باشد", EnMessage = "INVALID_PARAMETER_NATIONAL_CODE", Title = "InvalidNationalCode" };
                case 1677: return new Message { RsCode = 1677, FaMessage = "کارت برای مشتری یافت نشد", EnMessage = "CARD_NOT_EXIST_FOR_CUSTOMER", Title = "CardNotExsistForCustomer" };
                case 1678: return new Message { RsCode = 1678, FaMessage = "اطلاعات مشتری حقیقی با کد ملی ارسالی یافت نشد", EnMessage = "NOT_EXIST_REAL_CUSTOMER", Title = "NotExistCustomer" };
                case 1679: return new Message { RsCode = 1679, FaMessage = "شاخص درگاه نادرست است", EnMessage = "Invalid_GateIndex", Title = "InvalidGateIndex" };
                case 1680: return new Message { RsCode = 1680, FaMessage = "نوع درگاه را ارسال نمایید", EnMessage = "Invalid_GateType", Title = "InvalidGateType" };
                case 1681: return new Message { RsCode = 1681, FaMessage = "نام کاربری را ارسال نمایید", EnMessage = "Invalid_UserName", Title = "InvalidUserName" };
                case 1682: return new Message { RsCode = 1682, FaMessage = "کلمه عبور را ارسال نمایید", EnMessage = "Invalid_Password", Title = "InvalidPassword" };
                case 1683: return new Message { RsCode = 1683, FaMessage = "نوع تایید را ارسال نمایید", EnMessage = "Invalid_ConfirmType", Title = "InvalidConfirmType" };
                case 1684: return new Message { RsCode = 1684, FaMessage = "مبلغ کل برابر با مجموع مبالغ نیست", EnMessage = "TotalIsntEqualWithSum", Title = "Total Isnt Equal With Sum" };
                case 1685: return new Message { RsCode = 1685, FaMessage = "مبلغ وارد شده نامعتبر است", EnMessage = "AmountNotValid", Title = "Amount Not Valid" };
                case 1686: return new Message { RsCode = 1686, FaMessage = "مجموع مبلغ حساب های وارد شده و مبلغ کل برابر نیست", EnMessage = "TotalAmountNotEqualWithSum", Title = "Total Amount Not Equal With Sum" };
                case 1687: return new Message { RsCode = 1687, FaMessage = "شارژ کنوني مشترک بيش از سقف تعيين شده است.", EnMessage = "Client current charge is overridden", Title = "ClientCurrentChargeIsOverridden" };
                case 1688: return new Message { RsCode = 1688, FaMessage = "در حال حاضر عمليات مورد نظر مقدور نمي‌باشد", EnMessage = "Operation is currently unavailable", Title = "OperationIsCurrentlyUnavailable" };
                case 1689: return new Message { RsCode = 1689, FaMessage = "تمام درگاه‌هاي شارژ مشغول است.", EnMessage = "All charging gates are busy.", Title = "AllChargingGatesAreBusy." };
                case 1690: return new Message { RsCode = 1690, FaMessage = "نوع شارژ نامعتبر است", EnMessage = "Invalid charge type", Title = "InvalidChargeType" };
                case 1691: return new Message { RsCode = 1691, FaMessage = "شارژ جوانان مختص مشترکين زير 25 سال است.", EnMessage = "This type of charge is for clients under 25 years old.", Title = "ThisTypeOfChargeIsForClientsUnder25YearsOld" };
                case 1692: return new Message { RsCode = 1692, FaMessage = "مشترک مشمول طرح هديه شارژ بانوان نمي باشد.", EnMessage = "Client is not subject to the ladies charge gift plan.", Title = "SubscriberNotSubjectGiftPlan" };
                case 1693: return new Message { RsCode = 1693, FaMessage = "مشترک مشمول شارژ وفاداري نمي باشد", EnMessage = "Client is not subject to the loyalty charge.", Title = "ClientIsntSubjectToTheLoyaltyCharge" };
                case 1694: return new Message { RsCode = 1694, FaMessage = "نوع بسته صحيح نمي باشد.", EnMessage = "Invalid package type", Title = "InvalidPackageType" };
                case 1695: return new Message { RsCode = 1695, FaMessage = "مبلغ بسته صحيح نيست", EnMessage = "Invalid package amount", Title = "InvalidPackageAmount" };
                case 1696: return new Message { RsCode = 1696, FaMessage = "اعمال شارژ براي مشترکين دائمي امکان‌پذير نيست.", EnMessage = "Charging is not possible for permanent clients", Title = "ChargingIsNotPossibleForPermanentClients" };
                case 1697: return new Message { RsCode = 1697, FaMessage = "خطا در فعال‌سازي بسته", EnMessage = "Error in activating package", Title = "ErrorInActivatingPackage" };
                case 1698: return new Message { RsCode = 1698, FaMessage = "شماره تلفن در ليست سياه قرار دارد", EnMessage = "Phone number is in black list", Title = "PhoneNumberIsInBlackList" };
                case 1699: return new Message { RsCode = 1699, FaMessage = "درخواست يافت نشد.", EnMessage = "Request not found", Title = "RequestNotFound" };
                case 1700: return new Message { RsCode = 1700, FaMessage = "اين تراکنش توسط پشتيباني بررسي و حل شده است.", EnMessage = "This transaction has been reviewed and resolved by support.", Title = "TransactionHasBeenReviewedAndResolvedBySupport." };
                case 1701: return new Message { RsCode = 1701, FaMessage = "نتيجه اين تراکنش مشخص نيست، لطفا قبل از تکرار استعلام بگيريد", EnMessage = "The result of this transaction is not clear, please check before repeating.", Title = "TheResultOfThisTransactionIsNotClear" };
                case 1702: return new Message { RsCode = 1702, FaMessage = "عمليات پرداخت با موفقيت انجام شد. مبلغ قسط روز آتي از حساب شما کسر خواهد شد.", EnMessage = "Payment operation completed successfully. Next day, the installment will be withdrawn from your account", Title = "PaymentOperatioCompletedSuccessfully" };
                case 1703: return new Message { RsCode = 1703, FaMessage = "تاریخ انتخابی باید تاریخ روز جاری باشد", EnMessage = "SelectedDateMustBeToday", Title = "Selected Date Must Be Today" };
                case 1705: return new Message { RsCode = 1705, FaMessage = "هم اکنون اين شرکت سرويس دهنده اين شناسه قبض در سامانه فعال نمي باشد", EnMessage = "Provider company is not active.", Title = "ProviderCompanyIsNotActive." };
                case 1706: return new Message { RsCode = 1706, FaMessage = "شناسه قبض متعلق به برق نمي باشد", EnMessage = "The bill ID does not belong to the power company.", Title = "TheBillIdDoesNotBelongToPowerCompany." };
                case 1707: return new Message { RsCode = 1707, FaMessage = "نام کاربري يا کلمه عبور صحيح نمي باشد", EnMessage = "The UserName Or Password is incorrect", Title = "UserNameOrPasswordIsIncorrect" };
                case 1708: return new Message { RsCode = 1708, FaMessage = "شماره تلفن همراه داده شده در سيستم ثبت نشده است", EnMessage = "Mobile number is not registered in the system.", Title = "MobileNumberIsNotRegisteredInSystem" };
                case 1709: return new Message { RsCode = 1709, FaMessage = "شناسه قبض داده شده براي اين شماره موبايل ثبت نشده است", EnMessage = "The bill ID is not registered for this mobile number.", Title = "TheBillIDIsNotRegisteredForThisMobileNumber." };
                case 1710: return new Message { RsCode = 1710, FaMessage = "اين نام کاربري قبلا استفاده شده است", EnMessage = "Duplicate username", Title = "UsernameAlreadyUsed" };
                case 1711: return new Message { RsCode = 1711, FaMessage = "توکن دسترسي نا معتبر مي باشد", EnMessage = "Invalid token", Title = "InvalidToken" };
                case 1712: return new Message { RsCode = 1712, FaMessage = "شماره همراه وارد شده براي کاربر مطابقت ندارد", EnMessage = "The mobile number entered for the user does not match", Title = "MobileNumberAndUserMismatch" };
                case 1713: return new Message { RsCode = 1713, FaMessage = "پاسخ يادآوري کلمه عبور صحيح نمي باشد", EnMessage = "Response is not correct for password reminder", Title = "ResponseIsCotCorrectForPasswordReminder" };
                case 1714: return new Message { RsCode = 1714, FaMessage = "اين شماره موبايل قبلا ثبت نام کرده است", EnMessage = "This mobile number is already registered", Title = "ThisMobileNumberIsAlreadyRegistered" };
                case 1715: return new Message { RsCode = 1715, FaMessage = "اين شماره موبايل قبلا ثبت نام نکرده است", EnMessage = "This mobile number is not already registered.", Title = "ThisMobileNumberIsNotAlreadyRegistered" };
                case 1716: return new Message { RsCode = 1716, FaMessage = "کد منقضي شده است يا نا معتبر ميباشد", EnMessage = "Code expired or invalid", Title = "CodeExpiredOrOnvalid" };
                case 1717: return new Message { RsCode = 1717, FaMessage = "کد ارسال شده اشتباه است", EnMessage = "Invalid code", Title = "InvalidCode" };
                case 1718: return new Message { RsCode = 1718, FaMessage = "اشکال در اتصال به سرور پيامک", EnMessage = "There is a problem in connecting to the SMS server", Title = "ErrorInConnectiongToSMSServer" };
                case 1719: return new Message { RsCode = 1719, FaMessage = "کد پيگيري نا معتبر است", EnMessage = "Invalid tracking code", Title = "InvalidTrackingCode" };
                case 1720: return new Message { RsCode = 1720, FaMessage = "تعداد درخواست ها در واحد زمان بيش از اندازه مجاز مي باشد", EnMessage = "Requesting per unit of time is more than allowed", Title = "RequestingPerUnitOfTimeIsMoreThanAllowed" };
                case 1721: return new Message { RsCode = 1721, FaMessage = "در حال حاضر اين خدمت در دسترس نيست", EnMessage = "Service is unavailable", Title = "ServiceIsUnavailable" };
                case 1722: return new Message { RsCode = 1722, FaMessage = "شماره تلفن همراه در سيستم موجود نيست و يا اشتباه است", EnMessage = "Mobile number does not exist or incorrect.", Title = "MobileNumberDoesNotExistOrIncorrect." };
                case 1723: return new Message { RsCode = 1723, FaMessage = "تاریخ ارسال بانک نامعتبر است", EnMessage = "Invalid Bank Submission Date", Title = "InvalidBankSubmissionDate" };
                case 1724: return new Message { RsCode = 1724, FaMessage = "تاریخ پرداخت نامعتبر است", EnMessage = "Invalid Payment Date", Title = "InvalidPaymentDate" };
                case 1725: return new Message { RsCode = 1725, FaMessage = "کد روش پرداخت نا معتبر است", EnMessage = "Invalid Payment Method Code", Title = "InvalidPaymentMethodCode" };
                case 1726: return new Message { RsCode = 1726, FaMessage = "کد شرکت ارتباطات سیار در شناسه قبض نا معتبر است", EnMessage = "Invalid Mobile Communication Company Code On Bill ID", Title = "InvalidMobileCommunicationCompanyCodeOnBillID" };
                case 1727: return new Message { RsCode = 1727, FaMessage = "شماره تلفن با صفر شروع شده", EnMessage = "Phone Number Started With Zero", Title = "PhoneNumberStartedWithZero" };
                case 1728: return new Message { RsCode = 1728, FaMessage = "کد دوره نا معتبر است", EnMessage = "Invalid Course Code", Title = "InvalidCourseCode" };
                case 1729: return new Message { RsCode = 1729, FaMessage = "رقم کنترلی شناسه قبض نا معتبر است", EnMessage = "Invalid Bill ID Check Digit", Title = "InvalidBillIDCheckDigit" };
                case 1730: return new Message { RsCode = 1730, FaMessage = "رقم کنترلی اول شناسه پرداخت نا معتبر است", EnMessage = "The First Check Digit Is An Invalid Payment ID", Title = "TheFirstCheckDigitIsAnInvalidPaymentID" };
                case 1731: return new Message { RsCode = 1731, FaMessage = "رقم کنترلی دوم شناسه پرداخت نا معتبر است", EnMessage = "The Second Check Digit Is An Invalid Payment ID", Title = "TheSecondCheckDigitIsAnInvalidPaymentID" };
                case 1732: return new Message { RsCode = 1732, FaMessage = "رقم نوع وصولی در شناسه پرداخت نا معتبر است", EnMessage = "Invalid Payout Type In Payment ID", Title = "InvalidPayoutTypeInPaymentID" };
                case 1733: return new Message { RsCode = 1733, FaMessage = "رکورد تکراری", EnMessage = "Duplicate Record", Title = "DuplicateRecord" };
                case 1734: return new Message { RsCode = 1734, FaMessage = "خطای سیستمی", EnMessage = "System Error", Title = "SystemError" };
                case 1735: return new Message { RsCode = 1735, FaMessage = "تراکنش قبلا انجام شده و موفقيت آميز بوده است", EnMessage = "The transaction has been already done successfuly.", Title = "AlreadyDoneSuccessfuly" };
                case 1736: return new Message { RsCode = 1736, FaMessage = "اطلاعات ارسال شده با هم مطابقت ندارند", EnMessage = "The information sent does not match", Title = "TheInformationSentDoesNotMatch" };
                case 1737: return new Message { RsCode = 1737, FaMessage = "شماره ارجاع تكراري است", EnMessage = "The reference is duplicated.", Title = "Thereferenceisduplicated" };
                case 1738: return new Message { RsCode = 1738, FaMessage = "پارامتر OptionalMerchantData طولاني تر از حد مجاز مي باشد", EnMessage = "OptionalMerchantData length is invalid.", Title = "OptionalMerchantDatalengthisinvalid" };
                case 1739: return new Message { RsCode = 1739, FaMessage = "شماره اپراتور نامعتبر است", EnMessage = "OperatorNo is invalid.", Title = "OperatorNoisinvalid" };
                case 1740: return new Message { RsCode = 1740, FaMessage = "مقدار TerminalType نامعتبر است", EnMessage = "TerminalType is invalid.", Title = "TerminalTypeisinvalid" };
                case 1741: return new Message { RsCode = 1741, FaMessage = "محصول موجود نمي باشد", EnMessage = "Product does not exist", Title = "Productdoesnotexist" };
                case 1742: return new Message { RsCode = 1742, FaMessage = "خطا در دريافت وضعيت تراكنش", EnMessage = "Errror in gettting state of transaction", Title = "Errroringetttingstateoftransaction" };
                case 1743: return new Message { RsCode = 1743, FaMessage = "خطا در دريافت اطلاعات محصول", EnMessage = "Errror in gettting information of product", Title = "Errroringetttinginformationofproduct" };
                case 1744: return new Message { RsCode = 1744, FaMessage = "شما حق دسترسي در روز تعطيل را نداري", EnMessage = "You do not have the right to access in holyday", Title = "AccessDeniedHolyday" };
                case 1745: return new Message { RsCode = 1745, FaMessage = "را نداريد function شما حق دسترسي به اين", EnMessage = "You do not have the right to access this method", Title = "AccessDeniedMethod" };
                case 1746: return new Message { RsCode = 1746, FaMessage = "شما حق دسترسي به اين سرويس را نداريد", EnMessage = "You do not have the right to access this service", Title = "AccessDeniedService" };
                case 1747: return new Message { RsCode = 1747, FaMessage = "دسترسي هيچ يک از انواع جستجو به شما داده نشده است", EnMessage = "You are not given access to any of the search types", Title = "AccessDeniedAnySearchTypes" };
                case 1748: return new Message { RsCode = 1748, FaMessage = "شما حق هيچگونه جواب استعلام را دارا نمي باشيد", EnMessage = "You have no right to answer any inquiries", Title = "AccessDeniedAnyInquiriesAnswer" };
                case 1749: return new Message { RsCode = 1749, FaMessage = "شما در بازه زماني تعريف شده قرار نداري", EnMessage = "You are not within the defined time frame", Title = "UnspecifiedTimeInterval" };
                case 1750: return new Message { RsCode = 1750, FaMessage = "مدت زمان پاسخگويي به استعلام شما به پايان رسيده است", EnMessage = "The time to respond to your inquiry has expired", Title = "InquiryRespondTimeExpired" };
                case 1751: return new Message { RsCode = 1751, FaMessage = "مقدار مورد جستجو را وارد نماييد", EnMessage = "Enter the value you are looking for", Title = "EnterValueLookingFor" };
                case 1752: return new Message { RsCode = 1752, FaMessage = "شما امکان استعلام بر اساس اين اقلام را نداريد", EnMessage = "You cannot inquire based on these items", Title = "ImpossibilityInquireItems" };
                case 1753: return new Message { RsCode = 1753, FaMessage = "تعداد استعلام روزانه شما به پايان رسيده است", EnMessage = "Your daily inquiry number is over", Title = "OverDailyInquiry" };
                case 1754: return new Message { RsCode = 1754, FaMessage = "تعداد پاسخ ها از حد مجاز براي هر استعلام بيشتر شده است", EnMessage = "The number of responses exceeded the permissible limit for each query", Title = "OverResponsesForEachQuery" };
                case 1755: return new Message { RsCode = 1755, FaMessage = "عکس مورد نظر قابل بازيابي نيست", EnMessage = "The desired photo cannot be recovered", Title = "PhotoCannotRecovered" };
                case 1756: return new Message { RsCode = 1756, FaMessage = "مشخصات فرد قابل نمايش نمي باشد", EnMessage = "The person details cannot be displayed", Title = "PersonDetailsCannotDisplayed" };
                case 1757: return new Message { RsCode = 1757, FaMessage = "مشخصات اين فرد نياز به بررسي دارد", EnMessage = "This person profile needs to be checked", Title = "PersonProfileNeedChecked" };
                case 1758: return new Message { RsCode = 1758, FaMessage = "مشخصات اين فرد نياز به بررسي دارد", EnMessage = "With the original ID card in hand, go to the local registry office", Title = "GoRegistryOfficeByOriginalID" };
                case 1759: return new Message { RsCode = 1759, FaMessage = "يونيکد شما اشتباه است", EnMessage = "Your Unicode is wrong", Title = "WrongUnicode" };
                case 1760: return new Message { RsCode = 1760, FaMessage = "خواندن اطلاعات فرد با خطا همراه است", EnMessage = "Reading one information is associated with error", Title = "ErrorReadingInformation" };
                case 1761: return new Message { RsCode = 1761, FaMessage = "کارت هوشمند ملي شما آماده تحويل است جهت پيگيري به محل تکميل ثبت درخواست خود مراجعه نماييد", EnMessage = "Your national smart card is ready for delivery. To follow up, go to the place where your application is completed", Title = "NationalSmartCardReadyForDelivery" };
                case 1762: return new Message { RsCode = 1762, FaMessage = "جهت ارائه و يا تکميل درخواست کارت هوشمند ملي خود اقدام نماييد", EnMessage = "Apply to complete or complete your national smart card application", Title = "ApplyCompleteNationalSmartCard" };
                case 1763: return new Message { RsCode = 1763, FaMessage = "قبض مورد نظر تسويه شده است.", EnMessage = "The bill has been settled", Title = "TheBillHasBeenSettled" };
                case 1764: return new Message { RsCode = 1764, FaMessage = "کد ملي وارد شده با شماره سپرده/شبا مطابقت دارد", EnMessage = "The national code entered matches the Iban/deposit number", Title = "NationalCodeMatchesTheIban/DepositNumber" };
                case 1765: return new Message { RsCode = 1765, FaMessage = "کارت مورد نظر در حال حاضر مسدود نيست.", EnMessage = "CardIsNotBlock", Title = "CardIsNotBlock" };
                case 1766: return new Message { RsCode = 1766, FaMessage = "لطفا متن پيام را وارد کنيد.", EnMessage = "Please, Enter text message", Title = "Please,Entertextmessage" };
                case 1767: return new Message { RsCode = 1767, FaMessage = "تراکنش غير قابل بازگشت مي باشد", EnMessage = "The transaction is non-refundable", Title = "TransactionNonRefundable" };
                case 1768: return new Message { RsCode = 1768, FaMessage = "استفاده از سرویس برای کارت مجازی مجاز نیست", EnMessage = "The service is not allowed for the virtual card", Title = "ServiceNotAllowedVirtualCard" };
                case 1769: return new Message { RsCode = 1769, FaMessage = "استفاده از سرويس برای کارت بدون فیزیک مجاز نیست", EnMessage = "It is not allowed to use the service for the card without physics", Title = "ServiceNotAllowedwithoutPhysicsCard" };
                case 1770: return new Message { RsCode = 1770, FaMessage = "امکان تغییر رمز برای این کارت به دلیل مسدودی رمز دوم وجود ندارد", EnMessage = "It is not possible to change the password", Title = "ItIsNotPossibleToCchangeThePassword" };
                case 1771: return new Message { RsCode = 1771, FaMessage = "وضعیت پرونده اعتباری نامعتبر است", EnMessage = "The status of the case is invalid", Title = "InvalidStatus" };
                case 1772: return new Message { RsCode = 1772, FaMessage = "مبلغ پرداختی بیش تر از کل بدهی پرونده در این لحظه می باشد.", EnMessage = "Payment amount is more than the total debt of the case at this time", Title = "Payment amount is more than the total debt of the case at this time" };
                case 1773: return new Message { RsCode = 1773, FaMessage = "خطا در کر.", EnMessage = "Core Exception", Title = "Core Exception" };
                case 1774: return new Message { RsCode = 1774, FaMessage = "خطای داخلی", EnMessage = "Failure.Internal Error", Title = "FailureInternalError" };
                case 1775: return new Message { RsCode = 1775, FaMessage = "خطا درپردازش", EnMessage = "Processing failed.", Title = "ProcessingFailed" };
                case 1776: return new Message { RsCode = 1776, FaMessage = "فروشنده یافت نشد از شناسه صحیح یا تلفن فروشنده ثبت شده استفاده کنید.", EnMessage = "Vendor not found. Use correct ID or registered vendor phone.", Title = "VendorNotFound" };
                case 1777: return new Message { RsCode = 1777, FaMessage = "جهت احراز هویت فروشنده رمز مورد نیاز است", EnMessage = "PIN required for vendor authentication.", Title = "PINRequiredForVendorAuthentication" };
                case 1778: return new Message { RsCode = 1778, FaMessage = "رمز  نامعتبر است. تلاشهای زیادی برای احراز هویت انجام شده است. سرویس شما مسدود شده است", EnMessage = "Invalid PIN. Too many authentication attempts. Your service has been blocked.", Title = "InvalidPIN" };
                case 1779: return new Message { RsCode = 1779, FaMessage = "سرویس شما غیرفعال است", EnMessage = "Your service is disabled.  ", Title = "ServiceIsDisabled" };
                case 1780: return new Message { RsCode = 1780, FaMessage = "درخواست صورت حساب توسط فروشنده رد شده است", EnMessage = "Pay Bill request rejected by originating vendor.", Title = "PayBillRequestRejected" };
                case 1781: return new Message { RsCode = 1781, FaMessage = "زمان تائید درخواست صورت حساب منقضی شده است در صورتی که می خواهید تراکنش انجام شود لطفا دوباره سعی کنید.", EnMessage = "Pay Bill request confirmation timeout. If you wanted to accept transaction please tryagain.", Title = "PayBillRequestCnfirmationTimeout" };
                case 1782: return new Message { RsCode = 1782, FaMessage = "تراکنش تاپ آپ  ناموفق: مانده حساب نمی تواند پایین تر از حد مجاز  باشد.", EnMessage = "Topup failed: Account balance cannot be lower than limit.", Title = "TopupFailed" };
                case 1783: return new Message { RsCode = 1783, FaMessage = "مبلغ نمی تواند بالاتر از حد مجاز باشد", EnMessage = "Amount cannot be higher than limit.", Title = "AmountCannotBeHigherThanLimit" };
                case 1784: return new Message { RsCode = 1784, FaMessage = "قالب A-Party اشتباه.", EnMessage = "Wrong A-Party format.", Title = "Wrong A-PartyFormat" };
                case 1785: return new Message { RsCode = 1785, FaMessage = " جزئیات تراکنش یافت نشد.", EnMessage = "No transaction details found.", Title = "NoTransactionDetailsFound" };
                case 1786: return new Message { RsCode = 1786, FaMessage = "تراکنش با شناسه خارجی ارسالی در حال حاضر پردازش است.", EnMessage = "Transaction with given external Id was already processed.", Title = "TransactionWithGivenExternalIdWasAlreadyProcessed" };
                case 1787: return new Message { RsCode = 1787, FaMessage = "جزئیات تاپ آپ فرستنده یافت نمی شود", EnMessage = "Topup details of the Sender is not found", Title = "TopupDetailsOfTheSenderIsNotFound" };
                case 1788: return new Message { RsCode = 1788, FaMessage = "جزئیات تاپ آپ دریافت کننده یافت نمی شود", EnMessage = "Topup details of the Receiver is not found", Title = "TopupDetailsOfTheReceiverIsNotFound" };
                case 1789: return new Message { RsCode = 1789, FaMessage = "مشترک ارسال کننده یافت نمی شود", EnMessage = "Sender Subscriber is not found", Title = "SenderSubscriberNotFound" };
                case 1790: return new Message { RsCode = 1790, FaMessage = "مشترک یافت نشد", EnMessage = "Subscriber not found", Title = "SubscriberNotFound" };
                case 1791: return new Message { RsCode = 1791, FaMessage = "حساب فرستنده غیرفعال است", EnMessage = "Sender Account is Disabled", Title = "SenderAccountIsDisabled" };
                case 1792: return new Message { RsCode = 1792, FaMessage = "حساب گیرنده غیرفعال است", EnMessage = "Receiver Account is Disabled", Title = "ReceiverAccountIsDisabled" };
                case 1793: return new Message { RsCode = 1793, FaMessage = "نمی توان پول را به شماره شخصی خود انتقال داد", EnMessage = "Cannot transfer money to one’s own number", Title = "CannotTransferMoneyToOne’sOwnNumber" };
                case 1794: return new Message { RsCode = 1794, FaMessage = "این سری از شماره موبایل برای تراکنش ممنوع است", EnMessage = "This series of Mobile number is barred for transactions", Title = "ThisSeriesOfMobileNumberIsBarredForTransactions" };
                case 1795: return new Message { RsCode = 1795, FaMessage = "کاربر نمی تواند پس از انتقال پول ، زیر این مبلغ قرار بگیرد", EnMessage = "User cannot fall below this value after the transfer of money", Title = "UserCannotFallBelowThisValue" };
                case 1796: return new Message { RsCode = 1796, FaMessage = "PIN تراکنش لازم است", EnMessage = "Transaction PIN is required", Title = "TransactionPINIsRequired" };
                case 1797: return new Message { RsCode = 1797, FaMessage = "شناسه درخواستی که توسط فرستنده وارد می شود یک \"عدد\" نیست", EnMessage = "Request ID entered by the sender is not a number", Title = "RequestIDEnteredByTheSenderIsNotNumber" };
                case 1798: return new Message { RsCode = 1798, FaMessage = "شناسه درخواست یافت نشد", EnMessage = "Request ID is not found", Title = "RequestIDIsNotFound" };
                case 1799: return new Message { RsCode = 1799, FaMessage = "شناسه درخواست توسط کاربر دیگر مسدود شده است", EnMessage = "Request ID is locked by other User", Title = "RequestIDIsLocked" };
                case 1800: return new Message { RsCode = 1800, FaMessage = "شناسه درخواست پردازش شده است", EnMessage = "Request ID has processed", Title = "RequestIDHasProcessed" };
                case 1801: return new Message { RsCode = 1801, FaMessage = "فرستنده برخی از کلید واژه های تنظیم نشده را ارسال کرده است", EnMessage = "Sender has sent some un-configured keyword", Title = "SenderHasSentSomeUn-configuredKeyword" };
                case 1802: return new Message { RsCode = 1802, FaMessage = "ویژگی موردنظر توسط سیستم ارائه نشده است", EnMessage = "Feature is not provided by the system ", Title = "FeatureIsNotProvidedByTheSystem" };
                case 1803: return new Message { RsCode = 1803, FaMessage = "سرویس غیرفعال است", EnMessage = "Service is Disabled", Title = "YourServiceIsDisabled" };
                case 1804: return new Message { RsCode = 1804, FaMessage = "دلیل مسدودی وارد شده توسط فرستنده مطابقت ندارد", EnMessage = "Blocked Reason entered by the Sender does not match", Title = "BlockedReasonIsNotMatch" };
                case 1805: return new Message { RsCode = 1805, FaMessage = "قالب پیام نامعتبر است یا اطلاعات کافی در درخواست نیست", EnMessage = "Invalid Message Format or Not sufficient Information in the request", Title = "InvalidMessageFormat" };
                case 1806: return new Message { RsCode = 1806, FaMessage = "شماره موبایل یا مبلغ وارد شده توسط فرستنده مطابقت ندارد", EnMessage = "Mobile Number or Amount entered by Sender does not match", Title = "MobileNumberOrAmountIsNotMatch " };
                case 1807: return new Message { RsCode = 1807, FaMessage = "ICCID ارائه شده توسط فرستنده مطابقت ندارد", EnMessage = "ICCID provided by Sender does not match", Title = "ICCIDProvidedIsNotMatch" };
                case 1808: return new Message { RsCode = 1808, FaMessage = "IMSI ارائه شده توسط فرستنده مطابقت ندارد", EnMessage = "IMSI provided by Sender does not match", Title = "IMSIProvidedDoesNotMatch" };
                case 1809: return new Message { RsCode = 1809, FaMessage = "IP ارائه شده توسط فرستنده مطابقت ندارد", EnMessage = "IP provided by Sender does not match", Title = "IPProvidedIsNotMatch" };
                case 1810: return new Message { RsCode = 1810, FaMessage = "پین وارد شده توسط فرستنده یک شماره نیست", EnMessage = "PIN entered by sender is not a number", Title = "PINEnteredIsNotNumber" };
                case 1811: return new Message { RsCode = 1811, FaMessage = "پین جدید وارد شده توسط فرستنده منفی یا بیش از 4 کاراکتر است", EnMessage = "New PIN entered by Sender is negative or more than 4 character", Title = "PinIsNegativeOrMoreThan4Character" };
                case 1812: return new Message { RsCode = 1812, FaMessage = "فرستنده بیشتر از حد مجاز، سعی در انجام تراکنش نموده  و از این رو مسدود شده است", EnMessage = "Sender has tried transaction more than allowed number of attempts and hence blocked", Title = "OperationIsBlock" };
                case 1813: return new Message { RsCode = 1813, FaMessage = "مقدار وارد شده مثبت نیست", EnMessage = "Amount entered is not Positive", Title = "AmountIsNotPositive" };
                case 1814: return new Message { RsCode = 1814, FaMessage = "مقدار وارد شده توسط  فرستنده دارای بیش از 2 رقم پس از اعشار است", EnMessage = "Amount entered by Sender has more than 2 digits after decimal", Title = "AmountHAsMoreThan2Digit" };
                case 1815: return new Message { RsCode = 1815, FaMessage = "مقدار وارد شده ، بررسی جزییات را برآورده نمی کند", EnMessage = "Amount entered does not satisfy Granularity Check", Title = "AmountDoesNotSatisfyGranularity" };
                case 1816: return new Message { RsCode = 1816, FaMessage = "مقدار وارد شده کمتر از حد مجاز است", EnMessage = "Amount entered is lower than minimum limit", Title = "AmountIsLowerThanMinimumLimit" };
                case 1817: return new Message { RsCode = 1817, FaMessage = "مقدار وارد شده از حد مجاز بیشتر است", EnMessage = "Amount entered is greater than maximum limit", Title = "AmountIsGraterThanMaximumLimit" };
                case 1818: return new Message { RsCode = 1818, FaMessage = "فرستنده مجاز به استفاده از این سرویس نیست", EnMessage = "Sender is not allowed to use this Service", Title = "InvalidSender" };
                case 1819: return new Message { RsCode = 1819, FaMessage = "این سرویس برای این کاربر معتبر نیست", EnMessage = "This Service is not valid for this User", Title = "InvalidUser" };
                case 1820: return new Message { RsCode = 1820, FaMessage = "تاریخ شروع فرستنده نرسیده است", EnMessage = "Sender Start Date is not reached", Title = "StartDateIsNotReached" };
                case 1821: return new Message { RsCode = 1821, FaMessage = "تاریخ پایان فرستنده فرا رسیده است", EnMessage = "Sender End date is reached", Title = "EndDateIsNotReached" };
                case 1822: return new Message { RsCode = 1822, FaMessage = "حساب منقضی شده است", EnMessage = "Account Expired", Title = "AccountExpired" };
                case 1823: return new Message { RsCode = 1823, FaMessage = "حساب منقضی شده است", EnMessage = "Account Expired", Title = "SourceAccountExpired" };
                case 1824: return new Message { RsCode = 1824, FaMessage = "موجودی اهدا کننده کم است", EnMessage = "Low balance for Donor", Title = "LowBalance" };
                case 1825: return new Message { RsCode = 1825, FaMessage = "پذیرنده موجودی کافی در حساب خود ندارد", EnMessage = "Acceptor doesn’t have enough balance in his account", Title = "AcceptorLowBalance" };
                case 1826: return new Message { RsCode = 1826, FaMessage = "هیچ اطلاعات شخصی برای مبلغ وارد شده توسط فرستنده وجود ندارد", EnMessage = "No profile exist for Amount entered by Sender", Title = "NoProfileExist" };
                case 1827: return new Message { RsCode = 1827, FaMessage = "حساب فرستنده به روز نشده است", EnMessage = "Sender Account is Not updated", Title = "SenderAccountIsNotUpdated" };
                case 1828: return new Message { RsCode = 1828, FaMessage = "حساب گیرنده به روز نشده است", EnMessage = "Receiver Account is Not updated", Title = "ReceiverAccountIsNotUpdated" };
                case 1829: return new Message { RsCode = 1829, FaMessage = "وقتی حساب  دریافت کننده شارژ نشود ، حساب اعطا کننده برگشتی ندارد", EnMessage = "Donor account did not rollback when Acceptor account is not refilled", Title = "DonorAccountDidNotRollbackWhenAcceptorAccountIsNotRefilled" };
                case 1830: return new Message { RsCode = 1830, FaMessage = "اشتباهی رخ داده است", EnMessage = "IN Error", Title = "INError" };
                case 1831: return new Message { RsCode = 1831, FaMessage = "دسترسی ERP به کاربر ارسال کننده برای ثبت نام کاربر معتبر نیست", EnMessage = "Not valid ERP accessibility to Sender User for User Registration", Title = "ERPError" };
                case 1832: return new Message { RsCode = 1832, FaMessage = "جهت ثبت کاربری ، نام کاربر دیگری امتحان کنید ", EnMessage = "Try with different username for User Registration", Title = "TryWithDifferentUsernameForUserRegistration" };
                case 1833: return new Message { RsCode = 1833, FaMessage = "با شماره تلفن همراه مختلف برای ثبت نام کاربر امتحان کنید", EnMessage = "Try with different Mobile Number for User Registration", Title = "TryWithDifferentMobileNumber" };
                case 1834: return new Message { RsCode = 1834, FaMessage = "راهنمایی که توسط فرستنده وارد شده است در قالب مناسبی نیست", EnMessage = "Hint Answer entered by sender is not in proper format", Title = "HintAnswerWrongFormat" };
                case 1835: return new Message { RsCode = 1835, FaMessage = "پاسخ وارد شده توسط فرستنده مطابقت ندارد", EnMessage = "Answer entered by Sender does not match", Title = "AnswerEnteredDoesNotMatch " };
                case 1836: return new Message { RsCode = 1836, FaMessage = "فرستنده بیش از تعداد مجاز تلاش ها ، سعی در بازیابی پین کرده است", EnMessage = "Sender has tried PIN recovery attempts more than allowed number of attempts", Title = "SenderHasTriedPINRecoveryAttemptsMoreThanAllowedNumberOfAttempts" };
                case 1837: return new Message { RsCode = 1837, FaMessage = "خطای دیگر", EnMessage = "Other Error", Title = "OtherError" };
                case 1838: return new Message { RsCode = 1838, FaMessage = "مقدار شارژ مجاز نیست.", EnMessage = "Recharge value is not allowed.", Title = "RechargeValueIsNotAllowed" };
                case 1839: return new Message { RsCode = 1839, FaMessage = "اطلاعات شارژ یافت نشد.", EnMessage = "Recharge profile not found.", Title = "RechargeProfileNotFound" };
                case 1840: return new Message { RsCode = 1840, FaMessage = "یافتن فروشنده متوقف نمی شود.", EnMessage = "Terminating vendor cannot be found.", Title = "TerminatingVendorCannotBeFound" };
                case 1841: return new Message { RsCode = 1841, FaMessage = "ارائه خدمات از این کانال مجاز نیست", EnMessage = "Service is not allowed through this Channel", Title = "ServiceIsNotAllowedhroughhisChannel" };
                case 1842: return new Message { RsCode = 1842, FaMessage = "فرستنده و گیرنده از یک سازمان مشابه است", EnMessage = "Sender and Receiver is of same Company", Title = "SenderAndReceiverIsOfSameCompany" };
                case 1843: return new Message { RsCode = 1843, FaMessage = "شماره پیش پرداخت برای پرداخت قبض", EnMessage = "Prepaid number for Bill payment", Title = "PrepaidNumberForBillPayment" };
                case 1844: return new Message { RsCode = 1844, FaMessage = "خطا در دریافت اطلاعات Msisdn", EnMessage = "Get Msisdn Info Error", Title = "GetMsisdnInfoError" };
                case 1845: return new Message { RsCode = 1845, FaMessage = "خطا در پرداخت ", EnMessage = "Make Payment Error", Title = "MakePaymentError" };
                case 1846: return new Message { RsCode = 1846, FaMessage = "خطای سیستم پس از پرداخت", EnMessage = "Post-paid system Error", Title = "PostPaidSystemError" };
                case 1847: return new Message { RsCode = 1847, FaMessage = "حد مجاز انتقال روزانه رسیده است", EnMessage = "Daily transfer limit is reached", Title = "DailyTransferLimitIsReached" };
                case 1848: return new Message { RsCode = 1848, FaMessage = "حد انتقال هفتگی رسیده است", EnMessage = "Weekly transfer limit is reached", Title = "WeeklyTransferLimitIsReached" };
                case 1849: return new Message { RsCode = 1849, FaMessage = "حد انتقال ماهانه رسیده است", EnMessage = "Monthly transfer limit is reached", Title = "MonthlyTransferLimitIsReached" };
                case 1850: return new Message { RsCode = 1850, FaMessage = "کاربر در لیست سیاه قرار دارد", EnMessage = "User is Blacklisted", Title = "UserIsBlacklisted" };
                case 1851: return new Message { RsCode = 1851, FaMessage = "اطلاعات شارژ نامعتبر", EnMessage = "Invalid Recharge Profile", Title = "InvalidRechargeProfile" };
                case 1852: return new Message { RsCode = 1852, FaMessage = "تراکنش تکراری", EnMessage = "Duplicate Transaction", Title = "DuplicateTransaction" };
                case 1853: return new Message { RsCode = 1853, FaMessage = "شناسه تراکنش  خارجی نامعتبر است", EnMessage = "Invalid External Transaction ID", Title = "InvalidExternalTransactionID" };
                case 1854: return new Message { RsCode = 1854, FaMessage = "پاسخ های راهنما مطابقت ندارند", EnMessage = "Hint answers do not match", Title = "HintAnswersDoNotMatch" };
                case 1855: return new Message { RsCode = 1855, FaMessage = "نام کاربری IFS نامعتبر", EnMessage = "Invalid IFS Username", Title = "InvalidIFSUsername" };
                case 1856: return new Message { RsCode = 1856, FaMessage = "پین IFS نامعتبر است", EnMessage = "Invalid IFS Pin", Title = "InvalidIFSPin" };
                case 1858: return new Message { RsCode = 1858, FaMessage = "شناسه حساب نامعتبر است.", EnMessage = "Invalid Account Id.", Title = "InvalidAccountId" };
                case 1859: return new Message { RsCode = 1859, FaMessage = "عدم موفقیت فعال سازی", EnMessage = "Offer Activation failure", Title = "OfferActivationFailure" };
                case 1860: return new Message { RsCode = 1860, FaMessage = "موجودی برای انجام برداشت کافی نیست", EnMessage = "Insufficient balance to withdraw", Title = "InsufficientBalanceToWithdraw" };
                case 1861: return new Message { RsCode = 1861, FaMessage = "واریز انجام نشد", EnMessage = "Deposit Failed", Title = "DepositFailed" };
                case 1862: return new Message { RsCode = 1862, FaMessage = "سازمان ناشناخته", EnMessage = "Unknown Company", Title = "UnknownCompany" };
                case 1863: return new Message { RsCode = 1863, FaMessage = "TD_MSISDN شارژ ناموفق ، PSP باید مبلغ را بازپرداخت کند", EnMessage = "TD_MSISDN refill fail, PSP should refund the amount", Title = "TD_MSISDNRefillFail" };
                case 1864: return new Message { RsCode = 1864, FaMessage = "2060 موفقیت جزئی (فقط برای DATACOMBOOFFER قابل اجرا است) ، بدون نیاز به بازپرداخت مبلغ به مشترک", EnMessage = "Partial success (Only applicable for DATACOMBOOFFER), No need to refund theamount to subscriber", Title = "PartialSuccess" };
                case 1865: return new Message { RsCode = 1865, FaMessage = "خطا احراز هویت", EnMessage = "AuthenticationError", Title = "AuthenticationError" };
                case 1866: return new Message { RsCode = 1866, FaMessage = "برداشت نشد", EnMessage = "Withdraw Failed", Title = "WithdrawFailed" };
                case 1867: return new Message { RsCode = 1867, FaMessage = "حساب غیرفعال", EnMessage = "Inactive Account", Title = "InactiveAccount1" };
                case 1978: return new Message { RsCode = 1978, FaMessage = "وضعیت تراکنش نا مشخص می باشد", EnMessage = "Transaction status is unknown", Title = "TransactionStatusUnknown" };
                case 1984: return new Message { RsCode = 1984, FaMessage = "تاریخ تراکنش نا معتبر است", EnMessage = "Invalid transaction date", Title = "InvalidTransactionDate" };
                case 1985: return new Message { RsCode = 1985, FaMessage = "فرد، عضو جامعه هدف بنیاد شهید و امور ایثارگران نمی باشد", EnMessage = "The individual is not a target member of the Martyr and Veterans Affairs Foundation", Title = "TheindividualisnotatargetmemberoftheMartyrandVeteransAffairsFoundation" };
                case 1992: return new Message { RsCode = 1992, FaMessage = "داده ارسالی مطابق با مستند سرویس تنظیم نشده است.", EnMessage = "The submitted data is not set according to the service document", Title = "SubmittedDataNotSetAccordingServiceDocument" };
                case 2036: return new Message { RsCode = 2036, FaMessage = "مشتری صاحب حساب دارای چک برگشتی می باشد.", EnMessage = "The customer of the account holder has a returned cheque", Title = "CustomerAccountHolderHasReturnedCheque" };
                case 2112: return new Message { RsCode = 2112, FaMessage = "شناسه پایانه نامعتبر است", EnMessage = "The terminal ID is not valid", Title = "InvalidTerminalId" };
                case 2113: return new Message { RsCode = 2113, FaMessage = "نوع پایانه نامعتبر است", EnMessage = "The terminal type is not valid", Title = "InvalidTerminalType" };
                case 2115: return new Message { RsCode = 2115, FaMessage = "شماره کارت مقصد نامعتبر است", EnMessage = "Destination Card number must not be empty", Title = "DestinationCardNumberMustNotBeEmpty" };
                case 2116: return new Message { RsCode = 2116, FaMessage = "بانک پذیرنده نامعتبر است", EnMessage = "Bank ID is in not valid", Title = "InvalidBankId" };
                case 2130: return new Message { RsCode = 2130, FaMessage = "تعداد شماره کارت و مبلغ برابر نیست", EnMessage = "The number of card numbers and amounts are not equal", Title = "NumberOfCardNumbersAndAmountsMustBeEqual" };
                case 2131: return new Message { RsCode = 2131, FaMessage = "نحوه بازگردانی شارژ نامعتبر است", EnMessage = "Reverse charge type is not valid", Title = "ReverseChargeTypeIsInvalid" };
                case 2137: return new Message { RsCode = 2137, FaMessage = "شماره کارت تکراری در لیست بازگرداندن شارژ کارت ها", EnMessage = "Duplicate card number in the card list", Title = "DuplicateCardNumberInCardList" };
                case 2138: return new Message { RsCode = 2138, FaMessage = "مبلغ معتبر نيست: {0}", EnMessage = "InvalidAmountEntered", Title = "The entered amount is not valid	" };
                case 2315: return new Message { RsCode = 2315, FaMessage = "مشتری فاقد کد شهاب است", EnMessage = "The customer does not have the shahab code", Title = "TheCustomerDoesNotHaveTheShahabCode" };
                case 2939: return new Message { RsCode = 2939, FaMessage = "کاربر احراز هویت نشده است", EnMessage = "Cannot find focal for entered deposit code", Title = "CannotFindFocalForEnteredDepositCode" };
                case 2940: return new Message { RsCode = 2940, FaMessage = "برای کد سپرده وارد شده کانونی یافت نگردد", EnMessage = "Cannot find focal for entered deposit code", Title = "CannotFindFocalForEnteredDepositCode" };
                case 2312: return new Message { RsCode = 2312, FaMessage = "با در دست داشتن اصل شناسنامه به اداره ثبت احوال محل سکونت خود مراجعه بفرمائید", EnMessage = "", Title = "" };
                case 2986: return new Message { RsCode = 2986, FaMessage = "سپرده متعلق به مشتری نمی باشد", EnMessage = "", Title = "" };
                case 2963: return new Message { RsCode = 2963, FaMessage = "مبلغ چک مغایرت دارد", EnMessage = "The amount of cheque is inconsistent", Title = "InconsistentAmountOfCheque" };
                case 2965: return new Message { RsCode = 2965, FaMessage = "شماره سریال چک مغایرت دارد", EnMessage = "The serial number of the cheque is inconsistent", Title = "InconsistentChequeSerialNumber" };
                case 2979: return new Message { RsCode = 2979, FaMessage = "تاریخ سر رسید چک با زمان سر رسید ثبت شده در سامانه مطابقت ندارد", EnMessage = "The cheque due date does not match the registered due date", Title = "ChequeDueDateDoesNotMatchTheRegisteredDueDate" };
                case 2993: return new Message { RsCode = 2993, FaMessage = "وضعیت چک قابل ابطال نمی باشد", EnMessage = "The status of the check cannot be revoked", Title = "StatusOfChequeCannotBeRevoked" };
                case 3062: return new Message { RsCode = 3062, FaMessage = "رمزگذاری رمز اول معتبر نیست", EnMessage = "The first password encryption is not valid", Title = "InvalidTheFirstPasswordEncryption" };
                case 3119: return new Message { RsCode = 3119, FaMessage = "اطلاعات در سامانه وجود دارد", EnMessage = "Information exists in the system", Title = "InformationExistsInTheSystem" };
                case 2249: return new Message { RsCode = 2249, FaMessage = "نوع جنسیت معتبر نمی باشد	", EnMessage = "Gender type is invalid", Title = "InvalidGenderType" };
                case 3131: return new Message { RsCode = 3131, FaMessage = "کارت متعلق به مشتری نمی باشد	", EnMessage = "Card not belong to the customer", Title = "CardNotBelongToTheCustomer" };
                case 3137: return new Message { RsCode = 3137, FaMessage = "عدم تطابق اطلاعات", EnMessage = "Data mismatch", Title = "MismatchData" };
                case 3156: return new Message { RsCode = 3156, FaMessage = "لیست کارت های مشتری یافت نشد	", EnMessage = "Customer CardList Not Found", Title = "CustomerCardListNotFound" };
                case 3122: return new Message { RsCode = 3122, FaMessage = "چك مورد نظر قبلا در سيستم ثبت شده است و مي بايست وجود صاحب حساب و ذينفع آن بررسي شود	", EnMessage = "ChequeHasAlreadyBeenRegisteredInSystem", Title = "ChequeHasAlreadyBeenRegisteredInSystem" };

                default:
                    return new Message { };
            }
        }

        public async Task<Message> GetMessageWithCmsResponse(string rsCode, string inputData)
        {
            switch (rsCode, inputData)
            {
                case ("Success", "General"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام گرفت", EnMessage = "successful opration", Title = "success" };
                case ("InvalidInputData", "ReferenceNumber"):
                    return new Message() { RsCode = 1149, FaMessage = "شماره ارجاع نامعتبر است", EnMessage = "Invalid refrence number", Title = "InvalidRefrenceNumber" };
                case ("InvalidInputData", "CardPAN"):
                    return new Message() { RsCode = 1675, FaMessage = "شماره کارت صحیح نمی باشد.", EnMessage = "unsuccessful opration", Title = "unsuccess" };
                case ("InvalidInputData", "Amount"):
                    return new Message() { RsCode = 1685, FaMessage = "مبلغ وارد شده نامعتبر است", EnMessage = "AmountNotValid", Title = "AmountNotValid" };
                case ("CoreResponseException", ""):
                    return new Message() { RsCode = 1773, FaMessage = "خطای سمت کر.", EnMessage = "Core Exception", Title = "unsuccess" };
                case ("InvalidInputData", "GreatAmount"):
                    return new Message() { RsCode = 1772, FaMessage = "مبلغ پرداختی بیش تر از کل بدهی پرونده در این لحظه می باشد.", EnMessage = "Payment amount is more than the total debt of the case at this time", Title = "unsuccess" };
                case ("BusinessException", "General"):
                    return new Message() { RsCode = 1651, FaMessage = "به علت بروز مشکل عملیات شما انجام نشد.", EnMessage = "Operation failed because of a problem", Title = "OperationFailedProblem" };
                case ("InvalidInputData", "TerminalId"):
                    return new Message() { RsCode = 2112, FaMessage = "شناسه پایانه نامعتبر است", EnMessage = "The terminal ID is not valid", Title = "InvalidTerminalId" };
                case ("InvalidInputData", "TerminalType"):
                    return new Message() { RsCode = 2113, FaMessage = "نوع پایانه نامعتبر است", EnMessage = "The terminal type is not valid", Title = "InvalidTerminalType" };
                case ("InvalidInputData", "IfxType"):
                    return new Message() { RsCode = 2114, FaMessage = "نوع تراکنش نامعتبر است", EnMessage = "The transaction type is not valid", Title = "InvalidTransactionType" };
                case ("InvalidInputData", "DestinationIdentifier"):
                    return new Message() { RsCode = 2115, FaMessage = "شماره کارت مقصد نامعتبر است", EnMessage = "Destination Card number must not be empty", Title = "DestinationCardNumberMustNotBeEmpty" };
                case ("InvalidInputData", "BankId"):
                    return new Message() { RsCode = 2116, FaMessage = "بانک پذیرنده نامعتبر است", EnMessage = "Bank ID is in not valid", Title = "InvalidBankId" };
                case ("InvalidInputData", "TransactionTime"):
                    return new Message() { RsCode = 2118, FaMessage = "زمان تراکنش نامعتبر است", EnMessage = "Transaction time is not valid", Title = "InvalidTransactionTime" };
                case ("RequestIsDone", "General"):
                    return new Message() { RsCode = 2119, FaMessage = "عملیات درخواستی قبلا انجام شده است", EnMessage = "The operation is repititive", Title = "RepititiveOperation" };
                case ("InvalidInputData", "TransactionDate"):
                    return new Message() { RsCode = 1984, FaMessage = "تاریخ تراکنش نا معتبر است", EnMessage = "Invalid transaction date", Title = "InvalidTransactionDate" };
                case ("InvalidInputData", "DepositNumber"):
                    return new Message() { RsCode = 1079, FaMessage = "شماره سپرده نادرست است	", EnMessage = "The deposit's number is not valid", Title = "InvalidDepositNumber" };
                case ("InvalidInputData", "DestDepositNumber"):
                    return new Message() { RsCode = 1381, FaMessage = "اطلاعات سپرده نامعتبر است", EnMessage = "Invalid Deposit Info", Title = "InvalidDepositInfo" };
                case ("BusinessException", "OrganizationCode"):
                    return new Message() { RsCode = 1211, FaMessage = "شناسه موسسه بن کارت نامعتبر است", EnMessage = "Invalid bon card OrganizationId", Title = "InvalidBonCardOrganizationId" };
                case ("BusinessException", "RoutingAccountType"):
                    return new Message() { RsCode = 2128, FaMessage = "حساب متعلق به این موسسه نمی باشد", EnMessage = "The account does not belong to this institute", Title = "AccountDoesNotBelongToInstitut" };
                case ("BusinessException", "OrganizationId"):
                    return new Message() { RsCode = 2129, FaMessage = "کارتی متعلق به اين موسسه با اين شماره کارت یافت نشد", EnMessage = "A card belonging to this institute with this card number could not be found", Title = "CardNumberDoesNotBelongToInstitute" };
                case ("BusinessException", "TransactionId"):
                    return new Message() { RsCode = 1056, FaMessage = "شناسه يکتاي تراکنش تکراري است", EnMessage = "duplicate transaction ID", Title = "DuplicateTransactionId" };
                case ("LoginFailed", "General"):
                    return new Message() { RsCode = 1015, FaMessage = "نام کاربري يا رمز عبور اشتباه است", EnMessage = "UsernameOrPasswordIsWrong", Title = "UsernameOrPasswordIsWrong" };
                case ("InvalidInputData", "ViewDetailType"):
                    return new Message() { RsCode = 2317, FaMessage = "نحوه نمایش جزئیات نامعتبر است	", EnMessage = "Invalid display details", Title = "InvalidDisplayDetails" };
                case ("InvalidInputData", "General"):
                    return new Message { RsCode = 1136, FaMessage = "تنها یکی از فیلدهای شماره مشتری/کد ملی را وارد نمایید", EnMessage = "Only one parameter should be filled.", Title = "OnlyOneParameterShouldBeFilled" };
                default:
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش ترانش بانکی.", EnMessage = "Invalid opration", Title = "unsuccess" };
            }

            return new Message();
        }

        public async Task<Message> GetResultMessageByTitle(string title)
        {
            switch (title)
            {
                case "UnknownError":
                    return new Message { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case "SuccessResult":
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case "IncorrectPin":
                    return new Message { RsCode = 1636, FaMessage = "رمز وارد شده صحیح نمی باشد", EnMessage = "Incorrect Pin", Title = "IncorrectPin" };
                case "DUPLICATE":
                    return new Message { RsCode = 1064, FaMessage = "اطلاعات تکراري", EnMessage = "duplicate information	", Title = "DuplicateItem" };
                default:
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش ترانش بانکی.", EnMessage = "Invalid opration", Title = "unsuccess" };
            }
        }

        public Task<ClientModel> GetCIFClientByNicknameAndPasswordAsync(string nickname, string password)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetBasicAuthClient(BasicAuthClientInfo clientInfo)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetBasicAuthClient(string username)
        {
            throw new NotImplementedException();
        }

        public Task AddCIFSessionId(string sessionId, ClientModel client)
        {
            throw new NotImplementedException();
        }

        public Task RemoveCIFSessionId(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetCIFSession(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task<(string billSerialNumber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
        {
            throw new NotImplementedException();
        }

        public async Task<Message> GetThirdPartyResultMessages(string sourceName, string sourceRsCode)
        {
            switch (sourceName.ToLower(), sourceRsCode)
            {
                case ("sabteahval", "person_does_not_have_active_request"):
                    return new Message() { RsCode = 1870, FaMessage = "شخص دارای کارت ملی هوشمند فعالی نمی باشد.", EnMessage = "Person does not have active request", Title = "PersonDoesNotHaveActiveRequest" };
                case ("sabteahval", "process.is.not.completed"):
                    return new Message() { RsCode = 1762, FaMessage = "جهت ارائه و يا تکميل درخواست کارت هوشمند ملي خود اقدام نماييد", EnMessage = "Apply to complete or complete your national smart card application", Title = "ApplyCompleteNationalSmartCard" };
                case ("core", "CU_94"):
                    return new Message() { RsCode = 1132, FaMessage = "شماره مشتری نامعتبر است.", EnMessage = "Invalid customer number", Title = "Invali cusntomer numeber" };
                case ("core", "DE_01"):
                case ("core", "MA_01"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام شد.", EnMessage = "SuccessResult", Title = "SuccessResult" };
                case ("core", "DE_06"):
                    return new Message() { RsCode = 1079, FaMessage = "شماره سپرده یافت نشد", EnMessage = "The deposit's number is not valid.", Title = "InvalidDepositNumber" };
                case ("core", "CU_98"):
                    return new Message() { RsCode = 1673, FaMessage = "شماره مشتری معتبر نیست.", EnMessage = "CustomerNumberNotValid", Title = "Customer Number Not Valid" };
                case ("core", "CU_01"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "DC_00"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "DD_01"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "LO_01"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "AC_01"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "AC_106"):
                    return new Message() { RsCode = 1138, FaMessage = "کد شعبه نامعتبر است", EnMessage = "InvalidBranchCode", Title = "InvalidBranchCode" };
                case ("core", "1"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام گرفت", EnMessage = "successful opration", Title = "success" };
                case ("core", "1038"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("core", "ACH_01"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام شد.", EnMessage = "SuccessResult", Title = "SuccessResult" };
                case ("core", "DE_44"):
                    return new Message() { RsCode = 1128, FaMessage = "شماره شبا نامعتبر است.", EnMessage = "IbanNotValid", Title = "IbanNotValid" };
                case ("core", "SATNA_01"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام گرفت", EnMessage = "successful opration", Title = "success" };
                case ("hamyari", "12008"):
                    return new Message() { RsCode = 1914, FaMessage = "راهنمای مورد نظر یافت نشد.", EnMessage = "Leader not Found", Title = "LeaderNotFound" };
                case ("hamyari", "13000"):
                    return new Message() { RsCode = 1929, FaMessage = "کد ملی مورد نظر قبلاً ثبت شده است.", EnMessage = "National code has been registered", Title = "NationalCodeRegistered" };
                case ("hamyari", "26001"):
                    return new Message() { RsCode = 1942, FaMessage = "امکان تغییر وضعیت درخواست مورد نظر به وضعیت جدید مشخص شده وجود ندارد.", EnMessage = "request status change not possible ", Title = "RequestStatusChangeNotPossible" };
                case ("sepam", "WBS001"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("sepam", "WBS021"):
                    return new Message() { RsCode = 1707, FaMessage = "نام کاربري يا کلمه عبور صحيح نمي باشد", EnMessage = "The UserName Or Password is incorrect", Title = "UserNameOrPasswordIsIncorrect" };
                case ("sepam", "WBS002"):
                    return new Message() { RsCode = 1066, FaMessage = "متاسفانه، اطلاعات ارسال شده نامعتبر است", EnMessage = "Unfortunately,sent data is not valid.", Title = "InvalidData" };
                case ("sepam", "WBS022"):
                    return new Message() { RsCode = 1146, FaMessage = "شماره کاربر نامعتبر است", EnMessage = "Invalid banker code", Title = "InvalidBankerCode" };
                case ("sepam", "WBS023"):
                    return new Message() { RsCode = 810, FaMessage = "مجوز دسترسی وجود ندارد.", EnMessage = "NotExistedPermission", Title = "NotExistedPermission" };
                case ("sepam", "WBS024"):
                    return new Message() { RsCode = 1039, FaMessage = "به دليل مسائل امنيتي نام کاربري شما مسدود شد", EnMessage = "For the security reasons your account was blocked.", Title = "UserNameHasBeenBlocked" };
                case ("sepam", "WBS025"):
                    return new Message() { RsCode = 1720, FaMessage = "تعداد درخواست ها در واحد زمان بيش از اندازه مجاز مي باشد", EnMessage = "Requesting per unit of time is more than allowed", Title = "RequestingPerUnitOfTimeIsMoreThanAllowed" };
                case ("sepam", "WBS026"):
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case ("sepam", "WBS499"):
                    return new Message() { RsCode = 1734, FaMessage = "خطای سیستمی", EnMessage = "The UserName Or Password is incorrect", Title = "UserNameOrPasswordIsIncorrect" };
                case ("modernbanking", "VALIDATION_ERROR"):
                    return new Message() { RsCode = 3, FaMessage = "تراکنش ارسالي معتبر نيست", EnMessage = "The outing transaction is not valid.", Title = "ErrorTransactionInvalid" };
                case ("modernbanking", "0"):
                    return new Message() { RsCode = 20, FaMessage = "خطاي داخلي سيستم بانکي", EnMessage = "Internal banking system error", Title = "InternalError" };
                case ("modernbanking", "9004"):
                    return new Message() { RsCode = 3019, FaMessage = "اطلاعات مورد نظر یافت نشد", EnMessage = "The requested information was not found", Title = "TheRequestedInformationWasNotFound" };
                case ("modernbanking", "4005"):
                    return new Message() { RsCode = 3831, FaMessage = "کار گزاری مورد نظر یافت نشد", EnMessage = "BrokerId was not found", Title = "BrokerId was not found" };
                case ("modernbanking", "4009"):
                    return new Message() { RsCode = 3832, FaMessage = "برای سپرده و کارگزاری موردنظر بیش از یک مجوز یافت شد", EnMessage = "More than one item found", Title = "More than one item found" };
                case ("modernbanking", "5"):
                    return new Message() { RsCode = 1650, FaMessage = "فرمت مقادیر ورودی صحیح نمی باشد", EnMessage = "Incorrect format", Title = "Incorrect format" };
                case ("modernbanking", "4000"):
                    return new Message() { RsCode = 1651, FaMessage = "به علت بروز مشکل عملیات شما انجام نشد", EnMessage = "Process failed", Title = "Process failed" };
                case ("ahkam", "1"):
                    return new Message() { RsCode = 1986, FaMessage = "مرجع درخواست کننده معتبر نمیباشد.", EnMessage = "Invalid Request Refrence", Title = "InvalidRequestRefrence" };
                case ("ahkam", "2"):
                    return new Message() { RsCode = 1152, FaMessage = "شماره نامه معتبر نمی باشد.", EnMessage = "Invalid letter number", Title = "InvalidLetterNumber" };
                case ("ahkam", "3"):
                    return new Message() { RsCode = 2111, FaMessage = "شماره شبا معتبر نمیباشد.", EnMessage = "The sheba number is invalid", Title = "Theshebanumberisinvalid" };
                case ("ahkam", "4"):
                    return new Message() { RsCode = 1991, FaMessage = "حساب موجود نمیباشد.", EnMessage = "The account does not exist", Title = "Theaccountdoesnotexist" };
                case ("ahkam", "5"):
                    return new Message() { RsCode = 2109, FaMessage = "مشخصات کلیدی تکراری میباشد.", EnMessage = "The key specification is duplicate", Title = "KeySpecificationIsDuplicate" };
                case ("ahkam", "6"):
                    return new Message() { RsCode = 1987, FaMessage = ".شناسه فرد معتبر نمیباشد", EnMessage = "Person Code is invalid", Title = "InvalidPersonCode" };
                case ("ahkam", "7"):
                    return new Message() { RsCode = 1990, FaMessage = "شماره حساب با صاحب حساب تطابق ندارد", EnMessage = "Deposit owner does not match with deposit number", Title = "DepositOwnerDoeNotMatchWithDepositNumber" };
                case ("ahkam", "8"):
                    return new Message() { RsCode = 2108, FaMessage = "مبلغ مسدودی صحیح نمیباشد.", EnMessage = "The block amount is invalid", Title = "Theblockamountisinvalid" };
                case ("ahkam", "9"):
                    return new Message() { RsCode = 1988, FaMessage = "تاریخ سررسید معتبر نمیباشد.", EnMessage = "The due date is invalid", Title = "Theduedateisinvalid" };
                case ("ahkam", "10"):
                    return new Message() { RsCode = 1989, FaMessage = "تاریخ سررسید گذشته است.", EnMessage = "", Title = "Theduedatehaspassed" };
                case ("ahkam", "11"):
                    return new Message() { RsCode = 2110, FaMessage = "شماره نامه مسدودی معتبر نمیباشد.", EnMessage = "The blocked letter number is not valid.", Title = "BlockedLetterNumberIsNotValid" };
                case ("hubshaparak", "0"):
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case ("hubshaparak", "18"):
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case ("hubshaparak", "8"):
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش تراکنش در سيستم بانکي!", EnMessage = "Error in proccessing request in the banking system", Title = "UnknownError" };
                case ("hubshaparak", "10"):
                    return new Message() { RsCode = 805, FaMessage = "خطا در فراخوانی سرویس", EnMessage = "ErrorInCallingService", Title = "ErrorInCallingService" };
                case ("hubshaparak", "13"):
                    return new Message() { RsCode = 1011, FaMessage = "هيچ پاسخي از بانک شما دريافت نشد.", EnMessage = "No reposonse from your bank", Title = "SwitchDoseNotAnswer" };
                case ("hubshaparak", "19"):
                    return new Message() { RsCode = 1035, FaMessage = "شماره تلفن همراه مورد نظر داراي كيف پول الكترونيكي نمي باشد", EnMessage = "The mobile number does not have any electronic wallet", Title = "MobileNumberNotFound" };
                case ("hubshaparak", "1"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("hubshaparak", "2"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("hubshaparak", "6"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("hubshaparak", "14"):
                    return new Message() { RsCode = 1060, FaMessage = "لطفاً دوباره تلاش کنید", EnMessage = "Please try again", Title = "TryAgain" };
                case ("hubshaparak", "3"):
                    return new Message() { RsCode = 1064, FaMessage = "اطلاعات تکراري", EnMessage = "duplicate information", Title = "DuplicateItem" };
                case ("hubshaparak", "17"):
                    return new Message() { RsCode = 1066, FaMessage = "متاسفانه، اطلاعات ارسال شده نامعتبر است", EnMessage = "Unfortunately,sent data is not valid.", Title = "InvalidData" };
                case ("hubshaparak", "4"):
                    return new Message() { RsCode = 1066, FaMessage = "متاسفانه، اطلاعات ارسال شده نامعتبر است", EnMessage = "Unfortunately,sent data is not valid.", Title = "InvalidData" };
                case ("hubshaparak", "5"):
                    return new Message() { RsCode = 1066, FaMessage = "متاسفانه، اطلاعات ارسال شده نامعتبر است", EnMessage = "Unfortunately,sent data is not valid.", Title = "InvalidData" };
                case ("hubshaparak", "11"):
                    return new Message() { RsCode = 1123, FaMessage = "خطای سرویس", EnMessage = "Error in proccessing request.", Title = "ServiceInternalError" };
                case ("hubshaparak", "7"):
                    return new Message() { RsCode = 1198, FaMessage = "موجودی کافی نیست", EnMessage = "Not Enough Money Error", Title = "NotEnoughMoneyError" };
                case ("hubshaparak", "16"):
                    return new Message() { RsCode = 1651, FaMessage = "به علت بروز مشکل عملیات شما انجام نشد", EnMessage = "Operation failed because of a problem", Title = "OperationFailedProblem" };
                case ("hubshaparak", "15"):
                    return new Message() { RsCode = 1663, FaMessage = "انجام درخواست امکان‌پذیر نمی باشد", EnMessage = "Unable to process request", Title = "UnableProcessRequest" };
                case ("hubshaparak", "12"):
                    return new Message() { RsCode = 1721, FaMessage = "در حال حاضر اين خدمت در دسترس نيست", EnMessage = "Service is unavailable", Title = "ServiceIsUnavailable" };
                case ("hubshaparak", "9"):
                    return new Message() { RsCode = 1951, FaMessage = "عدم امکان برداشت / واریز", EnMessage = " Impossibility of withdrawal / deposit", Title = " ImpossibilityWithdrawalDeposit" };
                case ("rayanmehr", "19"):
                    return new Message() { RsCode = 5080, FaMessage = "محصول صحیح نمی باشد.", EnMessage = "The product is not correct.", Title = " ProductIsNotCorrect" };
                case ("rayanmehr", "17"):
                    return new Message() { RsCode = 2078, FaMessage = "شماره ارجاع ارسالی توسط فروشنده تکراری است", EnMessage = "The reference number sent by the seller is duplicate", Title = "ReferenceNumberSentBySellerIsDuplicate" };
                case ("naja", "0"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("naja", "100"):
                    return new Message() { RsCode = 815, FaMessage = "خطا در احراز هویت", EnMessage = "AuthenticationFailed", Title = "AuthenticationFailed" };
                case ("naja", "325"):
                    return new Message() { RsCode = 1063, FaMessage = "شناسه پرداخت نادرست است", EnMessage = "Payment identification is not correct.", Title = "InvalidPaymentIdentification	" };
                case ("naja", "400"):
                    return new Message() { RsCode = 1733, FaMessage = "رکورد تکراری", EnMessage = "Duplicate Record", Title = "DuplicateRecord" };
                case ("naja", "401"):
                    return new Message() { RsCode = 1733, FaMessage = "رکورد تکراری", EnMessage = "Duplicate Record", Title = "DuplicateRecord" };
                case ("mrios", "101"):
                    return new Message() { RsCode = 2155, FaMessage = "توکن معتبر نمی باشد", EnMessage = "Mock", Title = " Mock" };
                case ("mrios", "110"):
                    return new Message() { RsCode = 2156, FaMessage = "توکن اشتباه است", EnMessage = "Mock", Title = " Mock" };
                case ("mrios", "200"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("shop", "0"):
                    return new Message() { RsCode = 1, FaMessage = "عملیات با موفقیت انجام شد.", EnMessage = "SuccessResult", Title = "SuccessResult" };
                case ("shop", "41600"):
                    return new Message() { RsCode = 2161, FaMessage = "شماره فاکتور رزرو شده است", EnMessage = "Invoice number has been reserved", Title = "InvoiceNumberHasBeenReserved" };
                case ("shop", "33500"):
                    return new Message() { RsCode = 2990, FaMessage = "موجود نبودن پین در زمان خرید.", EnMessage = "No pin available at the time of Purchase", Title = "NoPinAvailableTimePurchase" };
                case ("billcharge", "00"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("sayah", "11"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("sayah", "102"):
                    return new Message() { RsCode = 2125, FaMessage = "کد بانک نامعتبر است", EnMessage = "Invalid Bank Code", Title = "InvalidBankCode" };
                case ("sayah", "103"):
                    return new Message() { RsCode = 2310, FaMessage = "مشتری يافت نشد", EnMessage = "Customer could not be found", Title = "CustomerNotFound" };
                case ("sayah", "105"):
                    return new Message() { RsCode = 1355, FaMessage = "حساب اعلام نشده يافت نشد", EnMessage = "Not Found Unclaimed Account", Title = "NotFoundUnclaimedAccount" };
                case ("hamyari", "5"):
                    return new Message() { RsCode = 1038, FaMessage = "اطلاعات ورودي اشتباه مي باشد.", EnMessage = "input data is wrong", Title = "WrongInputParameters" };
                case ("bcptopupcharge", "0"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("bcptopupcharge", "1"):
                    return new Message() { RsCode = 0, FaMessage = "اشکال در پردازش تراکنش", EnMessage = "Invalid opration.", Title = "unsuccess" };
                case ("billCharge", "00"):
                    return new Message() { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("billCharge", "01"):
                    return new Message() { RsCode = 0, FaMessage = "اشکال در پردازش تراکنش", EnMessage = "Invalid opration.", Title = "unsuccess" };
                case ("pichak", "ICH104"):
                    return new Message() { RsCode = 2036, FaMessage = "مشتری صاحب حساب دارای چک برگشتی می باشد.", EnMessage = "The customer of the account holder has a returned cheque", Title = "CustomerAccountHolderHasReturnedCheque" };
                case ("pichak", "SYS101"):
                    return new Message() { RsCode = 1992, FaMessage = "داده ارسالی مطابق با مستند سرویس تنظیم نشده است.", EnMessage = "The submitted data is not set according to the service document", Title = "SubmittedDataNotSetAccordingServiceDocument" };
                case ("pichak", "IRC100"):
                    return new Message() { RsCode = 2299, FaMessage = "خطا در ارتباط با سامانه نهاب", EnMessage = "There is a problem in communication with Nahab", Title = "ProblemInCommunicationWithNahab" };
                case ("pichak", "IRC101"):
                    return new Message() { RsCode = 2307, FaMessage = "خطا در اطلاعات بازگشتي از نهاب", EnMessage = "Error in information from Nahab", Title = "ErrorInInformationFromNahab" };
                case ("pichak", "IRC102"):
                    return new Message() { RsCode = 2955, FaMessage = "شخص درخواستی موجود نمی باشد", EnMessage = "The request person is not available", Title = "RequestPersonNotAvailable" };
                case ("pichak", "IRC103"):
                    return new Message() { RsCode = 2954, FaMessage = "تعداد اعضای لیست ارسالی بیشتر از حد مجاز است", EnMessage = "The list of submitted member is more than allowed", Title = "ListMemberMoreThanAllowed" };
                case ("pichak", "CC102"):
                    return new Message { RsCode = 2963, FaMessage = "مبلغ چک مغایرت دارد", EnMessage = "The amount of cheque is inconsistent", Title = "InconsistentAmountOfCheque" };
                case ("pichak", "CC104"):
                    return new Message { RsCode = 2965, FaMessage = "شماره سریال چک مغایرت دارد", EnMessage = "The serial number of the cheque is inconsistent", Title = "InconsistentChequeSerialNumber" };
                case ("pichak", "CC119"):
                    return new Message { RsCode = 2979, FaMessage = "تاریخ سر رسید چک با زمان سر رسید ثبت شده در سامانه مطابقت ندارد", EnMessage = "The cheque due date does not match the registered due date", Title = "ChequeDueDateDoesNotMatchTheRegisteredDueDate" };
                case ("shop", "31500"):
                    return new Message { RsCode = 1675, FaMessage = "شماره کارت صحیح نمی باشد", EnMessage = "INVALID_PARAMETER_CARD_NUMBER", Title = "InvalidCardNumber" };
                case ("pichak", "RC103"):
                    return new Message { RsCode = 2993, FaMessage = "وضعیت چک قابل ابطال نمی باشد", EnMessage = "The status of the check cannot be revoked", Title = "StatusOfChequeCannotBeRevoked" };
                case ("kosar", "0"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("kosar", "-1"):
                    return new Message { RsCode = 3062, FaMessage = "رمزگذاری رمز اول معتبر نیست", EnMessage = "The first password encryption is not valid", Title = "InvalidTheFirstPasswordEncryption" };
                case ("sayad", "400"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };

                case ("samacheque", "chq417"):
                    return new Message { RsCode = 3107, FaMessage = "نوع مشتري صحيح نمي باشد", EnMessage = "The customer type is incorrect", Title = "CustomerTypeIsIncorrect" };
                case ("samacheque", "chq401"):
                    return new Message { RsCode = 3098, FaMessage = "شهاب صحيح نمي باشد", EnMessage = "Shahab is not correct", Title = "ShahabNotCorrect" };
                case ("samacheque", "chq404"):
                    return new Message { RsCode = 3099, FaMessage = "نوع شخص صحيح نمي باشد", EnMessage = "Type of person is not correct", Title = "PersonTypeNotCorrect" };

                case ("edgham", "SUCCESSFUL"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("edgham", "SERVICE_ERROR"):
                    return new Message { RsCode = 1197, FaMessage = "خطای سرویس", EnMessage = "Service Error", Title = "ServiceError" };
                case ("samacheque", "chq452"):
                    return new Message { RsCode = 3119, FaMessage = "اطلاعات در سامانه وجود دارد", EnMessage = "Information exists in the system", Title = "InformationExistsInTheSystem" };
                case ("samacheque", "chq403"):
                    return new Message { RsCode = 2249, FaMessage = "نوع جنسیت معتبر نمی باشد	", EnMessage = "Gender type is invalid", Title = "InvalidGenderType" };
                case ("samacheque", "chq402"):
                    return new Message { RsCode = 1676, FaMessage = "کد ملی صحیح نمی باشد", EnMessage = "INVALID_PARAMETER_NATIONAL_CODE", Title = "InvalidNationalCode" };
                case ("cbiibaninquiry", "01"):
                    return new Message { RsCode = 1128, FaMessage = "شبا نامعتبر است", EnMessage = "Invalid IBAN.", Title = "InvalidIBAN" };
                case ("cbiibaninquiry", "06"):
                    return new Message { RsCode = 1129, FaMessage = "بانک مقصد نامعتبر است", EnMessage = "Destination bank not found.", Title = "NoBankCodeFound" };
                case ("cbiibaninquiry", "00"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("samacheque", "chq451"):
                    return new Message { RsCode = 2934, FaMessage = "چک مورد نظر یافت نشد", EnMessage = "cheque not found", Title = "ChequeNotFound" };
                case ("core", "de_409"):
                    return new Message { RsCode = 3182, FaMessage = "گواهی پرداختی با این کد گواهی یافت نشد", EnMessage = "Payment certificate with this certificate code could not be found", Title = "NotFoundPaymentCertificatewithThisCertificateCode" };
                case ("core", "de_408"):
                    return new Message { RsCode = 3186, FaMessage = "مقدار کدگواهی را با مقدار مناسب پر کنید", EnMessage = "Fill in the certificate code value with the appropriate value", Title = "CertificateCodeIsInappropriate" };
                case ("shaparak", "13"):
                    return new Message { RsCode = 3164, FaMessage = "عدم دریافت پاسخ از سرویس بیرونی", EnMessage = "No Response From External Service", Title = "NoResponseFromExternalService" };
                case ("switch", "100"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("switch", "7005"):
                    return new Message { RsCode = 3184, FaMessage = "بازه زمانی ارسال درخواست رعایت نشده است.(کمتر از 10 دقیقه)", EnMessage = "Request timespan not observed", Title = "RequestTimespanNotObserved" };
                case ("sahandcms", "Success-General"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("samacheque", "chq455"):
                    return new Message { RsCode = 3122, FaMessage = "چك مورد نظر قبلا در سيستم ثبت شده است و مي بايست وجود صاحب حساب و ذينفع آن بررسي شود	", EnMessage = "ChequeHasAlreadyBeenRegisteredInSystem", Title = "ChequeHasAlreadyBeenRegisteredInSystem" };
                case ("core", "CMPLEXPEND_01"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "CHQ_1"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                case ("core", "NP_01"):
                    return new Message { RsCode = 1, FaMessage = "عمليات با موفقيت انجام شد", EnMessage = "The operation finished successfuly.", Title = "SuccessResult" };
                default:
                    return new Message() { RsCode = 0, FaMessage = "خطا در پردازش ترانش بانکی.", EnMessage = "Invalid opration", Title = "unsuccess" };
            }
        }

        public async Task<Dictionary<string, string>> GetMediatorServiceOptions()
        {
            return await Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions);
        }

        public async Task<(bool IsSuccess, int rsCode)> CheckTransactionIdFormat(string tid, ClientModel client)
        {
            if (client == null)
                return await Task.FromResult((false, 1644));

            var res = (true, 1635);
            try
            {
                var tidParts = tid.Split('-');

                if (tidParts.Any(string.IsNullOrWhiteSpace))
                    return await Task.FromResult((false, 1418));

                if (tidParts.Length != 3 && tidParts.Length != 4)
                    return await Task.FromResult((false, 1418));

                if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                    return await Task.FromResult((false, 1418));

                if (tidParts.Length == 3)
                {
                    if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                        return await Task.FromResult((false, 1418));
                }

                if (tidParts.Length == 4)
                {
                    if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                        return await Task.FromResult((false, 1418));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult((false, 0));
            }

            return await Task.FromResult(res);
        }

        public async Task<string> GetMediatorServiceOption(string key)
        {

            return await (!SystemSettings.RequestManagerOptions.MediatorOptions.ContainsKey(key) ?
                        Task.FromResult(string.Empty) :
                        Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions[key]));

        }

        public Task GetRequestManagerOptions()
        {
            throw new NotImplementedException();
        }

        public async Task<int> MapRSCodeCoreToEdgham(string coreRsCode)
        {
            switch (coreRsCode)
            {
                case "LO_01":
                    return 1;
                default:
                    return 0;
            }

        }

        public Task<string> CoreStatementMappings(string code)
        {
            throw new NotImplementedException();
        }

        public Task<string> SepahAccountTypeMappings(string code)
        {
            throw new NotImplementedException();
        }

        public Task<EncOtpRequestData> Encrypt(byte[] data, string publicKey)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> Decrypt(EncryptedMessage message, string rsaPrivateKey)
        {
            throw new NotImplementedException();
        }

        public bool VerifyHarimSign(DispatcherMessage dispatcherMessage, string uri, string publicKey, string queryString = null)
        {
            throw new NotImplementedException();
        }

        public void SetHarimSignature(DispatcherMessage dispatcherMessage, string privateKeyXml, string queryString = null,
            string[] exceptionHeaders = null)
        {
            throw new NotImplementedException();
        }

        public Task<int> MapRSCodeCMSToEdgham(ICmsBaseResponseObject item)
        {
            throw new NotImplementedException();
        }

        public IMapper GetMapper()
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateNewTid(ClientModel client, bool isGenerateFourPartTrxId = false)
        {
            string trxId;
            var code = 'C' + client.Id.ToString();
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            if (isGenerateFourPartTrxId)
            {
                var date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                trxId = $"{code}-E{guid}-{date}-{("E" + code + guid + date).GetStringCheckSum()}";
            }
            else
                trxId = $"{code}-E{guid}-{("E" + code + guid).GetStringCheckSum()}";

            return Task.FromResult(trxId);
        }

        public Task<string> GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber)
        {
            var code = 'C' + client?.Id.ToString();
            var randomPart = randNumber.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");
            var id = $"{code}-E{randomPart}-{("E" + code + randomPart).Sum(x => x)}";

            return Task.FromResult(id);
        }

        public string GetSpecialNumberByTransactionId(ClientModel client, string transactionId)
        {
            throw new NotImplementedException();
        }

        public async Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId, int moduleApiId, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "", string TransactionKindStep = "", string requestBody = "", int? moduleId = null, string requestUrl = "")
        {
            var result = new GetTranasctionModel();

            if (client == null)
                result.RsCode = 1644;
            else
            {
                if (string.IsNullOrWhiteSpace(tid))
                    tid = await GenerateNewTid(client, isGenerateFourPartTrxId);
                else
                {
                    var tidParts = tid.Split('-');

                    if (tidParts.Any(string.IsNullOrWhiteSpace))
                        result.RsCode = 1644;

                    else if (tidParts.Length != 3 && tidParts.Length != 4)
                        result.RsCode = 1644;

                    else if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                        result.RsCode = 1644;

                    if (tidParts.Length == 3)
                    {
                        if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                            result.RsCode = 1644;
                    }

                    if (tidParts.Length == 4)
                    {
                        if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                            result.RsCode = 1644;
                    }
                }

                if (result.RsCode == 0)
                {
                    result.TransactionId = tid;
                    result.RsCode = 1;
                    result.IsSuccess = result.RsCode == 1;
                    result.Response = new TransactionSmallViewModel();
                }

            }

            return result;

        }

        public async Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId)
        {

            var result = new GetExistsTranasctionModel { TransactionId = tid };

            if (client == null)
                result.RsCode = 1644;

            if (string.IsNullOrWhiteSpace(tid))
                result.RsCode = 1635;

            var tidParts = tid.Split('-');

            if (tidParts.Any(string.IsNullOrWhiteSpace))
                result.RsCode = 1644;

            if (tidParts.Length != 3 && tidParts.Length != 4)
                result.RsCode = 1644;

            if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                result.RsCode = 1644;

            if (tidParts.Length == 3)
            {
                if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (tidParts.Length == 4)
            {
                if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (result.RsCode == 0)
            {
                result.RsCode = 1;
                result.IsSuccess = result.RsCode == 1;
                result.IsExists = result.RsCode != 1055;
                result.Response = new TransactionSmallViewModel();
            }

            return await Task.FromResult<GetExistsTranasctionModel>(result);

        }

        public Task<(bool IsSuccess, int rsCode)> InsertNonEsbTransactionId(string tid)
        {
            throw new NotImplementedException();
        }

        public Task<(bool IsSuccess, int rsCode)> UpdateClientPassword(int clientId, string sessionId, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public string FillSoapActionHeaderIfEmpty(RequestContext context, byte[] requestBodyBytes)
        {
            throw new NotImplementedException();
        }

        public Task<bool> InsertTransactionMapping(string transactionId, string sequenceNumber, int clientId, string transactionDate,
            long internalRefnum = 0, long internalSeqCounter = 0)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetTransactionBySequenceDate(string sequenceNumber, string transactionDate)
        {
            throw new NotImplementedException();
        }

        public async Task<long> GetRefNumber()
        {
            var randomNumber = new Random().Next(100, 2147483647);
            var refNumber = (SystemSettings.RequestManagerOptions.RefNumberPrefix + randomNumber.ToString()).ToSafeLong();
            return refNumber;
        }

        public Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout, List<TransformHeaderModel> outputTransformHeaders = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueue(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }


        public Task<ClientModel> GetClientBySsoIdAsync(string SsoClientId)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            return Task.FromResult(payload);
        }

        public Task<string> SignRsa(string key, byte[] dataToSign, string algorithm, string padding)
        {
            throw new NotImplementedException();
        }

        public Task<string> SignRsa(CspParameters key, byte[] dataToSign, string algorithm, string padding = null)
        {
            throw new NotImplementedException();
        }

        public Task<Dictionary<string, string[]>> EsbSignRequest(Uri uri, byte[] requestBody, string apiKey)
        {
            var header = new Dictionary<string, string[]>
            {
                { "Signature", new[] { "wQrOTDJCiH1dnURPxy9tPIzuu8w5B06Lu9sxuccsAIXAu6nwvxFpE88rewDAXNka28LDaa4g6i7KRdUfStZkOQ1i1VyxKBt9j5xwdgONpb5EW3nY3uCNQDePQWnVErIi5qNfig3f7/1umBapllcMwG16MfYFEcUNW424r57vYI0=" } },
                { "ApiKey",new[]{ "11111111-1111-1111-1111-111111111111" } },
                { "Accept-version",new[]{"2"} }
            };
            return Task.FromResult(header);
        }

        public Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "", string TransactionKindStep = "", string requestBody = "", int? moduleId = null, string requestUrl = "")
        {

            var result = new GetTranasctionModel();
            result.IsSuccess = true;

            return Task.FromResult<GetTranasctionModel>(result);

        }

        public Task<(bool IsSuccess, string TrxId)> GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber, DateTime? dateTime = null)
        {
            var result = (true, "");

            return Task.FromResult<(bool, string)>(result);

        }

        public Task<ClientModel> GetClientByIpAsync(string ipAddress)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseMessage> SendingHttpRequestToProxySync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseMessage> SendingHttpRequestToProxyAsync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<IQueueResponseModel> SendingRequestToProxySync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<IQueueResponseModel> SendingRequestToProxyAsync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, HttpContext context = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingTrxToQueue(IQueueSendTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<BtmResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallSync<T>(IBtmRequest model) where T : new()
        {
            throw new NotImplementedException();
        }

        public Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> GetClientServiceAccessOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            throw new NotImplementedException();
        }

        public Task<BtmResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallAsync<T>(IBtmRequest model) where T : new()
        {
            throw new NotImplementedException();
        }

        public Task SetRequestCache(EsbCacheItemModel model)
        {
            throw new NotImplementedException();
        }

        public Task<EsbCacheItem> GetCachedRequest(string cacheKey)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestCacheSync(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestCache(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestCacheAsync(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null)
        {
            return Task.FromResult(model);
        }

        public async Task<string> GetEncryptionKey()
        {
            var guid = Guid.NewGuid().ToString();
            return guid;
        }

        public Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, RequestContext context = null)
        {
            throw new NotImplementedException();
        }

        public async Task SendingEndpointLogToQueue(DispatcherMessage dispatcherMessage)
        {

        }
        bool IRequestManager.IsPod(Dictionary<string, string> options, string iban, string accountNumber, string cardNumber)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string requestUrl = "", string requestBody = "", int? moduleId = null, string reqUrl = "")
        {
            throw new NotImplementedException();
        }

        public Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId, TransactionKind transactionKind, string requestUrl = "")
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueueSync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message, string TopicUserName, string TopicPassword)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public Task<Message> GetThirdPartyResultMessagesOrSelectRsCode(string sourceName, string sourceRsCode, int selectRsCode = 4129, int rsCodeDef = 0)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsyncRequest(RequestResponseModel requestResponse, string responseBody, int? forcedToState = null)
        {
            throw new NotImplementedException();
        }

        public Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null, bool disableDb = false)
        {
            throw new NotImplementedException();
        }

        public Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disableDb = false)
        {
            throw new NotImplementedException();
        }

        public Task RemoveRequestCached(string cacheKey)
        {
            throw new NotImplementedException();
        }
    }
}

