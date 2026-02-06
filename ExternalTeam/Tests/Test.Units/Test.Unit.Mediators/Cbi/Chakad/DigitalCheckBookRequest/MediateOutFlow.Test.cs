using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.DigitalCheckBookRequest.Mediator>
    {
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
    }
}
