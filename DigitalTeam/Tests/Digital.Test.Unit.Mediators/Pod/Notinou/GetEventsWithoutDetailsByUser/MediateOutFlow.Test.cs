using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;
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

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Mediator>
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

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.SuccessResponseModel, true);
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
        public async Task MediateOutFlow_SuccessFullNullResponse_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessFullNullResponseModel.ToJson();

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.SuccessFullNullResponseModel, true);

            Assert.Equal(expectedResult.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithNotExistErrorCode_UnsuccessUnknownErrorResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodNotinouSource, _responseModelBuilder.UnsuccessResponseModel.ErrorCode);
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessResponseModel, false);

            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessWithDuplicateCodesResponse_UnsuccessResult()
        {
            var responseDuplicateCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = responseDuplicateCode.ToJson();
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = responseDuplicateCode.ErrorCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodNotinouSource, responseDuplicateCode.ErrorCode);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, responseDuplicateCode, false);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, responseDuplicateCode.ErrorDescription);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, inputTest.RequestBody.JsonDeserialize<ResponseTest>(), true);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ContentNullOrEmptyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ContentNullOrEmptyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.RecordNotFoundGeneral.ToSafeInt());
            var expectedResult = ResultTest.Create(message, inputTest.RequestBody.JsonDeserialize<ResponseTest>(), true);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullPerPropertyResponse_UnsuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, response.ErrorDescription);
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

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion
    }
}