using Mediator.In.Core.CloseCurrentSavingDeposits.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.CloseCurrentSavingDeposits.Mediator>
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

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
           
            var expectedNames = expected.Elements("com.fanap.business.deposit.service.valueobjects.CloseCurrentSavingDepositsVO").ToList();

            var actualResultData = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<List<ResultDataTestModel>>();
            MockRequestManager mockRequestManager = new MockRequestManager();
            for (var i = 0; i < expectedNames.Count(); i++)
            {
                Assert.Equal(expectedNames[i].Element("depositNumber")?.Value, actualResultData[i].DepositNumber);
                Assert.Equal(expectedNames[i].Element("iban")?.Value, actualResultData[i].Iban);
                Assert.Equal(expectedNames[i].Element("depositCloseStatus")?.Value, actualResultData[i].DepositCloseStatus);
                Assert.Equal(expectedNames[i].Element("depositCloseStatusMessage")?.Value, actualResultData[i].DepositCloseStatusMessage);
                Assert.Equal(mockRequestManager.GetThirdPartyResultMessages(Consts.SourceName, expectedNames[i].Element("rsCode")?.Value).Result.FaMessage, actualResultData[i].Message);
                Assert.Equal( mockRequestManager.GetThirdPartyResultMessages(Consts.SourceName, expectedNames[i].Element("rsCode")?.Value).Result.RsCode, actualResultData[i].RsCode);
                
            }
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
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
