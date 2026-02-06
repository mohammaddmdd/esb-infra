using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }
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
        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                Amount = RandomGenerator.IntegerMaker.Get().ToString(),
                BankCode = RandomGenerator.IntegerMaker.Get(),
                ContractNumber = RandomGenerator.IntegerMaker.Get().ToString(),
                SourceDepositNumber = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
