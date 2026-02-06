using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards
{
    public class MediatorOutflowTests : MediatorInitializer<Mediator.In.Cms.GetOrganizationBonCards.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediatorOutflowTests()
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

            Assert.Equal(expected.GetXmlPropValue("cardPAN"), actual.GetJsonPropValue("ResultData.Result[0].CardPAN"));
            Assert.Equal(expected.GetXmlPropValue("cardHolderFullName"), actual.GetJsonPropValue("ResultData.Result[0].CardHolderFullName"));
            Assert.Equal(expected.GetXmlPropValue("cardHolderPersonnelNo"), actual.GetJsonPropValue("ResultData.Result[0].CardHolderPersonnelNo"));
            Assert.Equal(expected.GetXmlPropValue("issueDate"), actual.GetJsonPropValue("ResultData.Result[0].IssueDate"));
            Assert.Equal(expected.GetXmlPropValue("cardState"), actual.GetJsonPropValue("ResultData.Result[0].CardState"));
            Assert.Equal(expected.GetXmlPropValue("openToBuy"), actual.GetJsonPropValue("ResultData.Result[0].TotalAmount"));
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
            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }


    }
}
