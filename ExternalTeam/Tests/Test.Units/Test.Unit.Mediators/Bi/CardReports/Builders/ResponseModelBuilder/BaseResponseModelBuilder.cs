using Xunit;
using System;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Bi.CardReports.Models.Responses;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Bi.CardReports.Shared;

namespace Test.Unit.Mediators.Bi.CardReports.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static CardToCardResponse ValidSuccessModel { get; }
        public static CardToCardResponse ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            //ValidSuccessModel = BuildSuccessModel();
            ValidSuccessModel = BuildCardToCardSuccess();

        }

        public static TheoryData<InputTest> CardToCardSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildCardToCardSuccess().ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> CardToAccountSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildCardToAccountSuccess().ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> DirectChargeSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildDirectChargeSuccessModel().ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> ChargeSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildChargeSuccessModel().ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> BillPaymentSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },BuildBillPaymentSuccessModel().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        #region PRIVATE METHODS
        private static CardToCardResponse BuildCardToCardSuccess()
        {
            return new CardToCardResponse
            {
                CardToCards = new CardToCardData[1]
                {
                    new CardToCardData()
                    {
                         Amount =  RandomGenerator.IntegerMaker.Get(10000, 99999).ToString(),
                         IsSuccessName = CardReportConsts.Success,
                         ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(11),
                         SequenceNumber = RandomGenerator.StringMaker.GetNumeric(4),
                         TransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                         TransactionTypeName = RandomGenerator.StringMaker.Get(),
                         DestinationCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                         DestinationCardNumberHoldername = Faker.Name.FullName(),
                         SourceCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                         TerminalTypeName = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        private static CardToAccountResponse BuildCardToAccountSuccess()
        {
            return new CardToAccountResponse
            {
                CardToAccounts = new CardToAccountData[1]
                {
                    new CardToAccountData
                    {
                        Amount = RandomGenerator.IntegerMaker.Get(10000, 99999).ToString(),
                        IsSuccessName = CardReportConsts.Success,
                        ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        SequenceNumber = RandomGenerator.StringMaker.GetNumeric(4),
                        TransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                        TransactionTypeName = RandomGenerator.StringMaker.Get(),
                        DestinationAccountNumber = RandomGenerator.StringMaker.GetNumeric(10),
                        DestinationAccountNumberHoldername = Faker.Name.FullName(),
                        SourceCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        TerminalTypeName = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        private static DirectChargeResponse BuildDirectChargeSuccessModel()
        {
            return new DirectChargeResponse
            {
                DirectCharges = new DirectChargeData[1]
                {
                    new DirectChargeData
                    {
                        Amount = RandomGenerator.IntegerMaker.Get(10000, 99999).ToString(),
                        IsSuccessName = CardReportConsts.Success,
                        ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        SequenceNumber = RandomGenerator.StringMaker.GetNumeric(4),
                        TransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                        TransactionTypeName = RandomGenerator.StringMaker.Get(),
                        BillOrganizationCode = RandomGenerator.StringMaker.GetNumeric(4),
                        BillOrganizationName = Faker.Company.Name(),
                        CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        MobileNumber = Faker.Phone.Number(),
                        TerminalTypeName = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
        private static ChargeResponse BuildChargeSuccessModel()
        {
            return new ChargeResponse
            {
                Charges = new ChargeData[1]
                {
                    new ChargeData
                    {
                        Amount = RandomGenerator.IntegerMaker.Get(10000, 99999).ToString(),
                        IsSuccessName = CardReportConsts.Success,
                        ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        SequenceNumber = RandomGenerator.StringMaker.GetNumeric(4),
                        TransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                        TransactionTypeName = RandomGenerator.StringMaker.Get(),
                        BillOrganizationCode = RandomGenerator.StringMaker.GetNumeric(4),
                        BillOrganizationName = Faker.Company.Name(),
                        CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        Charge = RandomGenerator.LongMaker.Get().ToString(),
                        TerminalTypeName = RandomGenerator.StringMaker.Get(),
                        MobileNumber= Faker.Phone.Number(),
                    }
                }
            };
        }
        private static BillPaymentResponse BuildBillPaymentSuccessModel()
        {
            return new BillPaymentResponse
            {
                BillPayments = new BillPaymentData[1]
                {
                    new BillPaymentData
                    {
                        Amount = RandomGenerator.IntegerMaker.Get(10000, 99999).ToString(),
                        IsSuccessName = CardReportConsts.Success,
                        ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        SequenceNumber = RandomGenerator.StringMaker.GetNumeric(4),
                        TransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                        TransactionTypeName = RandomGenerator.StringMaker.Get(),
                        BillOrganizationCode = RandomGenerator.StringMaker.GetNumeric(4),
                        BillOrganizationName = Faker.Company.Name(),
                        CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        BillId = RandomGenerator.StringMaker.GetNumeric(13),
                        BillPaymentId = RandomGenerator.StringMaker.GetNumeric(9),
                        TerminalTypeName = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
        #endregion
    }
}
