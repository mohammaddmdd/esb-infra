using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using Xunit;
using Mediator.Pichak.ChequeUnblock;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Mediators.Cbi.Pichak.ChequeUnblock.Builders;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeUnblock
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.ChequeUnblock.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResponseHeaderAndStatusBuilder _responseHeaderAndStatusBuilder;

        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _responseHeaderAndStatusBuilder = new ResponseHeaderAndStatusBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_PichakSuccessResponseModel_SuccessResult()
        {

            _responseHeaderAndStatusBuilder.BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _responseHeaderAndStatusBuilder.BuildESBSuccessResultData();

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
            var expectedResultData = _responseHeaderAndStatusBuilder.BuildESBFailedResultData();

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
            var expectedResultData = _responseHeaderAndStatusBuilder.BuildESBFailedResultData();

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("unblocker[0].shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("unblocker[0].idType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idType"));
        }
    }
}
