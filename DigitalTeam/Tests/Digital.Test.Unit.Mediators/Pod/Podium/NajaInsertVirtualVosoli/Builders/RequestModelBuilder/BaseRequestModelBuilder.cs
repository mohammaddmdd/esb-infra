using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.RequestModelBuilder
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
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                Amount = RandomGenerator.StringMaker.Get(),
                BankBranchCode = RandomGenerator.StringMaker.Get(),
                BillId = RandomGenerator.StringMaker.Get(),
                ConsistencyCode = RandomGenerator.StringMaker.Get(),
                PaymentDeviceTypeId = RandomGenerator.StringMaker.Get(),
                PaymentId = RandomGenerator.StringMaker.Get(),
                ReceivedDate = RandomGenerator.DateTimeMaker.GetPersianDateTimeWithMinuteAccuracy(),
                PaymentDate = RandomGenerator.DateTimeMaker.GetPersianDateTimeWithMinuteAccuracy(),
            };
        }
    }
}
