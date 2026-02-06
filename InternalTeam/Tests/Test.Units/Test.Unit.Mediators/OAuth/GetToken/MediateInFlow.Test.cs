using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.OAuth.GetToken.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.OAuth.GetToken.Builders.RequestModelBuilder.Properties;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.OAuth.GetToken
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.OAuth.GetToken.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequestWithInputWithouCash_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("GrantType"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "grant_type").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Scope"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scope").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ClientSecret"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_secret").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ClientId"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_id").Single().Value);

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequestWithInputWithCashWithEmptyToken_Success(InputTest inputTest)
        {
            DispatcherMessage.StaticValues["Esb-Sso-UseCacheToken"] = "true";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("GrantType"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "grant_type").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Scope"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scope").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ClientSecret"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_secret").Single().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ClientId"), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_id").Single().Value);

        }
        [Fact]
        public async Task MediateInFlow_SuccessRequestWithApiOptionsWithoutCash_Success()
        {
            DispatcherMessage.StaticValues["Esb-Sso-IsEsbCall"] = "true";

            SetApiOptions();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_ClientId"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_id").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_ClientSecret"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_secret").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_Scope"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scope").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_GrantType"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "grant_type").Single().Value);

        }
        [Fact]
        public async Task MediateInFlow_SuccessRequestWithApiOptionsWithCashWithEmptyToken_Success()
        {
            DispatcherMessage.StaticValues["Esb-Sso-IsEsbCall"] = "true";
            DispatcherMessage.StaticValues["Esb-Sso-UseCacheToken"] = "true";

            SetApiOptions();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_ClientId"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_id").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_ClientSecret"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_secret").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_Scope"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scope").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions["OAuth_GrantType"], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "grant_type").Single().Value);

        }
        [Theory]
        [MemberData(nameof(ClientId.InFlowInvalidData), MemberType = typeof(ClientId))]
        public async Task MediateInFlow_InvalidClientId_ThrowsException(InputTest inputTest)
        {
            await CommonFailedAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(ClientSecret.InFlowInvalidData), MemberType = typeof(ClientSecret))]
        public async Task MediateInFlow_InvalidClientSecret_ThrowsException(InputTest inputTest)
        {
            await CommonFailedAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(GrantType.InFlowInvalidData), MemberType = typeof(GrantType))]
        public async Task MediateInFlow_InvalidGrantType_ThrowsException(InputTest inputTest)
        {
            await CommonFailedAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(Scope.InFlowInvalidData), MemberType = typeof(Scope))]
        public async Task MediateInFlow_InvalidScope_ThrowsException(InputTest inputTest)
        {
            await CommonFailedAssersion(inputTest);
        }
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["OAuth_ClientId"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["OAuth_ClientSecret"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["OAuth_Scope"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["OAuth_GrantType"] = RandomGenerator.StringMaker.Get();
        }
        private async Task CommonFailedAssersion(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
    }
}
