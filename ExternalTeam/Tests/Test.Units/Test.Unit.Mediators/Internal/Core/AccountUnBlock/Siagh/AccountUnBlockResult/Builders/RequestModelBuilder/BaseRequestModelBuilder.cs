using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockResult.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.SiaghSoap.AccountUnBlockResult.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static Result ValidModel { get; }
        public static Result FailedModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            FailedModel = BuildFailedModel();
        }
        public static TheoryData<InputTest> SuccessfulModel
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
        public static TheoryData<InputTest> UnSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },FailedModel.ToJson())
                };

                return theoryData;
            }
        }
        private static Result BuildValidModel()
        {
            return new Result()
            {
                RsCode = 1,
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static Result BuildFailedModel()
        {
            return new Result()
            {
                RsCode = 1128,
                IsSuccess = false,
                Message ="شماره شبا معتبر نمیباشد.",
            };
        }
    }
}