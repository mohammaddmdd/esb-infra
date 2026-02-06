using Mediator.Ex.Pod.PodPublicEntity.Models;

namespace Test.Unit.Mediators.Pod.Tilin.Builders.RequestedModelBuilder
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
                Hash = "I2OBQS4EZ5YMVUAJ",
                Expiration = "2021-10-15",
                Password = "1234",
                UniqueLink = false
            };
        }
    }
}
