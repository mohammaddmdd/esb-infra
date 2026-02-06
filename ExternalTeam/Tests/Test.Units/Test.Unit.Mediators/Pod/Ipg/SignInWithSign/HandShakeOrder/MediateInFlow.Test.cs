using FluentAssertions;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeOrder.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeOrder.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeOrder.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.HandShake.Order.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.DeviceUid] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ClientId] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var extraData = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.PODIPG.HANDSHAKE");
            var expected = extraData.JsonDeserialize<OutputRequest>();

            var actual = inputTest.RequestBody.JsonDeserialize<OutputRequest>();
            actual.DeviceUid = DispatcherMessage.ApiOptions[ConstVariables.DeviceUid];
            actual.ClientId = DispatcherMessage.ApiOptions[ConstVariables.ClientId];

            Assert.True(DispatcherMessage.IsPreMediationStep);
            actual.Should().BeEquivalentTo(expected);
        }

        [Theory]
        [MemberData(nameof(ResponseType.InvalidModel), MemberType = typeof(ResponseType))]
        public async Task MediateInFlow_GenerateInvalidResponseType_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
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
        [MemberData(nameof(Identity.InvalidModel), MemberType = typeof(Identity))]
        public async Task MediateInFlow_GenerateInvalidIdentity_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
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
        [MemberData(nameof(IdentityType.InvalidModel), MemberType = typeof(IdentityType))]
        public async Task MediateInFlow_GenerateInvalidIdentityType_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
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
    }
}