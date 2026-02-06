using FluentAssertions;
using Newtonsoft.Json;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.InquiryScore.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.BI.InquiryScore.Models;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.InquiryScore
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Bi.InquiryScore.Mediator>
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
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessInvalidInstallmentRepaymentTypeModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.InvalidInstallmentRepaymentType.ToSafeInt());
            var expected = ResultTest.Create(message, ResponseModelBuilder.UnsuccessInvalidInstallmentRepaymentTypeModel);

            Assert.Equal(RsCodeResource.InvalidInstallmentRepaymentType.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(expected.Message, actual.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessUnknownErrorResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessUnknownErrorModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(ResponseModelBuilder.UnsuccessUnknownErrorModel.Report.First().ErrorDesc, actual.Message);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessInternalServerErrorModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessfulInternalServerErrorResponse_UnsuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.UnknownError.ToSafeInt());
            var expected = ResultTest.Create(message, JsonConvert.DeserializeObject<ResponseTest>(inputTest.RequestBody));

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(expected.Message, actual.Message);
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
            var expected = ResultTest.Create(successMessage, BaseResponseModelBuilder.SuccessModel);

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
            var successMessage = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.First());
            var expected = ResultTest.Create(successMessage, JsonConvert.DeserializeObject<ResponseTest>(inputTest.RequestBody));

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessNullOrEmptyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullOrEmptyResponse_UnuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.First());
            var expected = ResultTest.Create(message, null);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}