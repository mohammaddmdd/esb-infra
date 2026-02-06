using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.BTM.AsyncRequestReport.Models;

namespace Test.Unit.Mediators.BTM.AsyncRequestReport.Builders.RequestModelBuilder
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
                TransactionId = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AsyncTrackerId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
