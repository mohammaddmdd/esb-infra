using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder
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
            return new InputRequest
            {
                Bank = RandomGenerator.StringMaker.GetNumeric(2),
                BillId = "1234567891111",
                Branch = RandomGenerator.StringMaker.GetNumeric(6),
                RefCode = RandomGenerator.StringMaker.GetNumeric(6),
                ChannelType = "14",
                PaymentId = RandomGenerator.StringMaker.GetNumeric(13),
                PayDate = RandomGenerator.StringMaker.GetNumeric(6),
                SendDate = RandomGenerator.StringMaker.GetNumeric(6)
            };
        }
    }
}