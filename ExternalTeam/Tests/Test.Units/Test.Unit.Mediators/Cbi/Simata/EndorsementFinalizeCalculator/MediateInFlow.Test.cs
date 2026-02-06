using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Mediator.Ex.Safteh.EndorsementFinalize.Calculator.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Builders.RequestModelBuilder;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.EndorsementFinalize.Calculator.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateFailedSsoResult_ThrowException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.SSO.BANKSIGN", BaseRequestModelBuilder.ValidSsoFailedModel.ToJson());
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidSaftehModel.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(4202, actual.RsCode);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateNullSsoResult_ThrowException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.SSO.BANKSIGN", null);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidSaftehModel.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.InvalidServerResponse, actual.RsCode.ToString());
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateValidModel_CreateValidExtra()
        {
            var successSso = BaseRequestModelBuilder.ValidSsoSuccessModel;
            var successSafteh = BaseRequestModelBuilder.ValidSaftehModel;
            DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.SSO.BANKSIGN", successSso.ToJson());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(successSafteh.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var outputRequestExpected = OutputRequestTest.Set(successSso, successSafteh);
            var outputRequestActual = DispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.EX.SAFTEH.ENDORSEMENTFINALIZE").JsonDeserialize<OutputRequest>();
            var result = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.Empty(result);
        }
    }
}
