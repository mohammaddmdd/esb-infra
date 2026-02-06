using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.ResultDataModelBuilders;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodDgt.PodBillInquiry.Mediator>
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
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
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

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidTeleKishFailedModel.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.PodInvoiceBills);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_PodThirdPartyUnsuccessModelUnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.PodThirdPartyUnsuccess.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.PodInvoiceBills);
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdPartyResultOfResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdPartyResultOfResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.PodInvoiceBills);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyEmptyStatus), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyEmptyStatus(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.PodInvoiceBills);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessPodThirdpartyWithOutStatus), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodThirdpartyWithOutStatus(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.PodInvoiceBills);

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.PodBillInquiryDownModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_PodThirdPartyServiceIsDown1(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.PodInvoiceBills);

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.PodBillAllReadyPaid), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_UnSuccessPodBillAllReadyPaid(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.True(actual.IsSuccess);
            Assert.Equal(RsCodeResource.BillAlreadyPaid.ToSafeInt(), actual.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.PodInvoiceBills);

        }

    }
}