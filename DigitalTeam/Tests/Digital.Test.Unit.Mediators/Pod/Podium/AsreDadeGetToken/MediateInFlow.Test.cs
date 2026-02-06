using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Mocks;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.AsreDadeGetToken.Mediator>
    {
        IBackendCacheService _cacheService;
        public MediateInFlow()
        {
            _cacheService = MockService.Initialize();
        }

        private void SetStaticAndApiValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.TotalApiProgressTimeOut] = RandomGenerator.IntegerMaker.Get().ToSafeString();
            DispatcherMessage.StaticValues[ConstVariables.DrivingOffense] = ConstVariables.DrivingOffense;
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.StaticValues["PodDgtTokenIssuer"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.StaticValues[ConstVariables.ScProductId] = ConstVariables.ScProductId;
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticAndApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.UrlEncodeParams.Count == 1);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(CarBillInquiry.InvalidModel), MemberType = typeof(CarBillInquiry))]
        public async Task MediateInFlow_Error_CarBillInquiry(InputTest inputTest)
        {

            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetStaticAndApiValues();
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
        [MemberData(nameof(Builders.RequestModelBuilder.Type.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Type))]
        public async Task MediateInFlow_GenerateInvalidType_ThrowsException(InputTest inputTest)
        {
            try
            {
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
        [MemberData(nameof(Parameter.InvalidModel), MemberType = typeof(Parameter))]
        public async Task MediateInFlow_GenerateInvalidParameter_ThrowsException(InputTest inputTest)
        {
            try
            {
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

        [Fact]
        public async Task MediateInFlow_Success_GetDataFromPod()
        {
            BaseRequestModelBuilder baseReq = new BaseRequestModelBuilder();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticAndApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(baseReq.CacheValidModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.UrlEncodeParams.Count == 1);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Fact]
        public async Task MediateInFlow_GetDataFromCache()
        {

            BaseRequestModelBuilder baseReq = new BaseRequestModelBuilder();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticAndApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(baseReq.CacheValidModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);
            var token = DispatcherMessage.GetExtraValue<string>(ConstVariables.PodDgtAuth);
            var tokenObj = token.JsonDeserialize<ResponseAuthorization>();
            Assert.NotNull(token);
            Assert.NotNull(tokenObj.TokenType);
            Assert.Contains("Bearer", tokenObj.AccessToken);
            Assert.True(tokenObj.ExpirationTime <= 86400);
        }
    }
}