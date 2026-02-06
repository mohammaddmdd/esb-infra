using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.PodSpace.PodDownloadFile.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.PodSpace.PodDownloadFile.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.PodDownloadFile
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiConfigs();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.EndsWith(BaseRequestModelBuilder.ValidModel.Hash, DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["checkUserGroupAccess"], BaseRequestModelBuilder.ValidModel.CheckUserGroupAccess.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["password"], BaseRequestModelBuilder.ValidModel.Password);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal("Authorization", DispatcherMessage.RequestHeaders.Keys.First());
            Assert.Equal("Accept-Language", DispatcherMessage.RequestHeaders.Keys.ElementAt(1));
            Assert.Equal($"Bearer {BaseRequestModelBuilder.ValidModel.Token}", DispatcherMessage.RequestHeaders["Authorization"][0]);
            Assert.Equal("fa-IR", DispatcherMessage.RequestHeaders["Accept-Language"][0]);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
        }

        [Fact]
        public async Task MediateInFlow_SuccessWithTokenRequest_Success()
        {
            var inputRequest = BaseRequestModelBuilder.BuildValidTokenLessModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
            SetApiConfigs();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.EndsWith(inputRequest.Hash, DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["checkUserGroupAccess"], inputRequest.CheckUserGroupAccess.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["password"], inputRequest.Password);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal("Authorization", DispatcherMessage.RequestHeaders.Keys.First());
            Assert.Equal("Accept-Language", DispatcherMessage.RequestHeaders.Keys.ElementAt(1));
            Assert.Equal($"Bearer {DispatcherMessage.ApiOptions["PodTinyLinkToken"]}", DispatcherMessage.RequestHeaders["Authorization"][0]); 
            Assert.Equal("fa-IR", DispatcherMessage.RequestHeaders["Accept-Language"][0]);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
        }

        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiConfigs();
                DispatcherMessage.ApiOptions["PodTinyLinkToken"] = inputTest.RequestBody.JsonDeserialize<InputRequest>().Token;
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotNull(actual.ErrorList);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(Hash.InvalidModel), MemberType = typeof(Hash))]
        public async Task MediateInFlow_GenerateInvalidHash_ThrowsException(InputTest inputTest)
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

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions["Dgt-PodSpaceDownloadFile-AcceptLanguage"] = "fa-IR";
            DispatcherMessage.ApiOptions["Dgt-PodSpaceDownloadFile-ContentDisposition"] = "Content-Disposition";
            DispatcherMessage.ApiOptions["PodTinyLinkToken"] = RandomGenerator.StringMaker.Get();
        }

    }
}
