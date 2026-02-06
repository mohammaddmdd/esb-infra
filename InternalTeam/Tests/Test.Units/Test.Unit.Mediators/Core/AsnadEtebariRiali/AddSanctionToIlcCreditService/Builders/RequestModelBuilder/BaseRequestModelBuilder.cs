using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Builders.RequestModelBuilder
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
                CreditNumber = RandomGenerator.StringMaker.Get(),
                ApprovalReference = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.GetNumeric(2),
                PreferedRate = RandomGenerator.StringMaker.GetNumeric(2),
                Duration = RandomGenerator.IntegerMaker.Get(),
                SanctionDuration = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}
