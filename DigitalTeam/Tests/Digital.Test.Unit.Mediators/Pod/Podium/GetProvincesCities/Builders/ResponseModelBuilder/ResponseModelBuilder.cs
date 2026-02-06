using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        private static Response BuildFailedModel()
        {
            return new Response
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = true,
                Result = null,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
            };
        }

        private static Response BuildInvalidEmptyResponseResultModel()
        {
            return new Response
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = false,
                Result = new List<ResponseResult>(),
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
            };
        }

        private static Response BuildInvalidObjectResponseResultModel()
        {
            return new Response
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = false,
                Result = new List<ResponseResult>
                {
                    new ResponseResult()
                    {
                        Id = null,
                        Name = null,
                        StateId = null,
                        StateName = null
                    }
                },
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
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
        public static TheoryData<InputTest> InvalidResponseResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidEmptyResponseResultModel().ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildInvalidObjectResponseResultModel().ToJson()),
                };

                return theoryData;
            }
        }
    }
}
