using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidOttValue
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , null),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , string.Empty),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , " "),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , RandomGenerator.StringMaker.Get(5))
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                InvoiceId = RandomGenerator.StringMaker.GetNumeric(10),
                DelegatorIds = RandomGenerator.ListMaker.GetString(1),
                DelegationHashes = RandomGenerator.ListMaker.GetString(1),
                ForceDelegation = RandomGenerator.BoolMaker.Get(),
                Token = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
