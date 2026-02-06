using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Mediator.Ipg.CardAuthenticateFromSwitch;
using Test.Unit.Mediators.Ipg.SSO.CardAuthenticateFromSwitchResult.Builders.RequestedModelBuilder;
using Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models;

namespace Test.Unit.Mediators.Ipg.SSO.CardAuthenticateFromSwitchResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.InvalidModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidModel_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.FailedModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateFailedModel_IncorrectCardNumberCode(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            Assert.Equal(RsCodeResource.IncorrectCardNumber.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateSuccessModel_SuccessResultCode(InputTest inputTest)
        {
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT";

            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<AuthenticateResult>(DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT"));
            Assert.NotEmpty(actual.RefrenceNumber);
            Assert.NotEmpty(actual.TransDate);
            Assert.NotEmpty(actual.SeqNumber);
            Assert.Equal(1, actual.AppliedPinValidationType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("CardHolderAuthReq"));
        }
    }
}

