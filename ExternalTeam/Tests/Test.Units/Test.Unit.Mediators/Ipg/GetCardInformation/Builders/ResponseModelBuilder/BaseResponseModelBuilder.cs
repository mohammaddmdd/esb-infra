using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Ipg.GetCardInformation.Models;

namespace Test.Unit.Mediators.Ipg.GetCardInformation.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }
        public static ResponseTest ValidFailedModel { get; }
        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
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
        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }
        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest()
            {
                IsSuccess = RandomGenerator.BoolMaker.Get(),
                RsCode = RandomGenerator.IntegerMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = RandomGenerator.StringMaker.Get(),
                RefNumber = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.StringMaker.GetNumeric(5),
                TransDate = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.Get()
            };
        }
        private static ResponseTest BuildFailedModel()
        {
            return new ResponseTest()
            {
                IsSuccess = RandomGenerator.BoolMaker.Get(),
                RsCode = RandomGenerator.IntegerMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = RandomGenerator.StringMaker.Get(),
                RefNumber = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.StringMaker.GetNumeric(5),
                TransDate = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
