using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.SearchGroupPayaDetails.Mediator>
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

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.SerializeToXml();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages("core", _responseModelBuilder.UnsuccessResponseModel.RsCode);
            var expected = ResultTest.Create(message, _responseModelBuilder.UnsuccessResponseModel, false);

            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessGeneralVOResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessGeneralVoResponseModel.SerializeToXml();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages("core", _responseModelBuilder.UnsuccessGeneralVoResponseModel.rsCode);
            var expected = ResultTest.Create(message, null, false);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessResponseModel.SerializeToXml();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(message, _responseModelBuilder.SuccessResponseModel, true);

            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessWithDuplicateCodesResponse_UnsuccessResult()
        {
            var responseDuplicateCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = responseDuplicateCode.SerializeToXml();
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = responseDuplicateCode.RsCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages("Core", responseDuplicateCode.RsCode);
            var expectedResult = ResultTest.Create(message, responseDuplicateCode, false);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, responseDuplicateCode.ErrorMessage);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var response = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var message = await RequestManager.GetThirdPartyResultMessages("Core", response.RsCode);
            var expectedResult = ResultTest.Create(message, response, true);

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
            var response = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, response.ErrorMessage);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SearchAsyncGroupCTServiceVONullOrEmptyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SearchAsyncGroupCTServiceVONullOrEmptyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var response = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.RecordNotFoundGeneral.ToSafeInt());
            var expectedResult = ResultTest.Create(message, response, true);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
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
    }
}