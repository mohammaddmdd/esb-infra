using Mediator.Ex.Pod.EventsFire.Models;
using System;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.EventsFire.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }
        public static Response ValidFailedModel { get; }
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
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,                
                TotalCount = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(),
                Price = RandomGenerator.DecimalMaker.Get(),
            };
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                ErrorCode="192",
                ErrorDescription = Faker.Lorem.Sentence(),
                Price= RandomGenerator.DecimalMaker.Get(),
                Status=RandomGenerator.IntegerMaker.Get(),
                TotalCount= RandomGenerator.IntegerMaker.Get(),                
            };
        }
    }
}
