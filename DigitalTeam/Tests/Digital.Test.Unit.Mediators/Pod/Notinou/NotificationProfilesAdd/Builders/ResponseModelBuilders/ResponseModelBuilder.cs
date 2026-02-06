using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> ServiceDownResponseValue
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

        public static TheoryData<InputTest> SuccessNullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel().ToJson()),
                };

                return theoryData;
            }
        }

        public static ResponseTest BuildUnSuccessResponse()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = "0",
                Status = RandomGenerator.IntegerMaker.Get(201, 201),
                TotalCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Content = RandomGenerator.StringMaker.Get(),
            };
        }

        public static ResponseTest BuildUnSuccessThirdPartyResponse()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = "101",
                Status = RandomGenerator.IntegerMaker.Get(201, 201),
                TotalCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Content = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
