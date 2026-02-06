using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode
{
    public class MediateOutflowTest : MediatorInitializer<Mediator.In.Core.GetCustomerDepositsInfoByNationalCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilderSuccess.OutFlowValidData), MemberType = typeof(ResponseModelBuilderSuccess))]
        public async Task MediatorOutflow_ValidData_Suceess(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(actual.GetJsonPropValue("ResultData").GetJsonStrPropValue("CustomerNumber"), expected.GetXmlPropValue("customerNumber"));
            Assert.Equal(actual.GetJsonPropValue("ResultData").GetJsonStrPropValue("RealCustomer").ToLower(), expected.GetXmlPropValue("realCustomer"));

            var actualResultlist = actual.GetJsonPropValue("ResultData").GetJsonStrPropValue("DepositInfo").JsonDeserialize<List<DepositInfoResult>>();
            var expectedEntryList = expected.Elements("com.fanap.business.deposit.valueobjects.CustomerDepositInfoListVO").ToList();

            for (int i = 0; i < expectedEntryList.Count(); i++)
            {
                var innerEntry = expectedEntryList[i].Element(XName.Get("customerDepositsInfoDTO")).Elements("com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO").ToList();
                Assert.Equal(innerEntry.FirstOrDefault().Element("depositNumber").Value, actualResultlist[i].DepositNumber);
                Assert.Equal(innerEntry.FirstOrDefault().Element("depositTitle").Value, actualResultlist[i].DepositTitle);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("depositTypeTitle")).Value, actualResultlist[i].DepositTypeTitle);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("currencyName"), actualResultlist[i].DepositCurrencyInfo?.CurrencyName);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("swiftCode"), actualResultlist[i].DepositCurrencyInfo?.SwiftCode);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("state"), actualResultlist[i].DepositCurrencyInfo?.State);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("withdrawAmount"), actualResultlist[i].DepositCurrencyInfo?.WithdrawAmount);
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("withdrawRight"), actualResultlist[i].DepositCurrencyInfo?.WithdrawRight.ToString());
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")).GetXmlPropValue("depositRight"), actualResultlist[i].DepositCurrencyInfo?.DepositRight.ToString());
            }
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.InvalidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediatorOutflow_GeneralVO_Failed(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            var expectedCoreMessage = expected.GetXmlPropValue("errorMessage");
            var actualMessage = actual.GetJsonPropValue("Message");
            Assert.Equal(expectedCoreMessage, actualMessage);
        }
    }
}