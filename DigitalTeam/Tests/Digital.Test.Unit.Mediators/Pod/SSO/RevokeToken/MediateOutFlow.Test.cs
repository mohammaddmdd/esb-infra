using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.RevokeToken.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FullResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "X-Reference-Number", new[] { RandomGenerator.StringMaker.Get() } } };

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            DispatcherMessage.ResponseHeaders.TryGetValue(DispatcherMessage.ApiOptions[Settings.XReferenceNumber], out var XReferenceNumber);
            var responseHeaderValue = XReferenceNumber?[0].ToSafeString();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());

            var expectedResult = ResultTest.Create(successMessage , responseHeaderValue);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(actual.Message, expectedResult.Message);
            Assert.Equal(DispatcherMessage.ResponseHeaders["X-Reference-Number"][0], actual.ResultData.ReferenceNumber);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnknownErrorResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "X-Reference-Number", new[] { RandomGenerator.StringMaker.Get() } } };

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "X-Reference-Number", new[] { RandomGenerator.StringMaker.Get() } } };

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, _responseModelBuilder.UnsuccessResponseModel.Error);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage , "");

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessfulWithDuplicateCodesResponse_UnsuccessResult()
        {
            var duplicateErrorCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = duplicateErrorCode.ToJson();
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = duplicateErrorCode.Error;
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.ApiOptions[Settings.XReferenceNumber] = "X-Reference-Number";
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "X-Reference-Number", new[] { RandomGenerator.StringMaker.Get() } } };

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, duplicateErrorCode.Error);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, "");

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, duplicateErrorCode.ErrorDescription);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullPerPropertyResponse_NotThrowsException(InputTest inputTest)
        {
            var hasException = false;
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "X-Reference-Number", new[] { RandomGenerator.StringMaker.Get() } } };
                SetStaticValues();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception)
            {
                hasException = true;
            }

            Assert.False(hasException);
        }

        #region private methods
        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.XReferenceNumber] = "X-Reference-Number";
        }
        #endregion
    }
}
