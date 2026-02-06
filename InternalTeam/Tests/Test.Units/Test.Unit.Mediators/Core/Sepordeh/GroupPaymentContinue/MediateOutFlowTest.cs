
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentContinue.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentContinue.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentContinue
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.GroupPaymentContinue.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.Element("identifier").Value, actual.GetJsonPropValue("ResultData.Identifier"));

        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilderFailed.OutFlowInvalidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
