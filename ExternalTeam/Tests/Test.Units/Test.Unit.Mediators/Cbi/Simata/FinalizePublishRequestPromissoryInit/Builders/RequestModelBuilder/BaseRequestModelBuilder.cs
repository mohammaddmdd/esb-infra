using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryInit.Models;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryInit.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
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
            return new InputRequestTest()
            {
                DataToBeDisplayed = RandomGenerator.StringMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get(),
                RequestId = RandomGenerator.StringMaker.GetNumeric(30),
                PaymentId = RandomGenerator.LongMaker.Get(),
                SignedPdf = RandomGenerator.StringMaker.Get()
            };
        }
    }
}