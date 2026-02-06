using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Public.Adonis.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static string ValidModel { get; }

        public static string FailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
            FailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.SuccessResult.ToSafeInt()},ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.UnknownError.ToSafeInt()},FailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static string BuildSuccessModel()
        {
            return  "{\"StatusCode\":200,\"Message\":\" " + RandomGenerator.StringMaker.Get() + " \",\"Description\":\""+ RandomGenerator.StringMaker.Get() + "\"}" ;            
        }

        private static string BuildFailedModel()
        {
            return "{\"StatusCode\":400,\"Message\":\" " + RandomGenerator.StringMaker.Get() + " \",\"Description\":\"" + RandomGenerator.StringMaker.Get() + "\"}";
        }
    }
}
