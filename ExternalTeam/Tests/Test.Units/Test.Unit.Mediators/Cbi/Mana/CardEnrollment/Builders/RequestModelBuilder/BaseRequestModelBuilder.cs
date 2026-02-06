using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel;

        static BaseRequestModelBuilder()
        {
            ValidModel = ValidModelBuilder();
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

        private static InputRequestTest ValidModelBuilder()
        {
            return new InputRequestTest()
            {
                Trace = RandomGenerator.StringMaker.GetNumeric(8),
                Pan = RandomGenerator.StringMaker.GetNumeric(16),
                FirstName = RandomGenerator.StringMaker.Get(5),
                LastName = RandomGenerator.StringMaker.Get(10),
                PersonType = RandomGenerator.IntegerMaker.Get(0,2),
                Code = RandomGenerator.StringMaker.GetNumeric(10),
                MobileNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Iban = RandomGenerator.StringMaker.Get(26),
                Accounts = RandomGenerator.StringMaker.Get(20),
            };
        }
    }
}
