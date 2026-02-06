using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.IssuePin.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cms.IssuePin.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Cms.IssuePin
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Cms.IssuePin.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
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
            Assert.Equal(expected.GetXmlPropValue("cardPAN"), actual.GetJsonPropValue("ResultData.CardNumber"));
            Assert.Equal(expected.GetXmlPropValue("customerNumber"), actual.GetJsonPropValue("ResultData.CustomerNumber"));
            Assert.Equal(expected.GetXmlPropValue("cardHolderFullName"), actual.GetJsonPropValue("ResultData.CardHolderFullName"));
            if (!string.IsNullOrEmpty(actual.GetJsonPropValue("ResultData.Pin1")))
            {
                Assert.Equal(expected.GetXmlPropValue("pin1"), actual.GetJsonPropValue("ResultData.Pin1"));
            }
            if (!string.IsNullOrEmpty(actual.GetJsonPropValue("ResultData.Pin2")))
            {
                Assert.Equal(expected.GetXmlPropValue("pin2"), actual.GetJsonPropValue("ResultData.Pin2"));
            }
            Assert.Equal(expected.GetXmlPropValue("branchCode"), actual.GetJsonPropValue("ResultData.BranchCode"));
            Assert.Equal(expected.GetXmlPropValue("authorityId"), actual.GetJsonPropValue("ResultData.RegisteredUserId"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.InvalidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutflow_InvalidData_Failed(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = inputTest.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }
    }
}
