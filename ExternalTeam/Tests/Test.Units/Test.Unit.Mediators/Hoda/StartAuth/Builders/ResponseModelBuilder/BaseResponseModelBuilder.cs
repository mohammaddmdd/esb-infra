using Mediator.Ex.Hoda.StartAuth.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Hoda.StartAuth.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static HodaResponse ValidSuccessModel { get; }
        public static HodaResponse ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessModel.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static HodaResponse BuildSuccessModel()
        {
            return new HodaResponse()
            {
                Status = "OK",
                Payload = new Payload()
                {
                    RefID = "8183abb8-0f9f-450d-90b0-a3616b681cb0",
                    SpReqId = "1234567"
                }
            };
        }

        private static HodaResponse BuildFailedModel()
        {
            return new HodaResponse()
            {
                Status = "NOT_FOUND",
                Error = "Not found any service provider with received data!"
            };
        }
    }
}
