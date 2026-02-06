using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get;}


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
                Trace = RandomGenerator.StringMaker.GetNumeric(8),
                PersonType = RandomGenerator.IntegerMaker.Get(0,9),
                Code = RandomGenerator.StringMaker.GetNumeric(15),
            };
        }

    }

    
}
