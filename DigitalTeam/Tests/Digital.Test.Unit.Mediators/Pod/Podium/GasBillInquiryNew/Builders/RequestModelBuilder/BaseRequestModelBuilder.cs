using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.RequestModelBuilder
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
                Key = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
