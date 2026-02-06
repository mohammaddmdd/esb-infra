using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels;
using Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.ResultModelBuilder;
using FluentAssertions;

namespace Test.Unit.Mediators.Pod.PodDgt.InquiryDebit
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Dgt.PodDgt.InquiryDebit.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidSuccessfulModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessfulResult(_responseModelBuilder.ValidSuccessfulModel);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData.InquiryDebitResult);
        }
        [Fact]
        public async Task MediateOutFlow_UnSuccessfulTeleKishResponse_UnSuccessfulPodResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidTeleKishFailedModel.ToJson();
            //DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessfulResult(_responseModelBuilder.ValidTeleKishFailedModel);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyEmptyResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyEmptyResponseType(InputTest inputTest)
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
            Assert.NotNull(actual.ResultData.InquiryDebitResult);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyWithOuTResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyWithOuTResponseType(InputTest inputTest)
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
            Assert.NotNull(actual.ResultData.InquiryDebitResult);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyWithNullResponseType), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyWithNullResponseType(InputTest inputTest)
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
            Assert.NotNull(actual.ResultData.InquiryDebitResult);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyDown), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyDown(InputTest inputTest)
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
            Assert.Null(actual.ResultData.InquiryDebitResult);
        }
    }
}
