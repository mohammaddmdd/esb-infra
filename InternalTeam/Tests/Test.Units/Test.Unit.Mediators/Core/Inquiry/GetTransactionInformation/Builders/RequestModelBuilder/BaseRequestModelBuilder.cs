using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Models;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static InputRequestTest ValidModelWithAsyncTrackerId { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidModelWithAsyncTrackerId = BuildValidModelWithAsyncTrackerId();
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

        public static InputTest SuccessModelWithAsyncTrackerId
        {
            get
            {
                return InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModelWithAsyncTrackerId.ToJson());
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                TransactionId = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")
            };
        }

        private static InputRequestTest BuildValidModelWithAsyncTrackerId()
        {
            return new InputRequestTest
            {
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AsyncTrackerId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
