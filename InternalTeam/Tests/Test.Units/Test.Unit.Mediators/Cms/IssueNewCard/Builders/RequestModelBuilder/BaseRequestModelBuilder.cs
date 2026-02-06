using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cms.IssueNewCard.Models;

namespace Test.Unit.Mediators.Cms.IssueNewCard.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTestModel ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequestTestModel BuildValidModel()
        {
            return new InputRequestTestModel()
            {
                CustomerNumber = RandomGenerator.StringMaker.GetNumeric(10),
                CustomerType = CustomerEnumType.True,
                FeePayType = FeePayEnumType.NoCharge,
                DepositNumber = RandomGenerator.StringMaker.Get(),
                FileDescription = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                ExpireDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ApplyFeeDiscount =true,
            };
        }
    }
}
