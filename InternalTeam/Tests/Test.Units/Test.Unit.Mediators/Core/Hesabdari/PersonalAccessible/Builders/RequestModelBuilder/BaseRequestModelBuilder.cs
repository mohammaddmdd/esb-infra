using Mediator.In.Core.PersonalAccessible.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.RequestModelBuilder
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
                PersonnelCode = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
