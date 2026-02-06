using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.RequestModelBuilder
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
                UrlOrContent = RandomGenerator.StringMaker.Get(),
                Hash = RandomGenerator.StringMaker.Get(),
                Expire = RandomGenerator.LongMaker.Get(),
                ShortenObjectKind = RandomGenerator.StringMaker.Get(),
                Tags = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
