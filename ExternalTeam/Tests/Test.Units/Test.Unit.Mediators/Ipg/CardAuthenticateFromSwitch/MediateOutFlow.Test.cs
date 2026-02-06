using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch.Builders.ResponseModelBuilder;
using Mediator.Ipg.CardAuthenticateFromSwitch.Models;

namespace Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ipg.CardAuthenticateFromSwitch.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH";
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<FailedResult>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH";
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<SuccessResult>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(1, actual.AppliedPinValidationType);
            Assert.NotNull(actual.SeqNumber);
            Assert.NotNull(actual.TransDate);
            Assert.NotNull(actual.RefrenceNumber);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH"));
        }
    }
}
