using Xunit;
using System;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Safteh.Token.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.ResultModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.ResponsetModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.Token
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Safteh.Token.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulPureServiceCallResponse_SuccessfulResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.StaticValues["DecreaseCacheTokenTime"] = "0";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            var expectedResultData = ResultDataModelBuilder.CreateSuccessResult(BaseResponseModelBuilder.ValidModel);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulImpureServiceCallResponse_SuccessfulResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.StaticValues["DecreaseCacheTokenTime"] = "0";
            DispatcherMessage.MediatorNamespaces = new List<string> { "MEDIATOR.EX.SAFTEH.TOKEN", "MEDIATOR.EX.SAFTEH.MYPROMISSORYINQUERY" };
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var token = DispatcherMessage.GetExtraValue<string>("SaftehToken");
            Assert.NotNull(token);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessfulModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ResponseWithNullInfo_UnSuccessfulResult(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.IsSuccessStatusCode = false;
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessfulModelWithNullToken), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.IsSuccessStatusCode = false;
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.ErrorInServiceProviderResponse.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }
        }
    }
}
