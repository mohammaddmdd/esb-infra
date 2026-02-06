using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GetProviderOptions.Mediator>
    {
        #region Fields

        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["GetProviderOptionsDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessful(ResponseModelBuilder.ValidModel, ResponseModelBuilder.ValidInnerResultModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.True(actual.IsSuccess);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ServiceDown), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_ServiceDown(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResultModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullResponseResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResponseInnerResultModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidResponseInnerResultModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidObjectResponseInnerResultModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidObjectResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
        }
    }
}
