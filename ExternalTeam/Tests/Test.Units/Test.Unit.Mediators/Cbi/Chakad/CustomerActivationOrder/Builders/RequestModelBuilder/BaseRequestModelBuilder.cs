
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Builders.RequestModelBuilder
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
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                CustomerNationalCode = RandomGenerator.LongMaker.Get().ToString(),
                OrganizationNationalCode = RandomGenerator.LongMaker.Get().ToString(),
                RequestType =RandomGenerator.IntegerMaker.Get(1,9),
                SigningStatus = RandomGenerator.IntegerMaker.Get(1, 4),
                SignTokenType = RandomGenerator.IntegerMaker.Get(1, 9),
                SimlessIdentifier =RandomGenerator.StringMaker.Get(100),
                TokenType = RandomGenerator.IntegerMaker.Get(1, 3),
                RequestId = RandomGenerator.StringMaker.GetNumeric(5)
            };
        }

    }
}
