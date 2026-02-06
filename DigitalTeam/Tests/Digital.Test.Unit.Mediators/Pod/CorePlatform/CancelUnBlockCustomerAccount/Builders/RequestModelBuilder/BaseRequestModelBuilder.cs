using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Builders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Iban = "IR" + RandomGenerator.IntegerMaker.Get(900000000, 999999999),
                TransactionId = RandomGenerator.GenerateTransactionIdThreeParts("5163"),
                BlockId = RandomGenerator.StringMaker.Get(),
                BlockLetterNumber = RandomGenerator.StringMaker.Get(),
                Organization = RandomGenerator.IntegerMaker.Get(),

            };
        }
    }
}
