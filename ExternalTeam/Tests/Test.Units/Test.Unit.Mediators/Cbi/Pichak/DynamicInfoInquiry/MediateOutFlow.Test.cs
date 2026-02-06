using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.ResultModelBuilder;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using Mediator.Pichak.DynamicInfoInquiry;
using Test.Unit.Shared.Resources;
using FluentAssertions;
using Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Pichak.DynamicInfoInquiry.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";
            var response = ResponseModelBuilder.BuildSuccessResponse();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = response.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            ResponseHeaderAndStatusBuilder.BuildSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = ResultDataModelBuilder.Create(ResponseHeaderAndStatusBuilder.RequestTraceId,response.Holders);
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
            var expectedResultData = ResultDataModelBuilder.CreateFailed(ResponseHeaderAndStatusBuilder.RequestTraceId);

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
            var expectedResultData = ResultDataModelBuilder.CreateFailed(ResponseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);

            List<string> paramsPathList = new List<string>
            {
                PropertyPathHelper.GetFullPath<RequestModel>(x=>x.SayadId),
                PropertyPathHelper.GetFullPath<RequestModel>(x=>x.DueDate),
                PropertyPathHelper.GetFullPath<RequestModel>(x=>x.Amount),
                PropertyPathHelper.GetFullPath<RequestModel>(x=>x.IdCode),
                PropertyPathHelper.GetFullPath<RequestModel>(x=>x.IdType),
            };

            foreach (var errPath in paramsPathList)
            {
                Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errPath));
            }
        }
    }
}
