using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Helpers;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.RevokeToken.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var authorizationValue = $"Basic {DispatcherMessage.ApiOptions[Settings.Authorization].Base64Encode()}";

            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType.ToLower());
            Assert.Equal(DispatcherMessage.RequestHeaders["Authorization"][0], authorizationValue);
            Assert.Equal(DispatcherMessage.RequestHeaders["Accept-Language"][0], ConstVariables.AcceptLanguage);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "token").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.Token);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "token_type_hint").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.TokenTypeHint);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "code_verifier").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.CodeVerifier);
        }

        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(TokenTypeHint.InvalidModel), MemberType = typeof(TokenTypeHint))]
        public async Task MediateInFlow_GenerateInvalidToken_type_hint_ThrowsException(InputTest inputTest)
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
            }
        }

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Authorization] = RandomGenerator.StringMaker.Get(5);
        }
        #endregion

    }
}
