using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; set; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                AccessToken = RandomGenerator.StringMaker.Get(),
                ActionUrl = RandomGenerator.StringMaker.Get(),
                DeviceUid = RandomGenerator.StringMaker.Get(),
                ExpiresIn = RandomGenerator.StringMaker.Get(),
                IdToken = RandomGenerator.StringMaker.Get(),
                RefreshToken = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                TokenType = RandomGenerator.StringMaker.Get(),
                Code = RandomGenerator.StringMaker.Get()
            };
        }
    }
}