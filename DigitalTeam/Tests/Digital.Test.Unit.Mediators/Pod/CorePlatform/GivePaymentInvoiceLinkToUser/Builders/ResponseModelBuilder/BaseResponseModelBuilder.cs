using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidSuccessModel { get; }
        public static Response ValidFailedModel { get; }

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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.IntegerMaker.Get(0, 0).ToSafeString(),
                HasError = false,
                Message = RandomGenerator.StringMaker.Get(),
                MessageId = RandomGenerator.LongMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = true,
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.Get(),
                HasError = true,
                Message = RandomGenerator.StringMaker.Get(),
                MessageId = RandomGenerator.LongMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = false,
            };
        }

        public static Response BuildBaseNullValidModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = null,
                HasError = false,
                Message = null,
                MessageId = null,
                Ott = null,
                ReferenceNumber = null,
                Result = null,
            };
        }

        public static Response BuildFailedThirdPartyModel()
        {
            var response = BuildFailedModel();
            response.ErrorCode = "101";
            return response;
        }

        public static Response BuildFailedDuplicatedModel()
        {
            var response = BuildFailedModel();
            response.ErrorCode = "255";
            return response;
        }

    }
}
