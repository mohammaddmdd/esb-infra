using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                GuaranteeType = RandomGenerator.StringMaker.Get(),
                GuaranteeNN = RandomGenerator.StringMaker.Get(),
                GuaranteeSanaCode = RandomGenerator.StringMaker.Get(),
                GuaranteeCellphone = RandomGenerator.LongMaker.Get(),
                GuaranteeFullName = RandomGenerator.StringMaker.Get(),
                GuaranteeAccountNumber = RandomGenerator.StringMaker.Get(),
                GuaranteeAddress = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                NationalNumber = RandomGenerator.StringMaker.Get(),
                PromissoryId = RandomGenerator.StringMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
