using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                ClientInfo = RandomGenerator.StringMaker.GetNumeric(5),
                OwnerNN = RandomGenerator.StringMaker.GetNumeric(10),
                OwnerSanaCode = RandomGenerator.StringMaker.GetNumeric(4),
                PromissoryId = RandomGenerator.StringMaker.GetNumeric(16),
                SettlementAmount = RandomGenerator.LongMaker.Get(100000, 900000)
            };
        }
    }
}
