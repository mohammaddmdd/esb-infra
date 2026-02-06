using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using FluentAssertions;
using Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Models;
using Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.ResponseModelBuilder;
using Mediator.In.Cms.IssueVirtualCard.Models;
using System.Linq;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Cms.IssueVirtualCard.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_ValidData_SuccessResult()
        {
            var strResponse = @"";
            var inputTest = ResponseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = inputTest.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultDataModel>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(expected.GetJsonPropValue("serviceRsCode"), actual.RsCode.ToSafeString());
            Assert.Equal(expected.GetJsonPropValue("cardPAN"), actual.ResultData.CardNumber);
            Assert.Equal(expected.GetJsonPropValue("expireDate"), actual.ResultData.ExpireDate);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
