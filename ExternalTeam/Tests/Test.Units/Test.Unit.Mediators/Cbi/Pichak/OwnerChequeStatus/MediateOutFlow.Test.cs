using Xunit;
using System;
using System.Text;
using System.Linq;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Pichak.OwnerChequeStatus.Models.ResultModels;
using Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.ResultModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.OwnerChequeStatus.Mediator>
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
        public async Task MediateOutFlow_SuccessfulResponseModel_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            AddApiOptions(DispatcherMessage);
            _responseHeaderAndStatusBuilder.BuildSuccessfulResponseHeaderAndStatus(DispatcherMessage);

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessful(_responseModelBuilder.ValidModel, _responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_UnSuccessfulResult()
        {
            AddApiOptions(DispatcherMessage);
            _responseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateFailed(_responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedValidationResponseModel_InvalidSubmittedData()
        {
            AddApiOptions(DispatcherMessage);
            _responseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateFailed(_responseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("sayadId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("sayadId"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("idCode"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idCode"));

            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("idType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idType"));
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("PasargadUser", SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"]);
            dispatcherMessage.ApiOptions.Add("P@$4rg@dP@$$", SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"]);
            dispatcherMessage.ApiOptions.Add("7c0b306bca793b2a4d575a9d4b5e92b8c87e967b", SystemSettings.RequestManagerOptions.MediatorOptions["PichakCertificate"]);
        }

        #endregion
    }
}
