using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: ValidModel.ToJson(),
                        extraData: null);
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                CustomerNumber = RandomGenerator.IntegerMaker.Get(),
                SanctionDuration = RandomGenerator.IntegerMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                SpecialSanctionNumber = RandomGenerator.StringMaker.GetNumeric(10),
                InstallmentPeriod = RandomGenerator.IntegerMaker.Get(),
                InstallmentCount = RandomGenerator.IntegerMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                ResourceCode = RandomGenerator.StringMaker.GetNumeric(2),
                DontNeedInquiryNumber = RandomGenerator.BoolMaker.Get(),
                IsProgressive = RandomGenerator.BoolMaker.Get(),
                ApprovalReference = RandomGenerator.StringMaker.GetNumeric(10),
                Guarantor = RandomGenerator.ListMaker.GetInt(),
                PeriodIncomeAmount = RandomGenerator.ListMaker.GetString(),
                AssuranceSerial = RandomGenerator.ListMaker.GetString(),
                AssuranceUsedCost = RandomGenerator.ListMaker.GetLong(),
                GuaranteePercent = RandomGenerator.ListMaker.GetInt(),
                Duration = RandomGenerator.IntegerMaker.Get(),
                GrantAmount = RandomGenerator.IntegerMaker.Get(),
                ConsumptionPlaceCode = RandomGenerator.IntegerMaker.Get(),
                RuleDepositNumber = RandomGenerator.StringMaker.Get(),
                BreakPeriod = RandomGenerator.IntegerMaker.Get(),
                ReasonTypeCode = RandomGenerator.StringMaker.GetNumeric(10),
                CurrencySwiftCode = "IRR",
                AccountNumber = RandomGenerator.StringMaker.Get(),
                ManualId = "1000-1000",
                IsicSubEconomicalSection = RandomGenerator.StringMaker.Get(),
                GrantConditionTitle = RandomGenerator.StringMaker.Get(),
                IsicEconomicalSection = RandomGenerator.StringMaker.GetNumeric(10),
                PreferedRate = RandomGenerator.IntegerMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                UseType = RandomGenerator.IntegerMaker.Get(),
                LoanTypeCode = RandomGenerator.StringMaker.GetNumeric(10),
                EconomicalSectionCode = RandomGenerator.StringMaker.GetNumeric(10),
                GrantDepositNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Rate = RandomGenerator.StringMaker.GetNumeric(10),
                BonusRate = RandomGenerator.StringMaker.GetNumeric(10),
                EndDepositDate = RandomGenerator.StringMaker.Get(),
                StartDepositDate = RandomGenerator.StringMaker.Get(),
                LoanFileDayDuration = RandomGenerator.StringMaker.GetNumeric(10),
                InsureBankTopic = RandomGenerator.StringMaker.Get(),
                AssuranceTypeDescription = RandomGenerator.StringMaker.Get(),
                InsureCompanyTopic = RandomGenerator.StringMaker.Get(),
                InsureCompanyShare = RandomGenerator.StringMaker.GetNumeric(10),
                Location = RandomGenerator.StringMaker.Get(),
                InsureBankShare = RandomGenerator.StringMaker.GetNumeric(10),
                AssuranceTypeCode = RandomGenerator.StringMaker.GetNumeric(10),
                AssuranceTypePercent = RandomGenerator.StringMaker.Get(),

            };
        }
    }
}
