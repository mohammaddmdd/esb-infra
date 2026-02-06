using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.ResultModelBuilder;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using Mediator.Pichak.ChequeRevoke;
using Test.Unit.Shared.Resources;
using FluentAssertions;
using Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Pichak.ChequeRevoke.Mediator>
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
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.SayadId),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.RevokeDate),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.ShahabId),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.IdCode),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.IdType),
            };

            foreach (var errPath in paramsPathList)
            {
                Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errPath));
            }
        }
    }
}
