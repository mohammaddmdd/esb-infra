using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfiles.Mediator>
    {
        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnsuccessfulResponse_UnsuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);

            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.EndpointServiceDown.ToSafeInt());
            var expected = ResultTest.Create(message, ResponseModelBuilder.UnsuccessModel,false);

            Assert.Equal(actual.RsCode, RsCodeResource.EndpointServiceDown.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessConditionsModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessConditionsResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);

            var message = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.First());
            var expected = ResultTest.Create(message, JsonConvert.DeserializeObject<ResponseTest>(inputTest.RequestBody),true);

            Assert.Equal(actual.RsCode, RsCodeResource.RecordNotFoundGeneral.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessfulWithDuplicateCodesResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessWithDuplicateCodeModel.ToJson();
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = PodNotinouErrorCode.EndpointServiceDown;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.EndpointServiceDown.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, ResponseModelBuilder.UnsuccessWithDuplicateCodeModel.ErrorDescription);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessNotExistErrorCodeResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessNotExistErrorCodeModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, ResponseModelBuilder.UnsuccessNotExistErrorCodeModel.ErrorDescription);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.SuccessModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage, BaseResponseModelBuilder.SuccessModel,true);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType.ToLower());
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage, JsonConvert.DeserializeObject<ResponseTest>(inputTest.RequestBody),true);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}