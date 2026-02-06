using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models;
using System;


namespace Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static string ValidModel { get; }
        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel)
                };

                return theoryData;
            }
        }

        private static string BuildSuccessModel()
        {
            return @"{""hasError"":false,""messageId"":0,""referenceNumber"":""166472857"",""errorCode"":0,""count"":0,""ott"":""1513478ffe01cc0f"",""result"":{""id"":0,""creationDate"":0,""primaryAmount"":0,""installments"":[{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":200000,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1640066213704,""installmentId"":1,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1640930213704,""installmentId"":2,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1641794213704,""installmentId"":3,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1642658213704,""installmentId"":4,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1643522213704,""installmentId"":5,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1644386213704,""installmentId"":6,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1645250213704,""installmentId"":7,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1646114213704,""installmentId"":8,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1646978213704,""installmentId"":9,""deferredDate"":0},{""id"":0,""amount"":1030000,""remainAmount"":0,""interestAmount"":0,""remainInterestAmount"":0,""commissionAmount"":0,""remainCommissionAmount"":0,""dueDate"":1647842213704,""installmentId"":10,""deferredDate"":0}],""preSettlements"":[{""id"":0,""paidInstallmentCount"":0,""amount"":10100000,""interestAmount"":101000,""commissionAmount"":0,""preSettlementId"":1},{""id"":0,""paidInstallmentCount"":1,""amount"":9090000,""interestAmount"":90900,""commissionAmount"":0,""preSettlementId"":2},{""id"":0,""paidInstallmentCount"":2,""amount"":8080000,""interestAmount"":80800,""commissionAmount"":0,""preSettlementId"":3},{""id"":0,""paidInstallmentCount"":3,""amount"":7070000,""interestAmount"":70700,""commissionAmount"":0,""preSettlementId"":4},{""id"":0,""paidInstallmentCount"":4,""amount"":6060000,""interestAmount"":60600,""commissionAmount"":0,""preSettlementId"":5},{""id"":0,""paidInstallmentCount"":5,""amount"":5050000,""interestAmount"":50500,""commissionAmount"":0,""preSettlementId"":6},{""id"":0,""paidInstallmentCount"":6,""amount"":4040000,""interestAmount"":40400,""commissionAmount"":0,""preSettlementId"":7},{""id"":0,""paidInstallmentCount"":7,""amount"":3030000,""interestAmount"":30300,""commissionAmount"":0,""preSettlementId"":8},{""id"":0,""paidInstallmentCount"":8,""amount"":2020000,""interestAmount"":20200,""commissionAmount"":0,""preSettlementId"":9},{""id"":0,""paidInstallmentCount"":9,""amount"":1030000,""interestAmount"":10300,""commissionAmount"":0,""preSettlementId"":10}],""totalAmount"":10300000,""guarantorAmount"":100000,""active"":false,""settledDate"":0,""canceledDate"":0,""breathingPeriodCount"":0,""createdOffline"":false,""totalPreSettlementAmount"":0,""extendedCount"":0,""lastSyncDate"":0}}";

            //var retResponse = new Response()
            //{

            //    Count =2,// RandomGenerator.IntegerMaker.Get(),
            //    ErrorCode = 0,
            //    HasError = false,
            //    Message = string.Empty,
            //    MessageId = 0,
            //    Ott = RandomGenerator.StringMaker.Get(),
            //    ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
            //    Result = new ResultRoot
            //    {
            //        Id = RandomGenerator.LongMaker.Get(),
            //        CreationDate = RandomGenerator.LongMaker.Get(),
            //        PrimaryAmount = RandomGenerator.LongMaker.Get(),
            //        Installments = new List<ResultInstallments>() { GetResultInstallments() },
            //        PreSettlements = new List<ResultPreSettlements>() { GetResultPreSettlements() },
            //        TotalAmount = RandomGenerator.LongMaker.Get(),
            //        GuarantorAmount = RandomGenerator.LongMaker.Get(),
            //        UniqueNumber = RandomGenerator.StringMaker.Get(),
            //        StatusCode = RandomGenerator.StringMaker.Get(),
            //        Business = GetResultBusiness(),
            //        User = GetResultDestUser(),
            //        PreSettlementInvoice = GetResultPrepaidInvoice(),
            //        Active = false,
            //        BillNumber = RandomGenerator.StringMaker.Get(),
            //        PersianCreationDate = RandomGenerator.StringMaker.Get(),
            //        PrepaidInvoice = GetResultPrepaidInvoice(),
            //        SubjectInvoice = GetResultPrepaidInvoice(),
            //        Plan = GetResultPlan(),
            //        Contract = GetResultContract(),
            //        AssuranceNumber = RandomGenerator.StringMaker.Get(),
            //        AssuranceIdentifier = RandomGenerator.StringMaker.Get(),
            //        ClearInstallmentToolId = RandomGenerator.StringMaker.Get(),
            //        ClearInstallmentToolCode = RandomGenerator.StringMaker.Get(),
            //        SettledDate = RandomGenerator.LongMaker.Get(),
            //        CanceledDate = RandomGenerator.LongMaker.Get(),
            //        TransferToFollowerSrv = GetResultTransferToFollowerSrv(),
            //        BreathingPeriodType = RandomGenerator.StringMaker.Get(),
            //        BreathingPeriodCount = RandomGenerator.LongMaker.Get(),
            //        CreatedOffline = false,
            //        TotalPreSettlementAmount = RandomGenerator.LongMaker.Get(),
            //        PaymentNumber = RandomGenerator.StringMaker.Get(),
            //        ExtendedCount = RandomGenerator.LongMaker.Get(),
            //        BankLoanAccountNumber = RandomGenerator.StringMaker.Get(),
            //        CommissionInvoice = GetResultCommissionInvoice(),
            //        CreditCardPaymentDetailSrv = GetCreditCardPaymentDetailSrv(),
            //        LastSyncDate = RandomGenerator.LongMaker.Get(), 
            //    }
            //};
            //return retResponse;
        }

        #region PrivateMethods

        private static ResultInstallments GetResultInstallments()
        {
            return new ResultInstallments()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                RemainAmount = RandomGenerator.LongMaker.Get(),
                InterestAmount = RandomGenerator.LongMaker.Get(),
                RemainInterestAmount = RandomGenerator.LongMaker.Get(),
                CommissionAmount = RandomGenerator.LongMaker.Get(),
                RemainCommissionAmount = RandomGenerator.LongMaker.Get(),
                DueDate = RandomGenerator.LongMaker.Get(),
                InstallmentId = RandomGenerator.LongMaker.Get(),
                Status = RandomGenerator.StringMaker.Get(),
                RelatedInvoices = new List<ResultCustomerInvoice> { GetResultRelatedInvoices() },
                LoanSrv = GetResultLoanSrv(),
                DeferredDate = RandomGenerator.LongMaker.Get(),
            };

        }
        private static ResultCustomerInvoice GetResultRelatedInvoices()
        {
            return new ResultCustomerInvoice()
            {
                Id = RandomGenerator.LongMaker.Get(),
                TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                DelegationAmount = RandomGenerator.LongMaker.Get(),
                TotalAmount = RandomGenerator.LongMaker.Get(),
                PayableAmount = RandomGenerator.LongMaker.Get(),
                Vat = RandomGenerator.LongMaker.Get(),
                DeliveryDate = RandomGenerator.LongMaker.Get(),
                IssuanceDate = RandomGenerator.LongMaker.Get(),
                BillNumber = RandomGenerator.StringMaker.Get(),
                IssuancePersianDate = RandomGenerator.StringMaker.Get(),
                PaymentBillNumber = RandomGenerator.StringMaker.Get(),
                BankGateway = GetResultBankGateway(),
                TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                UniqueNumber = RandomGenerator.StringMaker.Get(),
                TrackerId = RandomGenerator.LongMaker.Get(),
                TerminalNumber = RandomGenerator.LongMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                PaymentDate = RandomGenerator.LongMaker.Get(),
                Payed = false,
                Serial = RandomGenerator.LongMaker.Get(),
                Canceled = false,
                CancelDate = RandomGenerator.LongMaker.Get(),
                Business = GetResultBusiness(),
                //List<ResultInvoiceItemSrv> InvoiceItemSrvs          =RandomGenerator.LongMaker.Get(),////inja
                GuildSrv = GetResultGuild(),
                //ResultAddressSrv AddressSrv                         =RandomGenerator.LongMaker.Get(),////inja
                UserSrv = GetResultDestUser(),
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                CellphoneNumber = RandomGenerator.StringMaker.Get(),
                Closed = false,
                VerificationNeeded = false,
                VerificationDate = RandomGenerator.LongMaker.Get(),
                EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                Wallet = RandomGenerator.StringMaker.Get(),
                Metadata = RandomGenerator.StringMaker.Get(),
                SubInvoices = new List<ResultInvoiceSrv> { GetResultInvoiceSrv() },
                Safe = false,
                PostVoucherEnabled = false,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                IssuerSrv = GetResultDestUser(),
                WillBePaidAt = RandomGenerator.LongMaker.Get(),
                WillBeBlocked = false,
                WillBlockedFor = RandomGenerator.LongMaker.Get(),
                WillBePaid = false,
                UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                PaymentToolCode = RandomGenerator.StringMaker.Get(),
                BillSettled = false,
                Withdrawable = false,
                Rrn = RandomGenerator.StringMaker.Get(),
                ShaparakTransactionDate = RandomGenerator.LongMaker.Get(),
                Payer = GetResultDestUser(),
                DepositId = RandomGenerator.StringMaker.Get(),
                DepositBillId = RandomGenerator.StringMaker.Get(),
                Caller = GetResultCaller(),
                ShaparakTerminal = GetResultShaparakTerminal(),
                Edited = false,
                Waiting = false,
                SubInvoice = false,
                AddressSrv = GetAddressSrv(),
                CustomerInvoice = GetResultInvoiceSrv(),
                InvoiceItemSrvs = new List<ResultInvoiceItemSrv>() { GetResultInvoiceItemSrv() }
            };
        }
        private static ResultLoanSrv GetResultLoanSrv()
        {
            return new ResultLoanSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                SubjectInvoice = GetResultCommissionInvoice(),
                Grantor = GetResultGrantor(),
                Contract = GetResultContract(),
            };

        }
        private static ResultInvoiceItemSrv GetResultInvoiceItemSrv()
        {
            return new ResultInvoiceItemSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                ProductSrv = GetResultProductSrv(),
                ProductShortSrv = GetResultProductShortSrv(),
                Amount = RandomGenerator.LongMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                Quantity = RandomGenerator.LongMaker.Get(),
                Discount = RandomGenerator.LongMaker.Get(),
                VoucherUsageSrvs = new List<ResultVoucherUsageSrv>() { GetResultVoucherUsageSrv() }

            };
        }
        private static ResultTagTrees GetResultTagTrees()
        {
            return new ResultTagTrees()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Code = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResultAttributeValue GetResultAttributeValue()
        {
            return new ResultAttributeValue()
            {
                Code = RandomGenerator.StringMaker.Get(),
                Value = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResultVoucherUsageSrv GetResultVoucherUsageSrv()
        {
            return new ResultVoucherUsageSrv()
            {
                Hash = RandomGenerator.StringMaker.Get(),
                UsedAmount = RandomGenerator.LongMaker.Get(),
                ConsumDate = RandomGenerator.LongMaker.Get(),
                ConsumedAmount = RandomGenerator.LongMaker.Get(),
                Canceled = false,
                UserSrv = GetResultDestUser(),
                VoucherShorterSrv = GetResultVoucherShorterSrv(),
            };
        }
        public static ResultVoucherShorterSrv GetResultVoucherShorterSrv()
        {
            return new ResultVoucherShorterSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Active = false,
                Hash = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                CreditAmount = RandomGenerator.LongMaker.Get(),
                DiscountPercentage = RandomGenerator.LongMaker.Get(),
                CreationDate = RandomGenerator.LongMaker.Get(),
                ExpireDate = RandomGenerator.LongMaker.Get(),
                UsedAmount = RandomGenerator.LongMaker.Get(),
                Type = RandomGenerator.LongMaker.Get(),
                PerUserUsageLimitCount = RandomGenerator.LongMaker.Get(),
                Used = RandomGenerator.BoolMaker.Get()
            };
        }
        private static ResultProductSrv GetResultProductSrv()
        {
            return new ResultProductSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Version = RandomGenerator.LongMaker.Get(),
                TimelineId = RandomGenerator.LongMaker.Get(),
                EntityId = RandomGenerator.LongMaker.Get(),
                ForwardedId = RandomGenerator.LongMaker.Get(),
                NumOfLikes = RandomGenerator.LongMaker.Get(),
                NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                NumOfShare = RandomGenerator.LongMaker.Get(),
                NumOfFavorites = RandomGenerator.LongMaker.Get(),
                NumOfComments = RandomGenerator.LongMaker.Get(),
                Timestamp = RandomGenerator.LongMaker.Get(),
                Enable = false,
                Hide = false,
                ReplyPostConfirmation = false,
                Business = GetResultBusiness(),
                UserSrv = GetResultDestUser(),
                Rate = GetResultRateSrv(),
                UserPostInfo = GetResultUserPostInfo(),
                Metadata = RandomGenerator.StringMaker.Get(),
                LgContent = RandomGenerator.StringMaker.Get(),
                Latitude = RandomGenerator.LongMaker.Get(),
                Longitude = RandomGenerator.LongMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.Get(),
                CanComment = false,
                CanLike = false,
                CanRate = false,
                Tags = new List<string> { RandomGenerator.StringMaker.Get() },
                TagTrees = new List<ResultTagTrees>() { GetResultTagTrees() },
                RepliedItemSrv = GetResultRepliedItemSrv(),
                AttributeValues = new List<ResultAttributeValue>() { GetResultAttributeValue() },
                TemplateCode = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                CategoryList = new List<string> { RandomGenerator.StringMaker.Get() },
                PreviewInfo = GetResultPreviewInfo(),
                Preview = RandomGenerator.StringMaker.Get(),
                Unlimited = false,
                Price = RandomGenerator.LongMaker.Get(),
                AvailableCount = RandomGenerator.LongMaker.Get(),
                Discount = RandomGenerator.LongMaker.Get(),
                SaleInfo = GetResultSaleInfo(),
                Guild = GetResultGuild(),
                AllowUserInvoice = false,
                AllowUserPrice = false,
                SubProducts = new List<ResultSubProducts>() { GetResultSubProducts() },
                ProductGroup = GetResultProductGroup(),
                Content = RandomGenerator.StringMaker.Get(),
                Currency = GetResultCurrency(),
                ParentProduct = GetResultProductShortSrv(),
                RelatedProductsId = new List<long?>() { RandomGenerator.LongMaker.Get() },
                PreferredTaxRate = RandomGenerator.LongMaker.Get(),
            };
        }
        private static ResultRepliedItemSrv GetResultRepliedItemSrv()
        {
            return new ResultRepliedItemSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Version = RandomGenerator.LongMaker.Get(),
                TimelineId = RandomGenerator.LongMaker.Get(),
                EntityId = RandomGenerator.LongMaker.Get(),
                ForwardedId = RandomGenerator.LongMaker.Get(),
                NumOfLikes = RandomGenerator.LongMaker.Get(),
                NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                NumOfShare = RandomGenerator.LongMaker.Get(),
                NumOfFavorites = RandomGenerator.LongMaker.Get(),
                NumOfComments = RandomGenerator.LongMaker.Get(),
                Timestamp = RandomGenerator.LongMaker.Get(),
                Enable = false,
                Hide = false,
                ReplyPostConfirmation = false,
                Business = GetResultBusiness(),
                UserSrv = GetResultDestUser(),
                Rate = GetResultRateSrv(),
                UserPostInfo = GetResultUserPostInfo(),
                Metadata = RandomGenerator.StringMaker.Get(),
                LgContent = RandomGenerator.StringMaker.Get(),
                Latitude = RandomGenerator.LongMaker.Get(),
                Longitude = RandomGenerator.LongMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.Get(),
                CanComment = false,
                CanLike = false,
                CanRate = false,
                Tags = new List<string>() { RandomGenerator.StringMaker.Get() },
                TagTrees = new List<ResultTagTrees>() { GetResultTagTrees() },
                RepliedItemSrv = GetResultRepliedItemSrv(),
                AttributeValues = new List<ResultAttributeValue>() { GetResultAttributeValue() },
                TemplateCode = RandomGenerator.StringMaker.Get(),

            };
        }
        private static ResultProductGroup GetResultProductGroup()
        {
            return new ResultProductGroup()
            {
                Id = RandomGenerator.LongMaker.Get(),
                SharedAttributeCodes = new List<string> { RandomGenerator.StringMaker.Get() },
            };
        }
        private static ResultSubProducts GetResultSubProducts()
        {
            return new ResultSubProducts()
            {
                Id = RandomGenerator.LongMaker.Get(),
                PreviewInfo = GetResultPreviewInfo(),
                AvailableCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                Discount = RandomGenerator.LongMaker.Get(),
                AttributeValues = new List<ResultAttributeValue>() { GetResultAttributeValue() },
            };

        }
        private static ResultSaleInfo GetResultSaleInfo()
        {
            return new ResultSaleInfo()
            {
                Id = RandomGenerator.LongMaker.Get(),
                DiscountPercent = RandomGenerator.LongMaker.Get(),
                StartDate = RandomGenerator.LongMaker.Get(),
                EndDate = RandomGenerator.LongMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResultPreviewInfo GetResultPreviewInfo()
        {
            return new ResultPreviewInfo()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                HashCode = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                ActualWidth = RandomGenerator.LongMaker.Get(),
                ActualHeight = RandomGenerator.LongMaker.Get(),
                Width = RandomGenerator.LongMaker.Get(),
                Height = RandomGenerator.LongMaker.Get(),
            };

        }
        //private static ResultProductShortSrv GetResultProductShortSrv()
        //{
        //    return new ResultProductShortSrv()
        //    {
        //        Id = RandomGenerator.LongMaker.Get(),
        //        Name = RandomGenerator.StringMaker.Get(),
        //        Description = RandomGenerator.StringMaker.Get(),
        //        Price = RandomGenerator.LongMaker.Get(),
        //        AttributeValues = new List<ResultAttributeValue>() { GetResultAttributeValue() },
        //        TemplateCode = RandomGenerator.StringMaker.Get(),
        //        Currency = GetResultCurrency(),
        //        Business = GetResultBusiness()
        //    };
        //}
        private static ResultUserPostInfo GetResultUserPostInfo()
        {
            return new ResultUserPostInfo()
            {
                PostId = RandomGenerator.LongMaker.Get(),
                Liked = false,
                Disliked = false,
                Favorite = false,
            };
        }       
        private static ResultImageInfo GetResultImageInfo()
        {
            return new ResultImageInfo()
            {
                Name = RandomGenerator.StringMaker.Get(),
                HashCode = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                ActualWidth = RandomGenerator.LongMaker.Get(),
                ActualHeight = RandomGenerator.LongMaker.Get(),
                Width = RandomGenerator.LongMaker.Get(),
                Height = RandomGenerator.LongMaker.Get(),
                Id = RandomGenerator.LongMaker.Get(),

            };
        }
        private static ResultBusiness GetResultBusiness()
        {
            return new ResultBusiness
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                ImageInfo = GetResultImageInfo(),
                Image = RandomGenerator.StringMaker.Get(),
                NumOfProducts = RandomGenerator.LongMaker.Get(),
                Rate = GetResultRateSrv(),
                Sheba = RandomGenerator.StringMaker.Get(),
                Phone = RandomGenerator.StringMaker.Get(),
                ServiceCallName = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResultCommissionInvoice GetResultCommissionInvoice()
        {
            return new ResultCommissionInvoice
            {
                Id = RandomGenerator.LongMaker.Get(),
                PayableAmount = RandomGenerator.LongMaker.Get(),
                BillNumber = RandomGenerator.StringMaker.Get(),
                UniqueNumber = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                UserSrv = GetResultDestUser(),
                Business = GetResultBusiness(),
            };
        }
        private static ResultTransferToFollowerSrv GetResultTransferToFollowerSrv()
        {
            return new ResultTransferToFollowerSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                Date = RandomGenerator.StringMaker.Get(),
                Currency = GetResultCurrency(),
                Wallet = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.Get(),
                WalletSrv = GetResultWalletSrv(),
                CauseType = RandomGenerator.StringMaker.Get(),
                CauseId = RandomGenerator.StringMaker.Get(),
                CreationDate = RandomGenerator.LongMaker.Get(),
                DestUser = GetResultDestUser(),
            };
        }
        private static ResultCurrency GetResultCurrency()
        {
            return new ResultCurrency()
            {
                Code = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get()
            };

        }
        private static ResultWalletSrv GetResultWalletSrv()
        {
            return new ResultWalletSrv()
            {
                Code = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get()
            };

        }
        private static ResultPlan GetResultPlan()
        {
            return new ResultPlan()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Script = RandomGenerator.StringMaker.Get(),
                Contract = GetResultLoanContractSrv(),
                CreationDate = RandomGenerator.LongMaker.Get(),
                Creator = GetResultCreator(),
                Active = false,
                InterestRate = RandomGenerator.LongMaker.Get(),
                PenaltyScript = RandomGenerator.StringMaker.Get(),
                CardAccountGroupCode = RandomGenerator.StringMaker.Get(),
                Default = RandomGenerator.BoolMaker.Get()
            };
        }
        private static ResultLoanContractSrv GetResultLoanContractSrv()
        {
            return new ResultLoanContractSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                CreationDate = RandomGenerator.LongMaker.Get(),
                Guarantor = RandomGenerator.StringMaker.Get(),
                PlanList = new List<ResultPlan> { GetResultPlan() },
                Grantor = GetResultGrantor(),
                CommissionRate = RandomGenerator.DecimalMaker.Get(),
                GuaranteedRate = RandomGenerator.DecimalMaker.Get(),
                AssuranceCreditUseRate = RandomGenerator.DecimalMaker.Get(),
                VersionNumber = RandomGenerator.StringMaker.Get(),
                LastVersion = RandomGenerator.BoolMaker.Get(),
                AllBusinessesPermitted = RandomGenerator.BoolMaker.Get(),
                AllProductsPermitted = RandomGenerator.BoolMaker.Get(),
                AllTerminalPermitted = RandomGenerator.BoolMaker.Get(),
                PermittedBusinessList = new List<ResultBusiness>() { GetResultBusiness() },
                PermittedProductList = new List<ResultProductShortSrv>() { GetResultProductShortSrv() },
                PermittedContactTypeList = new List<ResultContact>() { GetResultContact() },
                PermittedTerminalList = new List<ResultShaparakTerminal>() { GetResultShaparakTerminal() },
                LoanGrantorCeiling = RandomGenerator.DecimalMaker.Get(),
                MaxBreathingPeriodType = RandomGenerator.StringMaker.Get(),
                MaxBreathingPeriodCount = RandomGenerator.LongMaker.Get(),
                DefaultPlan = GetResultPlan(),
                EndDate = RandomGenerator.LongMaker.Get(),
                OwnerUser = GetResultDestUser(),
                InquiryNeededList = RandomGenerator.ListMaker.GetString(),
                InquiryPriorities = new List<long?> { RandomGenerator.LongMaker.Get() },
                AutoPayInstallment = RandomGenerator.BoolMaker.Get(),
                SubscriptionVerificationNeeded = RandomGenerator.BoolMaker.Get(),
                RotativeCredit = RandomGenerator.BoolMaker.Get(),
                CardContractInfoSrv = GetResultCardContractInfoSrv(),
                PrepaidRate = RandomGenerator.DecimalMaker.Get(),
                RegisterInBank = RandomGenerator.BoolMaker.Get(),
                RegisterInBankDuration = RandomGenerator.LongMaker.Get(),
                BankDetailInfoSrv = GetResultBankDetailInfo(),
                PartialInstallmentPayment = RandomGenerator.BoolMaker.Get(),
                ExtendInfo = GetResultExtendsInfo(),
                GrantorSupplyAmount = RandomGenerator.DecimalMaker.Get(),
                LinkForSendInSms = RandomGenerator.StringMaker.Get(),
                SubscriptionFeeAccountNumber = RandomGenerator.StringMaker.Get(),
                CommissionAccountNumber = RandomGenerator.StringMaker.Get(),
                CommissionPayTime = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.Get(),
                Creator = GetResultCreator(),
                Active = RandomGenerator.BoolMaker.Get(),
                ParentContract = GetResultContract(),
                SubContract = new List<ResultContract>() { GetResultContract() },
                ContractSubscriptionFee = RandomGenerator.DecimalMaker.Get(),
                MinAcceptableRank = RandomGenerator.LongMaker.Get(),
            };
        }
        private static ResultExtendsInfo GetResultExtendsInfo()
        {
            return new ResultExtendsInfo()
            {
                MaximumExtendingCount = RandomGenerator.LongMaker.Get(),
                MinimumExtendingDuration = RandomGenerator.LongMaker.Get(),
                MaximumExtendingDuration = RandomGenerator.LongMaker.Get(),
                MinimumDueDateIntervalDuration = RandomGenerator.LongMaker.Get(),
                ExtendedCommissionRate = RandomGenerator.DecimalMaker.Get(),
                ExtendPayItem = RandomGenerator.ListMaker.GetString(),
                DepositAccountNumber = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResultBankDetailInfo GetResultBankDetailInfo()
        {
            return new ResultBankDetailInfo()
            {
                EconomicalSectionCode = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                Duration = RandomGenerator.LongMaker.Get(),
                SpecialSanctionNumber = RandomGenerator.StringMaker.Get(),
                ApprovalReference = RandomGenerator.StringMaker.Get(),
                SanctionDuration = RandomGenerator.LongMaker.Get(),
                ReasonTypeCode = RandomGenerator.StringMaker.Get(),
                ResourceCode = RandomGenerator.LongMaker.Get(),
                UseType = RandomGenerator.LongMaker.Get(),
                ConsumptionPlaceCode = RandomGenerator.LongMaker.Get(),
                IsicEconomicalSection = RandomGenerator.StringMaker.Get(),
                IsicSubEconomicalSection = RandomGenerator.StringMaker.Get(),
                LoanTypeCode = RandomGenerator.StringMaker.Get(),
                MinimumTotalGrantAmount = RandomGenerator.LongMaker.Get(),
            };
        }
        private static ResultCardContractInfoSrv GetResultCardContractInfoSrv()
        {
            return new ResultCardContractInfoSrv()
            {
                CardCommissionRate = RandomGenerator.DecimalMaker.Get(),
                CardSubscriptionAmount = RandomGenerator.DecimalMaker.Get(),
                CashCardCommission = RandomGenerator.DecimalMaker.Get(),
                CashCardCommissionPayer = GetResultDestUser(),
                CashCardGroup = RandomGenerator.StringMaker.Get(),
                ContractRelatedUser = GetResultDestUser(),
                CardGroupSrv = GetResultCardGroupSrv(),
            };
        }
        private static ResultCardGroupSrv GetResultCardGroupSrv()
        {
            return new ResultCardGroupSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
                PersianName = RandomGenerator.StringMaker.Get(),
                Code = RandomGenerator.StringMaker.Get(),
                CardGroupId = RandomGenerator.StringMaker.Get(),
                CardGroupCode = RandomGenerator.StringMaker.Get(),
                CreationDate = RandomGenerator.StringMaker.Get(),
                User = GetResultDestUser(),
                IssueFee = RandomGenerator.DecimalMaker.Get(),
                PrintFee = RandomGenerator.DecimalMaker.Get(),
            };
        }
        private static ResultContact GetResultContact()
        {
            return new ResultContact()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Code = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                OwnerId = RandomGenerator.LongMaker.Get(),
                CreationDate = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.LongMaker.Get(),
                Access = RandomGenerator.StringMaker.Get(),
                Cancelable = RandomGenerator.BoolMaker.Get(),
                Scopes = RandomGenerator.ListMaker.GetString(),
            };
        }
        private static ResultGuild GetResultGuild()
        {
            return new ResultGuild()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Code = RandomGenerator.StringMaker.Get(),
                ImageInfo = GetResultImageInfo(),
                Selected = RandomGenerator.BoolMaker.Get(),
            };
        }
        private static ResultGrantor GetResultGrantor()
        {
            return new ResultGrantor
            {
                Id = RandomGenerator.LongMaker.Get(),
                Business = GetResultBusiness(),
                SupplyAmountTypeCode = RandomGenerator.StringMaker.Get(),
                SupplyAmountValue = RandomGenerator.StringMaker.Get(),
                Enable = false,
                Guild = GetResultGuild(),
                InterestGuild = GetResultGuild(),
                PenaltyGuild = GetResultGuild(),
            };
        }
        private static ResultContract GetResultContract()
        {
            return new ResultContract()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Guarantor = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Grantor = GetResultGrantor(),
                LoanGrantorCeiling = RandomGenerator.LongMaker.Get(),
                CreationDate = RandomGenerator.LongMaker.Get(),
                EndDate = RandomGenerator.LongMaker.Get(),
                Active = false,
                VersionNumber = RandomGenerator.StringMaker.Get(),
                CommissionRate = RandomGenerator.LongMaker.Get(),
            };
        }
        private static ResultPrepaidInvoice GetResultPrepaidInvoice()
        {
            return new ResultPrepaidInvoice()
            {
                Id = RandomGenerator.LongMaker.Get(),
                TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                DelegationAmount = RandomGenerator.LongMaker.Get(),
                TotalAmount = RandomGenerator.LongMaker.Get(),
                PayableAmount = RandomGenerator.LongMaker.Get(),
                Vat = RandomGenerator.LongMaker.Get(),
                DeliveryDate = RandomGenerator.LongMaker.Get(),
                IssuanceDate = RandomGenerator.LongMaker.Get(),
                BillNumber = RandomGenerator.StringMaker.Get(),
                IssuancePersianDate = RandomGenerator.StringMaker.Get(),
                PaymentBillNumber = RandomGenerator.StringMaker.Get(),
                BankGateway = GetResultBankGateway(),
                TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                UniqueNumber = RandomGenerator.StringMaker.Get(),
                TrackerId = RandomGenerator.LongMaker.Get(),
                TerminalNumber = RandomGenerator.LongMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                PaymentDate = RandomGenerator.LongMaker.Get(),
                Payed = false,
                Serial = RandomGenerator.LongMaker.Get(),
                Canceled = false,
                CancelDate = RandomGenerator.LongMaker.Get(),
                Business = GetResultBusiness(),
                //List<ResultInvoiceItemSrv> InvoiceItemSrvs          =RandomGenerator.LongMaker.Get(),////inja
                GuildSrv = GetResultGuild(),
                //ResultAddressSrv AddressSrv                         =RandomGenerator.LongMaker.Get(),////inja
                UserSrv = GetResultDestUser(),
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                CellphoneNumber = RandomGenerator.StringMaker.Get(),
                Closed = false,
                VerificationNeeded = false,
                VerificationDate = RandomGenerator.LongMaker.Get(),
                EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                Wallet = RandomGenerator.StringMaker.Get(),
                Metadata = RandomGenerator.StringMaker.Get(),
                SubInvoices = new List<ResultInvoiceSrv> { GetResultInvoiceSrv() },
                Safe = false,
                PostVoucherEnabled = false,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                IssuerSrv = GetResultDestUser(),
                WillBePaidAt = RandomGenerator.LongMaker.Get(),
                WillBeBlocked = false,
                WillBlockedFor = RandomGenerator.LongMaker.Get(),
                WillBePaid = false,
                UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                PaymentToolCode = RandomGenerator.StringMaker.Get(),
                BillSettled = false,
                Withdrawable = false,
                Rrn = RandomGenerator.StringMaker.Get(),
                ShaparakTransactionDate = RandomGenerator.LongMaker.Get(),
                Payer = GetResultDestUser(),
                DepositId = RandomGenerator.StringMaker.Get(),
                DepositBillId = RandomGenerator.StringMaker.Get(),
                Caller = GetResultCaller(),
                ShaparakTerminal = GetResultShaparakTerminal(),
                Edited = false,
                Waiting = false,
                SubInvoice = false,
                AddressSrv = GetAddressSrv(),
                CustomerInvoice = GetResultInvoiceSrv(),
                InvoiceItemSrvs = new List<ResultInvoiceItemSrv>() { GetResultInvoiceItemSrv() }
            };
        }
        private static ResultInvoiceSrv GetResultInvoiceSrv()
        {
            return new ResultInvoiceSrv()
            {
                Id = RandomGenerator.LongMaker.Get(),
                TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                DelegationAmount = RandomGenerator.LongMaker.Get(),
                TotalAmount = RandomGenerator.LongMaker.Get(),
                PayableAmount = RandomGenerator.LongMaker.Get(),
                Vat = RandomGenerator.LongMaker.Get(),
                DeliveryDate = RandomGenerator.LongMaker.Get(),
                IssuanceDate = RandomGenerator.LongMaker.Get(),
                BillNumber = RandomGenerator.StringMaker.Get(),
                IssuancePersianDate = RandomGenerator.StringMaker.Get(),
                PaymentBillNumber = RandomGenerator.StringMaker.Get(),
                BankGateway = GetResultBankGateway(),
                TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                UniqueNumber = RandomGenerator.StringMaker.Get(),
                TrackerId = RandomGenerator.LongMaker.Get(),
                TerminalNumber = RandomGenerator.LongMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                PaymentDate = RandomGenerator.LongMaker.Get(),
                Payed = false,
                Serial = RandomGenerator.LongMaker.Get(),
                Canceled = false,
                CancelDate = RandomGenerator.LongMaker.Get(),
                Business = GetResultBusiness(),
                //List<ResultInvoiceItemSrv> InvoiceItemSrvs          =RandomGenerator.LongMaker.Get(),////inja
                GuildSrv = GetResultGuild(),
                //ResultAddressSrv AddressSrv                         =RandomGenerator.LongMaker.Get(),////inja
                UserSrv = GetResultDestUser(),
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                CellphoneNumber = RandomGenerator.StringMaker.Get(),
                Closed = false,
                VerificationNeeded = false,
                VerificationDate = RandomGenerator.LongMaker.Get(),
                EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                Wallet = RandomGenerator.StringMaker.Get(),
                Metadata = RandomGenerator.StringMaker.Get(),
                SubInvoices = new List<ResultInvoiceSrv> { GetResultInvoiceSrv() },
                Safe = false,
                PostVoucherEnabled = false,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                IssuerSrv = GetResultDestUser(),
                WillBePaidAt = RandomGenerator.LongMaker.Get(),
                WillBeBlocked = false,
                WillBlockedFor = RandomGenerator.LongMaker.Get(),
                WillBePaid = false,
                UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                PaymentToolCode = RandomGenerator.StringMaker.Get(),
                BillSettled = false,
                Withdrawable = false,
                Rrn = RandomGenerator.StringMaker.Get(),
                ShaparakTransactionDate = RandomGenerator.LongMaker.Get(),
                Payer = GetResultDestUser(),
                DepositId = RandomGenerator.StringMaker.Get(),
                DepositBillId = RandomGenerator.StringMaker.Get(),
                Caller = GetResultCaller(),
                ShaparakTerminal = GetResultShaparakTerminal(),
                Edited = false,
                Waiting = false,
                SubInvoice = false,
                AddressSrv = GetAddressSrv(),
                CustomerInvoice = GetResultInvoiceSrv(),
                InvoiceItemSrvs = new List<ResultInvoiceItemSrv>() { GetResultInvoiceItemSrv() }
            };
        }
        private static ResultAddressSrv GetAddressSrv()
        {
            return new ResultAddressSrv()
            {

                Id = RandomGenerator.LongMaker.Get(),
                Address = RandomGenerator.StringMaker.Get(),
                City = RandomGenerator.StringMaker.Get(),
                State = RandomGenerator.StringMaker.Get(),
                Country = RandomGenerator.StringMaker.Get(),
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                FaxNumber = RandomGenerator.StringMaker.Get(),
                Postalcode = RandomGenerator.StringMaker.Get(),
                Latitude = RandomGenerator.DecimalMaker.Get(),
                Longitude = RandomGenerator.DecimalMaker.Get(),
                SimpleAddress = RandomGenerator.StringMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
                MainStreet = RandomGenerator.StringMaker.Get(),
                Alley = RandomGenerator.StringMaker.Get(),
                Floor = RandomGenerator.StringMaker.Get(),
                Unit = RandomGenerator.StringMaker.Get(),
                Plaque = RandomGenerator.StringMaker.Get(),
                Title = RandomGenerator.StringMaker.Get(),
                Default = RandomGenerator.BoolMaker.Get(), 
            };
        }
        private static ResultShaparakTerminal GetResultShaparakTerminal()
        {
            return new ResultShaparakTerminal()
            {
                Id = RandomGenerator.LongMaker.Get(),
                TerminalNumber = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                CreationDate = RandomGenerator.LongMaker.Get(), 
            };

        }
        private static ResultBankGateway GetResultBankGateway()
        {
            return new ResultBankGateway()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
                MerchantCode = RandomGenerator.StringMaker.Get(),
                TerminalCode = RandomGenerator.StringMaker.Get(), 
            };
        }
        private static ResultCreditCardPaymentDetailSrv GetCreditCardPaymentDetailSrv()
        {
            return new ResultCreditCardPaymentDetailSrv
            {
                PrevSurchargeAndLtInterest = RandomGenerator.LongMaker.Get(),
                OldFee = RandomGenerator.LongMaker.Get(),
                OldInterest = RandomGenerator.LongMaker.Get(),
                DueInterest = RandomGenerator.LongMaker.Get(),
                OldCredit = RandomGenerator.LongMaker.Get(),
                CurrentSurchargeAndLateInterest = RandomGenerator.LongMaker.Get(),
                CurrentFee = RandomGenerator.LongMaker.Get(),
                CurrentInterest = RandomGenerator.LongMaker.Get(),
                CurrentCredit = RandomGenerator.LongMaker.Get(),
                InstallmentAfterDueDate = RandomGenerator.LongMaker.Get(),
                InstallmentBeforeDueDate = RandomGenerator.LongMaker.Get(),
                BeforeDueDateInterest = RandomGenerator.LongMaker.Get(),
                MinimumPayment = RandomGenerator.LongMaker.Get(), 
            };
        }
        private static ResultDestUser GetResultDestUser()
        {
            return new ResultDestUser()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.Get(),
                SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                ProfileImage = RandomGenerator.StringMaker.Get(), 
            };
        }
        private static ResultCreator GetResultCreator()
        {
            return new ResultCreator()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.Get(),
                SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                ProfileImage = RandomGenerator.StringMaker.Get(), 
            };
        }
        private static ResultCaller GetResultCaller()
        {
            return new ResultCaller()
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.Get(),
                SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                ProfileImage = RandomGenerator.StringMaker.Get(), 
            };
        }
        private static ResultRateSrv GetResultRateSrv()
        {
            return new ResultRateSrv()
            {
                MyRate = RandomGenerator.LongMaker.Get(),
                Rate = RandomGenerator.LongMaker.Get(),
                RateCount = RandomGenerator.LongMaker.Get(), 
            };
        }
        private static ResultPreSettlements GetResultPreSettlements()
        {
            return new ResultPreSettlements()
            {
                Id = RandomGenerator.LongMaker.Get(),
                PaidInstallmentCount = RandomGenerator.LongMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                InterestAmount = RandomGenerator.LongMaker.Get(),
                CommissionAmount = RandomGenerator.LongMaker.Get(),
                PreSettlementId = RandomGenerator.LongMaker.Get(), 
            };

        }
        private static ResultProductShortSrv GetResultProductShortSrv()
        {
            return new ResultProductShortSrv()
            {
                Business = GetResultBusiness(),
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                AttributeValues = new List<ResultAttributeValue> { GetResultAttributeValue() },
                TemplateCode = RandomGenerator.StringMaker.Get(),
                Currency = GetResultCurrency(), 

            };
        }

        #endregion
    }
}