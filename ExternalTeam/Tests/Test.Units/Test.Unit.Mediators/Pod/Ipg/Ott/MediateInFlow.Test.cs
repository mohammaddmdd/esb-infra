using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.Ott.Shared;
using Test.Unit.Mediators.Pod.Ipg.Ott.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.Ott
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.Ott.Mediator>
    {

        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.StaticValues[OttConsts.UseTokenFromConfig] = "UseTokenFromConfig";
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            
            DispatcherMessage.StaticValues[OttConsts.PodIpgTokenIssuer] = "1";
            DispatcherMessage.StaticValues[OttConsts.UseTokenFromConfig] = "UseTokenFromConfig";
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.EX.PODIPG.OTT";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains(OttConsts.Token, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(OttConsts.TokenIssuer, DispatcherMessage.RequestHeaders.Keys);
        }
    }
}
