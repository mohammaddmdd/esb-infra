using Mediator.In.Cms.CardAccountPaymentsList.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                FileNumber = RandomGenerator.LongMaker.Get(),
                FirstResult = RandomGenerator.IntegerMaker.Get(),
                MaxResult = RandomGenerator.IntegerMaker.Get(),
                PaymentDateFrom = RandomGenerator.StringMaker.Get(10),
                PaymentDateTo = RandomGenerator.StringMaker.Get(10),
                TransactionId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}