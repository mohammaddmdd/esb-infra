using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Chakad.ChequeIssue.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeIssue.Mediator>
    {
        #region UnitTest1With"ResponseHeaderBuilder"And"ResponseModelBuilder"

        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResponseHeaderBuilder _responseHeaderBuilder;

        #endregion

        #region Constructors

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _responseHeaderBuilder = new ResponseHeaderBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_ChakadSuccessResponseModel_SuccessResult()
        {

            _responseHeaderBuilder.BuildChakadSuccessResponseHeader(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildChakadSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _responseHeaderBuilder.BuildESBSuccessResultData();

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_ChakadFailedResponseModel_HasReturnedCheque()
        {

            _responseHeaderBuilder.BuildChakadFailedResponseHeader(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildChakadFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _responseHeaderBuilder.BuildESBFailedResultData();

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_ChakadFailedValidationResponseModel_InvalidSubmittedData()
        {
            _responseHeaderBuilder.BuildChakadFailedResponseHeader(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildChakadFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _responseHeaderBuilder.BuildESBFailedResultData();

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("accountOwners[0].shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("accountOwners[0].idType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idType"));
        }

        #endregion

        #region UnitTest1With"BaseResponseModelBuilder"

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_FailedResult(InputTest inputTest)
        {
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { "123456" } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.RequestTraceId);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedValidationModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedValidationResponse_FailedResult(InputTest inputTest)
        {
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { "123456" } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.RequestTraceId);
            Assert.NotNull(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccesResult()
        {
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { "123456" } } };
            DispatcherMessage.EndPointResponse = string.Empty;
            DispatcherMessage.IsSuccessStatusCode = true;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.RequestTraceId);
            Assert.Null(actual.ErrorList);
        }

        #endregion
    }
}
