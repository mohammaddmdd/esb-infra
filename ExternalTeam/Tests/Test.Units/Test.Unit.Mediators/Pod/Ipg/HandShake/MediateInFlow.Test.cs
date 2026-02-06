using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResultModelBuilder;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.Token.Mock;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.HandShake.Mediator>
    {
        [Theory]
        [MemberData(nameof(DeviceUid.InvalidModel), MemberType = typeof(DeviceUid))]
        public async Task MediateInFlow_GenerateInvalidDeviceUid_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                SetApiOptionEx();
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
        [MemberData(nameof(ClientId.InvalidModel), MemberType = typeof(ClientId))]
        public async Task MediateInFlow_GenerateNullOrWhiteSpaceHasRedisClientId_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptionEx();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions["PodIpgClientId"], DispatcherMessage.EndPointModel.EndPointUri.Substring(1));
        }

        [Theory]
        [MemberData(nameof(ClientId.InvalidModel), MemberType = typeof(ClientId))]
        public async Task MediateInFlow_GenerateNullOrWhiteSpaceNotHasRedisClientId_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptionDgt();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions["Dgt-PodSsoHandShake-ClientId"], DispatcherMessage.EndPointModel.EndPointUri.Substring(1));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptionEx();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessCached(InputTest inputTest)
        {
            IBackendCacheService _cacheService = new MockBackendServiceTokenWithCache();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionDgt();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var expectedResultData = RedisTokenModelBuilder.ValidModel;

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            actual.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
        }

        private void SetApiOptionEx()
        {
            DispatcherMessage.StaticValues["Dgt-PodIpgHandShake-HasRedis"] = "false";
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.ApiOptions["PodIpgClientId"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgClientId"];
        }

        private void SetApiOptionDgt()
        {
            DispatcherMessage.StaticValues.Add("Dgt-PodIpgHandShake-HasRedis", "true");
            DispatcherMessage.ApiOptions["Dgt-PodSsoHandShake-Token"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodSsoHandShake-ClientId"] = RandomGenerator.StringMaker.Get();
        }
    }
}