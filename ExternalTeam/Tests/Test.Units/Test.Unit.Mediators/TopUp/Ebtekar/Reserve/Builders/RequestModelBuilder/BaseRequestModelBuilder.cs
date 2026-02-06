using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.RequestModelBuilder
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
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ExtSaleID = RandomGenerator.StringMaker.Get(),
                SaleDescription = RandomGenerator.StringMaker.Get(),
                Operator = RandomGenerator.StringMaker.Get(),
                ChargeType = RandomGenerator.StringMaker.Get(),
                CardNo = RandomGenerator.StringMaker.Get(),
                CardType = RandomGenerator.StringMaker.Get(),
                ChannelID = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
