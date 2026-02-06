using Xunit;
using Mediator.Pichak.TransfersChain.Models;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.ResponseModels;
using Test.Unit.Shared.Generators;
using FluentAssertions;
using Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.ResultModels;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.TransfersChain.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResponseHeaderAndStatusBuilder _responseHeaderAndStatusBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _responseHeaderAndStatusBuilder = new ResponseHeaderAndStatusBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_PichakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            _responseHeaderAndStatusBuilder.BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage);

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(_responseModelBuilder.ValidModel, _responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }


        [Fact]
        public async Task MediateOutFlow_PichackFailedResponseModel_HasReturnedCheque()
        {

            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateFailed(_responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedValidationResponseModel_InvalidSubmittedData()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateFailed(_responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("idCode"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idCode"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("idType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idType"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("chequeType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("chequeType"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("sayadId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("sayadId"));
        }
    }
}
