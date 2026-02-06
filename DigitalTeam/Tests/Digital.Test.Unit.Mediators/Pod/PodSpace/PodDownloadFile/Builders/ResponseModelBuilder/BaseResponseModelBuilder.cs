using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.PodDownloadFile.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static Response InValidResponseModel { get; }

        static BaseResponseModelBuilder()
        {
            InValidResponseModel = BuildValidUnSuccessResponse();
        }

        private static Response BuildValidUnSuccessResponse()
        {
            return new Response()
            {
                Error = RandomGenerator.StringMaker.GetNumeric(5),
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                Reference = RandomGenerator.StringMaker.GetNumeric(5),
                Status = RandomGenerator.IntegerMaker.Get()
            };
        }

        public static Response BuildUnSuccessDuplicatedResponse()
        {
            return new Response()
            {
                Error = "403",
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                Reference = RandomGenerator.StringMaker.GetNumeric(5),
                Status = RandomGenerator.IntegerMaker.Get()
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
    }
}
