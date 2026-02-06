using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }
        public static Response ValidDuplicatedModel { get; }

        static BaseResponseModelBuilder()
        {
            var ValidResultModel = BuildValidResult();
            ValidModel = BuildValidModel(ValidResultModel);
            ValidDuplicatedModel = BuildValidDuplicatedModel(ValidResultModel);

        }

        public static Response BuildValidModel(ResponseResult responseResult)
        {
            return new Response()
            {
                Code = "200",
                Error = false,
                DeveloperMessage = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Result = responseResult
            };
        }

        private static Response BuildValidDuplicatedModel(ResponseResult responseResult)
        {
            return new Response()
            {
                Code = "121",
                Error = false,
                DeveloperMessage = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Result = responseResult
            };

        }

        public static TheoryData<InputTest> InvalidResponseValue
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , null),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , string.Empty),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , "  "),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , "{'title':'test'}")
                };

                return theoryData;
            }
        }
        public static ResponseResult BuildValidResult()
        {
            return new ResponseResult()
            {
                CreateTime = RandomGenerator.LongMaker.Get(),
                ExpireTime = RandomGenerator.LongMaker.Get(),
                Hash = RandomGenerator.StringMaker.Get(),
                HashGeneratedMethod = RandomGenerator.StringMaker.Get(),
                HashText = RandomGenerator.StringMaker.Get(),
                IsDeleted = RandomGenerator.BoolMaker.Get(),
                IsUrl = RandomGenerator.BoolMaker.Get(),
                ShortenObjectKind = RandomGenerator.StringMaker.Get(),
                Tags = RandomGenerator.StringMaker.Get(),
                UrlOrContent = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.LongMaker.Get(),
                VisitCount = RandomGenerator.LongMaker.Get(),
            };
        }
        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                Code = "200",
                Error = false,
                Message = null,
                DeveloperMessage = null,
                Result = new ResponseResult
                {
                    UrlOrContent = null,
                    Hash = null,
                    HashText = null,
                    ExpireTime = null,
                    CreateTime = null,
                    UserId = null,
                    VisitCount = null,
                    IsDeleted = null,
                    Tags = null,
                    HashGeneratedMethod = null,
                    ShortenObjectKind = null,
                    IsUrl = null
                },
            };
        }
    }
}