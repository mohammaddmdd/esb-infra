using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using System.Linq;
using Test.Unit.Mediators.Cms.IssueNewCard.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cms.IssueNewCard.Shared;
using Test.Unit.Shared.Models;


namespace Test.Unit.Mediators.Cms.IssueNewCard
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Cms.IssueNewCard.Mediator>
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
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.appJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            Assert.Equal(expected.GetXmlPropValue("PAN"), actual.GetJsonPropValue("ResultData.Pan"));
            Assert.Equal(expected.GetXmlPropValue("PAN__PART1"), actual.GetJsonPropValue("ResultData.Pan__Part1"));
            Assert.Equal(expected.GetXmlPropValue("PAN__PART2"), actual.GetJsonPropValue("ResultData.Pan__Part2"));
            Assert.Equal(expected.GetXmlPropValue("PAN__PART3"), actual.GetJsonPropValue("ResultData.Pan__Part3"));
            Assert.Equal(expected.GetXmlPropValue("PAN__PART4"), actual.GetJsonPropValue("ResultData.Pan__Part4"));
            Assert.Equal(expected.GetXmlPropValue("CVV2"), actual.GetJsonPropValue("ResultData.Cvv2"));
            Assert.Equal(expected.GetXmlPropValue("track1"), actual.GetJsonPropValue("ResultData.Track1"));
            Assert.Equal(expected.GetXmlPropValue("track2"), actual.GetJsonPropValue("ResultData.Track2"));
            Assert.Equal(expected.GetXmlPropValue("track3"), actual.GetJsonPropValue("ResultData.Track3"));
            Assert.Equal(expected.GetXmlPropValue("persianName"), actual.GetJsonPropValue("ResultData.PersianName"));
            Assert.Equal(expected.GetXmlPropValue("englishName"), actual.GetJsonPropValue("ResultData.EnglishName"));
            Assert.Equal(expected.GetXmlPropValue("issueDate"), actual.GetJsonPropValue("ResultData.IssueDate"));
            Assert.Equal(expected.GetXmlPropValue("expireDate"), actual.GetJsonPropValue("ResultData.ExpireDate"));
            Assert.Equal(expected.GetXmlPropValue("cifNO"), actual.GetJsonPropValue("ResultData.CifNO"));
            Assert.Equal(expected.GetXmlPropValue("nationalId"), actual.GetJsonPropValue("ResultData.NationalId"));
            Assert.Equal(expected.GetXmlPropValue("CRN"), actual.GetJsonPropValue("ResultData.Crn"));
            Assert.Equal(expected.GetXmlPropValue("CRMNO"), actual.GetJsonPropValue("ResultData.Crmno"));
            Assert.Equal(expected.GetXmlPropValue("branchCode"), actual.GetJsonPropValue("ResultData.BranchCode"));
            Assert.Equal(expected.GetXmlPropValue("branchName"), actual.GetJsonPropValue("ResultData.BranchName"));
            Assert.Equal(expected.GetXmlPropValue("accountType"), actual.GetJsonPropValue("ResultData.AccountType"));
            Assert.Equal(expected.GetXmlPropValue("cardGroupName"), actual.GetJsonPropValue("ResultData.CardGroupName"));
            Assert.Equal(expected.GetXmlPropValue("docNumbers"), actual.GetJsonPropValue("ResultData.DocNumbers.TransactionCode"));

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
            Assert.Equal(Consts.appJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
