using Mediator.Ex.Pod.AddUser.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.AddUser.Builders.ResponseModelBuilder
{
    public abstract  class BaseResponseModelBuilder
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
                AccessToken = RandomGenerator.StringMaker.Get(),
                DeviceUid = RandomGenerator.StringMaker.Get(),
                ExpiresIn = RandomGenerator.IntegerMaker.Get(),
                IdToken = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                TokenType = RandomGenerator.StringMaker.Get()               
            };
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Error = RandomGenerator.StringMaker.Get(),
                ErrorDescription = Faker.Lorem.Sentence()
            };
        }
    }
}