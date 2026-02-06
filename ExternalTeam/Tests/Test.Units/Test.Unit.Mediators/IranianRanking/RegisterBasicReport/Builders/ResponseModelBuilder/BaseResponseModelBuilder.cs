using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models;

namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static ResponseTest UnsuccessResponse { get; }
        public static ResponseTest UnsuccessListResponse { get; }
        public static ResponseTest UnsuccessEmptyErrorResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessResponse = FailedBuilder();
            UnsuccessListResponse = FailedListBuilder();
            UnsuccessEmptyErrorResponse = FailedEmptyErrorBuilder();
        }

        private static ResponseTest FailedEmptyErrorBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.LongMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(300, 500),
                MessageList = null
            };
        }

        private static ResponseTest FailedBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.LongMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(300, 500),
                MessageList = RandomGenerator.ListMaker.GetString(1)
            };
        }

        private static ResponseTest FailedListBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.LongMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(300, 500),
                MessageList = RandomGenerator.ListMaker.GetString(3),
            };
        }

        private static ResponseTest SuccessResult()
        {
            return new ResponseTest()
            {
                Data = new Models.SubModels.DataResponseTest { RequestTrackingToken = RandomGenerator.StringMaker.Get() },
                Total = RandomGenerator.LongMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(200, 202),
            };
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

        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessListModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessListResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnsuccessEmptyErrorModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessEmptyErrorResponse.ToJson())
                };

                return theoryData;
            }
        }


    }
}
