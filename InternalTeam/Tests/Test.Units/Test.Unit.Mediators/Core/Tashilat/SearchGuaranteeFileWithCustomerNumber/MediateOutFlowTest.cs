using Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.SearchGuaranteeFileWithCustomerNumber.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.SearchGuaranteeFileWithCustomerNumber.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.SearchGuaranteeFileWithCustomerNumber
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Mediator>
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

            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedNames = expected.Element("guaranteeFileDataVOList").Elements().Where(x => x.Name == "ir.dotin.guarantee.dto.GuaranteeFileDataVo").ToList();

            var actualResultData = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<List<ResultDataTestModel>>();

            for (var i = 0; i < expectedNames.Count(); i++)
            {
                Assert.Equal(expectedNames[i].Element("guaranteeFileCode")?.Value, actualResultData[i].GuaranteeFileCode);
                Assert.Equal(expectedNames[i].Element("guaranteeFileAmount")?.Value, actualResultData[i].GuaranteeFileAmount);
                Assert.Equal(expectedNames[i].Element("currency")?.Value, actualResultData[i].Currency);
                Assert.Equal(expectedNames[i].Element("status")?.Value, actualResultData[i].Status);
                Assert.Equal(expectedNames[i].Element("guaranteePracticalType")?.Value, actualResultData[i].GuaranteePracticalType);
                Assert.Equal(expectedNames[i].Element("issueDate")?.Value, actualResultData[i].IssueDate);
                Assert.Equal(expectedNames[i].Element("expireDate")?.Value, actualResultData[i].ExpireDate);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
            {
                requestBody = inputTest.RequestBody;
            }
            else
            {
                requestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
