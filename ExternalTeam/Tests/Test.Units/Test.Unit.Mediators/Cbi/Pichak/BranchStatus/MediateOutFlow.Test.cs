using FluentAssertions;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.ResultModelBuilder;
using Mediator.Pichak.BranchStatus;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.BranchStatus.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        private readonly ResponseHeaderAndStatusBuilder _responseHeaderAndStatusBuilder;
        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
            _responseHeaderAndStatusBuilder = new ResponseHeaderAndStatusBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_PichakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackSuccessResponse();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            _responseHeaderAndStatusBuilder.BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(_responseHeaderAndStatusBuilder.RequestTraceId);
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
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("sayadId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("sayadId"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("fromIban"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("fromIban"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("branchUserId1"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("branchUserId1"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("branchUserId2"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("branchUserId2"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("newStatus"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("newStatus"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("description"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("description"));
        }
    }
}
