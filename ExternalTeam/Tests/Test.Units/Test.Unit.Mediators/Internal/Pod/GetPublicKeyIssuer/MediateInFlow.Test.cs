using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Shared;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models.ResultModels;
using Test.Unit.Mediators.Internal.Pod.GetPublicKeyIssuer.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Internal.Pod.GetPublicKeyIssuer
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.In.Pod.GetPublicKey.Issuer.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateInvalidPublicKeyIssuer_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"{IssuerConsts.Response}-{IssuerConsts.GetPublicKeyMediatorName}", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);

            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateSuccessPublicKeyIssuer_ThrowsException()
        {

            var successModel = new GetPublicKeyResponse() { IsSuccess = true }.ToJson();
            DispatcherMessage.SetExtraValue($"{IssuerConsts.Response}-{IssuerConsts.GetPublicKeyMediatorName}", successModel);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.IsPreMediationStep);
        }
        [Fact]
        public async Task MediateInFlow_GenerateUnsuccessPublicKeyIssuer_UnsuccessResult()
        {

            var successModel = new GetPublicKeyResponse() { IsSuccess = false }.ToJson();
            DispatcherMessage.SetExtraValue($"{IssuerConsts.Response}-{IssuerConsts.GetPublicKeyMediatorName}", successModel);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expectedResult = ExpectedResult.Create();
            Assert.False(DispatcherMessage.IsPreMediationStep);
            Assert.False(DispatcherMessage.FlowState);
            Assert.NotNull(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.RsCode, RsCodeResource.OcpNullCustomer.ToSafeInt());
            Assert.Equal(IssuerConsts.JsonContentType, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expectedResult);

        }
    }
}
