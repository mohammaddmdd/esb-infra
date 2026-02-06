using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Mediator.Pichak.CancelCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.ResultModelBuilder;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using FluentAssertions;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Pichak.CancelCheque.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildSuccessResponse();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            ResponseHeaderAndStatusBuilder.BuildSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = ResultDataModelBuilder.Create(ResponseHeaderAndStatusBuilder.RequestTraceId);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_InvalidSayadId()
        {
            ResponseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = ResultDataModelBuilder.Create(ResponseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.NoCheckExistsWithThisSayadID.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedValidationResponseModel_InvalidSubmittedData()
        {
            ResponseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = ResultDataModelBuilder.Create(ResponseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);

            List<string> paramsPathList = new List<string>
            {
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.SayadId),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancelDate),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.ShahabId),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.IdCode),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.IdType),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.ShahabId),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.IdCode),
                HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.IdType)
            };

            foreach (var errPath in paramsPathList)
            {
                Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errPath));
            }

        }

    }
}
