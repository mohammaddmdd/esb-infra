using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Models;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor
{
    public class MediatorOutFlowTest : MediatorInitializer<Mediator.In.Core.ManageLoanFileGuarantor.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediatorOutFlowTest()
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

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.Element("fileNumber").Value, JsonConvert.DeserializeObject<ResultDataModelTest>(actual.GetJsonPropValue("ResultData")).Result[0].FileNumber);
            
            var actualResultData = JsonConvert.DeserializeObject<ResultDataModelTest>(actual.GetJsonPropValue("ResultData"));
            var guarantorsInfoVOList = expected.Elements("guarantorsInfoVOList").ToList();
            var LoanFileGuarantorInfoVOList = guarantorsInfoVOList[0].Elements("com.fanap.business.loan.valueobjects.uivo.LoanFileGuarantorInfoVO").ToList();
            for (int i = 0; i < LoanFileGuarantorInfoVOList.Count(); i++)
            {
                Assert.Equal(LoanFileGuarantorInfoVOList[i].Element("guarantorName").Value, actualResultData.Result[i].GuarantorName);
                Assert.Equal(LoanFileGuarantorInfoVOList[i].Element("guarantorNumber").Value, actualResultData.Result[i].GuarantorNumber);
                Assert.Equal(LoanFileGuarantorInfoVOList[i].Element("guarantorPercent").Value, actualResultData.Result[i].GuarantorPercent);
            }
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
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
