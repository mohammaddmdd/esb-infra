using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Options;
using Digital.Test.Unit.Mediators.Pod.Ipg.GetRedirectUri.Builders.RequestModelBuilder;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GetRedirectUri
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.GetBusinessCallBackUris.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success_WithInput()
        {
            var strRequest= @"";
            var createdInputRequest = BaseRequestModelBuilder.ValidModel;
            if (string.IsNullOrEmpty(strRequest))
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(createdInputRequest.ToJson());
            }

            else
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(strRequest);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiAndStaticDatasOkMaxSize();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "id"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "active"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "businessId"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "offset"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "size"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "uri"));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.SingleOrDefault(e => e.Key == "id").Value, createdInputRequest.Id);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.SingleOrDefault(e => e.Key == "businessId").Value, createdInputRequest.BusinessId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.SingleOrDefault(e => e.Key == "offset").Value, createdInputRequest.Offset);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.SingleOrDefault(e => e.Key == "size").Value, createdInputRequest.Size);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.SingleOrDefault(e => e.Key == "uri").Value, createdInputRequest.Uri);

            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiAndStaticDatasOkMaxSize();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "id"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "active"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "businessId"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "offset"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "size"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "uri"));

            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_UnSuccessRequest_Size(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiAndStaticDatasNotOkMaxSize();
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
        public async Task MediateInFlow_With_HasCheckOnMaxSize_OKSize_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiAndStaticDatasOkMaxSize();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "id"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "active"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "businessId"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "offset"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "size"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "uri"));
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);

        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_With_Has_NO_CheckOnMaxSize_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiAndStaticDatasHasNotCheckOnMaxSize();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "id"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "active"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "businessId"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "offset"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "size"));
            Assert.True(DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key == "uri"));
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);

        }

        [Theory]
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_FailedRequest_Size(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiAndStaticDatasOkMaxSize();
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
        [MemberData(nameof(Offset.InvalidModel), MemberType = typeof(Offset))]
        public async Task MediateInFlow_UnSuccessRequest_Offset(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiAndStaticDatasNotOkMaxSize();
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

        private void SetApiAndStaticDatasNotOkMaxSize()
        {
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.StaticValues["MaxSize"] = RandomGenerator.IntegerMaker.Get(50, 50).ToSafeString();
            DispatcherMessage.StaticValues["HasCheckOnMaxSize"] = "true";
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = RandomGenerator.IntegerMaker.Get(1, 1).ToSafeString();
        }

        private void SetApiAndStaticDatasOkMaxSize()
        {
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.StaticValues["MaxSize"] = RandomGenerator.IntegerMaker.Get(10, 20).ToSafeString();
            DispatcherMessage.StaticValues["HasCheckOnMaxSize"] = "true";
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = RandomGenerator.IntegerMaker.Get(1, 1).ToSafeString();
        }

        private void SetApiAndStaticDatasHasNotCheckOnMaxSize()
        {
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.StaticValues["MaxSize"] = RandomGenerator.IntegerMaker.Get(10, 20).ToSafeString();
            DispatcherMessage.StaticValues["HasCheckOnMaxSize"] = "false";
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = RandomGenerator.IntegerMaker.Get(1, 1).ToSafeString();
        }
    }
}
