using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodDgt.VirtualBillReceipt.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        #endregion

        #region Constructors
        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }
        #endregion

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessfulResult(_responseModelBuilder.ValidModel);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.WithoutResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_WithoutResponseType(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_NullResponseType(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.EmptyResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_EmptyResponseType(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_NullResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.PodVirtualBillReceiptDown), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_PodThirdPartyServiceIsDown(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Count);

        }
    }
}
