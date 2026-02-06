using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Builders.RequestModelBuilder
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
                Amount = RandomGenerator.LongMaker.Get(),
                CardNo = RandomGenerator.StringMaker.GetNumeric(16),
                CardType = RandomGenerator.StringMaker.GetNumeric(1),
                ChannelID = RandomGenerator.StringMaker.GetNumeric(10),
                ExtSaleID = RandomGenerator.StringMaker.GetNumeric(10),
                Operator = RandomGenerator.StringMaker.Get(3),
                PackType = RandomGenerator.StringMaker.GetNumeric(1),
                PhoneNumber = RandomGenerator.StringMaker.GetNumeric(10),
                SaleDescription = RandomGenerator.StringMaker.Get(20),
            };
        }
    }
}
