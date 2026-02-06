using Xunit;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models;

namespace Test.Unit.Mediators.Internal.Pod.GetPublicKeyIssuer.Builders.RequestModelBuilder
{
    public class GetPublicKey
    {
        public static TheoryData<GetPublicKeyResponse> PodValidModel
        {
            get
            {
                var theoryData = new TheoryData<GetPublicKeyResponse>()
                {
                   new GetPublicKeyResponse
                   {
                       IsSuccess=Faker.Enum.Random<bool>(),
                   }
                };
                return theoryData;
            }
        }
    }
}