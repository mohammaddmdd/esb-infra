using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Shareds;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                AmountCalculated = RandomGenerator.DecimalMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                DepositLoanName = RandomGenerator.StringMaker.Get(),
                DepositLoanType = RandomGenerator.DecimalMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                FileNumber = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat),
                LoanRate = RandomGenerator.DecimalMaker.Get(),
                LoanTypeCode = RandomGenerator.DecimalMaker.Get(),
                Location = RandomGenerator.StringMaker.Get(),
                MaxLoanAmount = RandomGenerator.DecimalMaker.Get(),
                ReturnTerm = RandomGenerator.DecimalMaker.Get(),
                Score = RandomGenerator.DecimalMaker.Get(),
                WaitingTerm = RandomGenerator.DecimalMaker.Get()
            };
        }
    }
}