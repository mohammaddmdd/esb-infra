using FluentAssertions;
using Mediator.Ex.PodIpg.HandShake.Models;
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
        [MemberData(nameof(DeviceName.InvalidModel), MemberType = typeof(DeviceName))]
        public async Task MediateInFlow_GenerateInvalidDeviceName_ThrowsException(InputTest inputTest)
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
        public async Task MediateInFlow_GenerateInvalidClientId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                SetApiOptionDgt();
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
        [MemberData(nameof(ResponseType.InvalidModel), MemberType = typeof(ResponseType))]
        public async Task MediateInFlow_GenerateInvalidResponseType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                SetApiOptionDgt();
                DispatcherMessage.MediatorNamespaces.Add(RandomGenerator.StringMaker.Get(5));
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
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                SetApiOptionDgt();
                DispatcherMessage.MediatorNamespaces.Add(RandomGenerator.StringMaker.Get(5));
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
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                SetApiOptionDgt();
                DispatcherMessage.MediatorNamespaces.Add(RandomGenerator.StringMaker.Get(5));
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
        [MemberData(nameof(ReNew.InvalidModel), MemberType = typeof(ReNew))]
        public async Task MediateInFlow_GenerateInvalidReNew_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(KeyFormat.InvalidModel), MemberType = typeof(KeyFormat))]
        public async Task MediateInFlow_GenerateInvalidKeyFormat_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Code.InvalidModel), MemberType = typeof(Code))]
        public async Task MediateInFlow_GenerateInvalidDeviceAppVersion_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(DeviceOsVersion.InvalidModel), MemberType = typeof(DeviceOsVersion))]
        public async Task MediateInFlow_GenerateInvalidDeviceOsVersion_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(ReleaseVersion.InvalidModel), MemberType = typeof(ReleaseVersion))]
        public async Task MediateInFlow_GenerateInvalidReleaseVersion_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelDgtPure), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessDgtPureUnCached(InputTest inputTest)
        {
            IBackendCacheService _cacheService = MockBackendServiceTokenWithoutCache.Initialize();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionDgt();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelDgtInPure), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessDgtInPureUnChashed(InputTest inputTest)
        {
            IBackendCacheService _cacheService = MockBackendServiceTokenWithoutCache.Initialize();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionDgt();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.MediatorNamespaces.Add(RandomGenerator.StringMaker.Get(5));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelDgtPure), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessDgtPureCached(InputTest inputTest)
        {
            IBackendCacheService _cacheService = MockBackendServiceTokenWithCache.Initialize();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionDgt();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = RedisTokenModelBuilder.ValidModel;

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            actual.Should().BeEquivalentTo(expectedResultData.Response);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelDgtInPure), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessDgtInPureChashed(InputTest inputTest)
        {
            IBackendCacheService _cacheService = MockBackendServiceTokenWithCache.Initialize();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionDgt();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.MediatorNamespaces.Add(RandomGenerator.StringMaker.Get(5));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = RedisTokenModelBuilder.ValidModel;

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            actual.Should().BeEquivalentTo(expectedResultData.Response);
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
            DispatcherMessage.StaticValues["Dgt-PodIpgHandShake-HasRedis"] = "true";
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.ApiOptions["PodIpgClientId"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgClientId"];
            DispatcherMessage.ApiOptions["Dgt-PodIpgHandShake-DeviceUid"] = RandomGenerator.StringMaker.Get();
        }
    }
}
