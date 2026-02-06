using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }
        public static ResponseTest FailedResponse { get; }
        
        static BaseResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessResponse();
            FailedResponse = BuildFailedResponse();            
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponse.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },FailedResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static ResponseTest BuildSuccessResponse()
        {
            return new ResponseTest
            {
                ErrorMessage = RandomGenerator.StringMaker.Get(),
                Result = "0",
                TransactionID = RandomGenerator.StringMaker.Get()
            };
        }

        public static ResponseTest BuildFailedResponse()
        {
            return new ResponseTest
            {
                ErrorMessage = RandomGenerator.StringMaker.Get(),
                Result = "105"
            };
        }        
    }
}
