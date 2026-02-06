using Mediator.Edgham.ChangeGhavaminPin1Card.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Edgham.Ghavamin.Card.ChangeGhavaminPin1Card.Builders.RequestModelBuilder
{
    public abstract class BaseModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                NewPin = ValidTestData.GhavaminNewPin1,
                OldPin = ValidTestData.GhavaminOldPin1
            };
        }
    }
}
