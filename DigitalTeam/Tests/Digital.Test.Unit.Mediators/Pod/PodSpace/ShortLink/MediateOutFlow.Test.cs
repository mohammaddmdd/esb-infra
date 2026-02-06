using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.PodSpace.ShortLink.Mediator>
    {
        private readonly ResultDataModelBuilder _resultModelBuilder;


        public MediateOutFlow()
        {
            _resultModelBuilder = new ResultDataModelBuilder();

        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToSafeJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccessful(JsonConvert.DeserializeObject<Response>(BaseResponseModelBuilder.ValidModel.ToSafeJson()));

            actual.ResultData.Should().BeEquivalentTo(expectedResultData.ResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.False(string.IsNullOrEmpty(actual.ResultData.ShortenObjectKind));
            Assert.False(string.IsNullOrEmpty(actual.ResultData.UrlOrContent));
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessDuplicatedResult()
        {
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidDuplicatedModel.ToSafeJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccessful(JsonConvert.DeserializeObject<Response>(BaseResponseModelBuilder.ValidDuplicatedModel.ToSafeJson()));

            actual.ResultData.Should().BeEquivalentTo(expectedResultData.ResultData);
            Assert.Equal(RsCodeResource.UrlOrContentIsRepeatetive.ToSafeInt() , actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.False(string.IsNullOrEmpty(actual.ResultData.ShortenObjectKind));
            Assert.False(string.IsNullOrEmpty(actual.ResultData.UrlOrContent));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InValidResultModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidResponseWithDuplicateCode_UnSuccessResult()
        {
            var response = ResponseModelBuilder.BuildInvalidCodeResult();
            DispatcherMessage.EndPointResponse = response.ToJson();
            DispatcherMessage.StaticValues["DgtPodSpaceSourceDuplicateCodes"] = ",119,";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, response.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.InvalidResponseValue), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseValue_UnSuccessResult(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                SetStaticValues();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Contains(actual.RsCode, inputTest.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["DgtPodSpaceSourceDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }
    }
}
