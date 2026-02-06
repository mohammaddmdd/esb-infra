using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Builders.TokenModelBuilder
{
    public class ValidTokenModel
    {
        public static ResponseAuthorization ValidModel { get; }
        static ValidTokenModel()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseAuthorization BuildValidModel()
        {
            return new ResponseAuthorization()
            {
                AccessToken = $"Bearer{RandomGenerator.StringMaker.Get()}",
                TokenType = RandomGenerator.StringMaker.Get(),
                ExpirationTime = RandomGenerator.IntegerMaker.Get(0, 86400),
            };
        }
    }
}