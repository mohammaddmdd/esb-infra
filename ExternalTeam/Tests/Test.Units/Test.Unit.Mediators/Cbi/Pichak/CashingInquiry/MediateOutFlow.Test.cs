using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.ResultModelBuilder;
using Newtonsoft.Json;
using Test.Unit.Shared.Models;
using Mediator.Pichak.CashingInquiry;
using FluentAssertions;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Helpers;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Pichak.CashingInquiry.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildSuccessResponse().ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            ResponseHeaderAndStatusBuilder.BuildSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<PichakResponse>>(DispatcherMessage.EndPointResponse);
        
            var expectedResultData = await ResultDataModelBuilder.CreateSuccessed(RequestManager);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_HasConfilict()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildFailedHasConfilictResponse().ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            ResponseHeaderAndStatusBuilder.BuildSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<PichakResponse>>(DispatcherMessage.EndPointResponse);

            var expectedResultData = await ResultDataModelBuilder.CreateFailedHasConfilict(RequestManager);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.OperationFailedProblem.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_HasReturnedCheque()
        {
            ResponseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<FailedResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = await ResultDataModelBuilder.CreateFailed(ResponseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_FailedValidationResponseModel_InvalidSubmittedData()
        {
            ResponseHeaderAndStatusBuilder.BuildFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<FailedResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = await ResultDataModelBuilder.CreateFailed(ResponseHeaderAndStatusBuilder.RequestTraceId);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);

            List<string> paramsPathList = new List<string>
            {
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.SayadId),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.SerialNo),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.FromIban) ,
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.CashingAmount),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.CashingDueDate),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.SayadId),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.ChequeType),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.ChequeMedia),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.RequestDate),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.CashierBankCode),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.CashierBranchCode),
                HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Holders),
            };

            foreach (var errPath in paramsPathList)
            {
                Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errPath));
            }

        }

    }
}
