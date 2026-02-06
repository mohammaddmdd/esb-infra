using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Mediator>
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

                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            DispatcherMessage.IsSuccessStatusCode = true;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var responseInnerResult = _responseModelBuilder.SuccessResponseModel.Result.Result.JsonDeserialize<ResponseInnerResultTest>();
            var expectedResult = ResultTest.Create(message, _responseModelBuilder.SuccessResponseModel, responseInnerResult);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(expectedResult.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType.ToLower());
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithNotExistErrorCode_UnsuccessUnknownErrorResult()
        {
            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.Message);
            Assert.Null(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = true;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, _responseModelBuilder.UnsuccessResponseModel.ErrorCode);
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessResponseModel, null);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
            Assert.Null(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessWithDuplicateCodesResponse_UnsuccessResult()
        {
            var responseDuplicateCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = responseDuplicateCode.ToJson();
            DispatcherMessage.StaticValues[Settings.DuplicateSourceName] = responseDuplicateCode.ErrorCode;
            DispatcherMessage.IsSuccessStatusCode = true;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, responseDuplicateCode.ErrorCode);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, responseDuplicateCode, null);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList); 
            Assert.Equal(actual.Message, responseDuplicateCode.Message);
            Assert.Null(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = true;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var responseInnerResult = _responseModelBuilder.SuccessResponseModel.Result.Result.JsonDeserialize<ResponseInnerResultTest>();
            var expectedResult = ResultTest.Create(successMessage, inputTest.RequestBody.JsonDeserialize<ResponseTest>(), responseInnerResult);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullPerPropertyResponse_UnsuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = true;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, response.Message);
            Assert.Null(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullPerPropertyResponse_NotThrowsException(InputTest inputTest)
        {
            var hasException = false;
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                SetStaticValues();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception)
            {
                hasException = true;
            }

            Assert.False(hasException);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseInnerResult_UnsuccessResultInnerResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessInnerResultModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = true;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResultTest>(_responseModelBuilder.UnsuccessInnerResultModel.Result?.Result);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumAiProviderSource, responseInnerResult.ErrorCode.ToSafeString());
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessInnerResultModel, responseInnerResult);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseNotSuccessStatusCode_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = string.Empty;
            DispatcherMessage.IsSuccessStatusCode = false;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, RsCodeResource.UnknownError);
            var expectedResult = ResultTest.Create(unsuccessMessage, null, null);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
            Assert.Null(actual.ResultData);
        }

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateSourceName] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.StaticValues[Settings.AiDuplicateSourceName] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion
    }
}
