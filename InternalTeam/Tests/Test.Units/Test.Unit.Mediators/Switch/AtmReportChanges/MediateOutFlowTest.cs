using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Switch.AtmReportChanges.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Switch.AtmReportChanges.Models;
using Test.Unit.Mediators.Switch.AtmReportChanges.Shared;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Switch.AtmReportChanges
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Switch.AtmReportChanges.Mediator>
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

            var expected = inputTest.RequestBody.JsonDeserialize<ResponseTestModel[]>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var actualResultData = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<ResultTestDataModel[]>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            for (var i = 0; i < actualResultData.Count(); i++)
            { 
                Assert.Equal(actualResultData[i].TerminalName, expected[i].AtmName);
                Assert.Equal(actualResultData[i].AntiSkimmer, expected[i].AntiSkimmer);
                Assert.Equal(actualResultData[i].TerminalAddress, expected[i].AtmAddress);
                Assert.Equal(actualResultData[i].TerminalModel, expected[i].AtmModel);
                Assert.Equal(actualResultData[i].BankName, expected[i].BankName);
                Assert.Equal(actualResultData[i].BranchFirstAtm, expected[i].BranchFirstAtm);
                Assert.Equal(actualResultData[i].Camera, expected[i].Camera);
                Assert.Equal(actualResultData[i].CareStatus, expected[i].CareStatus);
                Assert.Equal(actualResultData[i].CashClass, expected[i].CashClass);
                Assert.Equal(actualResultData[i].TerminalNumber, expected[i].Code);
                Assert.Equal(actualResultData[i].Config, expected[i].Configuration);
                Assert.Equal(actualResultData[i].ContractType, expected[i].ContractType);
                Assert.Equal(actualResultData[i].Description, expected[i].Description);
                Assert.Equal(actualResultData[i].DevicePlace, expected[i].DevicePlace);
                Assert.Equal(actualResultData[i].IsActive, expected[i].Enabled);
                Assert.Equal(actualResultData[i].TerminalGroup, expected[i].Group);
                Assert.Equal(actualResultData[i].TerminalGroupTitle, expected[i].GroupTitle);
                Assert.Equal(actualResultData[i].Ip, expected[i].Ip);
                Assert.Equal(actualResultData[i].OfficeHours, expected[i].OfficeHours);
                Assert.Equal(actualResultData[i].BranchCode, expected[i].OwnerId);
                Assert.Equal(actualResultData[i].TerminalBranch, expected[i].OwnerName);
                Assert.Equal(actualResultData[i].Producer, expected[i].Producer);
                Assert.Equal(actualResultData[i].Region, expected[i].Region);
                Assert.Equal(actualResultData[i].RegionTitle, expected[i].RegionTitle);
                Assert.Equal(actualResultData[i].ScreenConvertor, expected[i].ScreenConverter);
                Assert.Equal(actualResultData[i].ScreenConvertorString, expected[i].ScreenConverterString);
                Assert.Equal(actualResultData[i].SerialNumber, expected[i].SerialNumber);
                Assert.Equal(actualResultData[i].Status, expected[i].Status);
                Assert.Equal(actualResultData[i].InstallationDate, !string.IsNullOrEmpty(expected[i].InstallationDate) ?
                        CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expected[i].InstallationDate.ToDateTimeWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss"))))
                        + " " + DateTime.Parse(expected[i].InstallationDate.ToDateTimeWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).ToString("hh:mm:ss") : null);
                Assert.Equal(actualResultData[i].RelocationDateTime, !string.IsNullOrEmpty(expected[i].InstallationDate) ?
                        CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expected[i].RelocationDate.ToDateTimeWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss"))))
                        + " " + DateTime.Parse(expected[i].RelocationDate.ToDateTimeWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).ToString("hh:mm:ss") : null);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidDateFormat_RsCode7017(InputTest inputTest)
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
            DispatcherMessage.ApiOptions[Consts.TokenExcptionRsCodes] = Consts.TokenExcptionRsCodesValue;
            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            if(!string.IsNullOrEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode")))
                Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowTokenExpired), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidToken_RsCode2002(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;
            DispatcherMessage.ApiOptions[Consts.TokenExcptionRsCodes] = Consts.TokenExcptionRsCodesValue;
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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            if (!string.IsNullOrEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode")))
                Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
        }
    }
}

