using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public Response ValidWithDuplicateCodeModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidWithDuplicateCodeModel = BuildValidWithDuplicateCodeModel();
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

        private static Response BuildValidModel()
        {
            return new Response()
            {
                ErrorCode = "0",
                HasError = false,
                Result = true,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }

        private static Response BuildValidWithDuplicateCodeModel()
        {
            return new Response()
            {
                ErrorCode = "101",
                HasError = true,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }
    }
}
