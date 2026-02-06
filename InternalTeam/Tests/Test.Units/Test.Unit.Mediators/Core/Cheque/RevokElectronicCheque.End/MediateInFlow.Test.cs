using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.End.Builders.ResponseModelBuilder;
using System.Xml.Linq;
using Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.End.Models;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.End
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.RevokElectronicCheque.End.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;

        public MediateInFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }
        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.InFlowInvalidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.InFlowInvalidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();
            Assert.False(actual.IsSuccess);
            Assert.Equal(0, actual.RsCode);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_EmptyData_UnSuccess()
        {
            try
            {
                var strResponse = @"";
                var inputTest = _responseModelBuilder.InFlowInvalidData;

                if (string.IsNullOrEmpty(strResponse))
                {
                    inputTest.RequestBody = _responseModelBuilder.InFlowInvalidData.RequestBody;
                }
                else
                {
                    inputTest.RequestBody = strResponse;
                }
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", null);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Fact]
        public async Task MediateOutFlow_validData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.InFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }
            var requestId = _responseModelBuilder.GenerateRequestId.RequestBody;
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", requestId);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();
            Assert.True(actual.IsSuccess);
            Assert.Equal(1, actual.RsCode);
            Assert.Equal(requestId.JsonDeserialize<ResponseModelTest>().RequestId, actual.ResultData.RequestId);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
    }
}

