using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.SignInWithSign.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.KeyId] = "key_id";
            DispatcherMessage.ApiOptions[ConstVariables.Identity] = "identity";
            DispatcherMessage.ApiOptions[ConstVariables.Timestamp] = "timestamp";
            DispatcherMessage.ApiOptions[ConstVariables.PrivateKey] = "Test";
            DispatcherMessage.ApiOptions[ConstVariables.AcceptLanguage] = "fa";
        }

        private void SetExtraValue(string extraValue)
        {
            DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.MediatorNamespace}", extraValue);
            DispatcherMessage.MediatorNamespaces[0] = $"{ConstVariables.MediatorNamespace}";
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            SetExtraValue(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var keyIdKey = DispatcherMessage.ApiOptions[ConstVariables.KeyId];
            var timestampKey = DispatcherMessage.ApiOptions[ConstVariables.Timestamp];
            var identityKey = DispatcherMessage.ApiOptions[ConstVariables.Identity];

            var identityValue = DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "identity").Single().Value;
            var timestampValue = DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "timestamp").Single().Value;
            var KeyIdValue = DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "key_id").Single().Value;

            var payload = $"{keyIdKey}: {KeyIdValue}\n{timestampKey}: {timestampValue}\n{identityKey}: {identityValue}";
            var signedData = payload.SignSHA256(DispatcherMessage.ApiOptions[ConstVariables.PrivateKey]);
            var authorizationValue = $"Signature keyId=\"{KeyIdValue}\",signature=\"{signedData}\",headers=\"{keyIdKey} {timestampKey} {identityKey}\"";

            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/{BaseRequestModelBuilder.ValidModel.Identity}");
            Assert.Equal(DispatcherMessage.RequestHeaders["Authorization"][0], authorizationValue);
            Assert.Equal(DispatcherMessage.RequestHeaders["Accept-Language"][0], DispatcherMessage.ApiOptions[ConstVariables.AcceptLanguage]);
            Assert.Equal(13, timestampValue.Length);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "response_type").Single().Value, BaseRequestModelBuilder.ValidModel.ResponseType);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "identity").Single().Value, BaseRequestModelBuilder.ValidModel.Identity);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "identityType").Single().Value, BaseRequestModelBuilder.ValidModel.IdentityType);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "key_id").Single().Value, BaseRequestModelBuilder.ValidModel.KeyId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "state").Single().Value, BaseRequestModelBuilder.ValidModel.State);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "client_id").Single().Value, BaseRequestModelBuilder.ValidModel.ClientId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "redirect_uri").Single().Value, BaseRequestModelBuilder.ValidModel.RedirectUri);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "callback_uri").Single().Value, BaseRequestModelBuilder.ValidModel.CallbackUri);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "code_challenge").Single().Value, BaseRequestModelBuilder.ValidModel.CodeChallenge);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "code_challenge_method").Single().Value, BaseRequestModelBuilder.ValidModel.CodeChallengeMethod);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "referrer").Single().Value, BaseRequestModelBuilder.ValidModel.Referrer);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "referrerType").Single().Value, BaseRequestModelBuilder.ValidModel.ReferrerType);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "linkDeliveryType").Single().Value, BaseRequestModelBuilder.ValidModel.LinkDeliveryType);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "disContinueUrl").Single().Value, BaseRequestModelBuilder.ValidModel.DisContinueUrl);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "resetPasswordUrl").Single().Value, BaseRequestModelBuilder.ValidModel.ResetPasswordUrl);
        }

        [Theory]
        [MemberData(nameof(Identity.InvalidModel), MemberType = typeof(Identity))]
        public async Task MediateInFlow_GenerateInvalidIdentity_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                SetExtraValue(inputTest.RequestBody);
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
                SetApiConfigs();
                SetExtraValue(inputTest.RequestBody);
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
                SetExtraValue(inputTest.RequestBody);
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
        [MemberData(nameof(KeyId.InvalidModel), MemberType = typeof(KeyId))]
        public async Task MediateInFlow_GenerateInvalidKeyId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                SetExtraValue(inputTest.RequestBody);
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