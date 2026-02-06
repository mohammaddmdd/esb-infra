using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Core.Sepordeh.CurrencyRateInMarketService.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using Mediator.In.Core.CurrencyRateInMarketService.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.CurrencyRateInMarketService
{
    public class MediateOutflowTest : MediatorInitializer<Mediator.In.Core.CurrencyRateInMarketService.Mediator>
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
            var expectedEntryList = expected.Element("exchangeRateMapListVO").Elements("entry").ToList();
            var actualResultlist = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<List<ResultData>>();
            for (int i = 0; i < expectedEntryList.Count(); i++)
            {

                Assert.Equal(expectedEntryList[i].Element(XName.Get("com.fanap.business.shared.valueobjects.CurrencyRateTableVO")).GetXmlPropValue("id"), actualResultlist[i].Id); ;
                Assert.Equal(expectedEntryList[i].Element(XName.Get("com.fanap.business.shared.valueobjects.CurrencyRateTableVO")).GetXmlPropValue("name"), actualResultlist[i].Name); 
                var innerEntry = expectedEntryList[i].Element(XName.Get("map")).Elements("entry").ToList();
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.lc.valueobjects.ExchangeRateVO")).GetXmlPropValue("sellRate"), actualResultlist[i].Map.FirstOrDefault().ExchangeRate.SellRate); ;
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.lc.valueobjects.ExchangeRateVO")).GetXmlPropValue("oneYearDeposit"), actualResultlist[i].Map.FirstOrDefault().ExchangeRate.OneYearDeposit); ;
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.lc.valueobjects.ExchangeRateVO")).GetXmlPropValue("callMoneyDeposit"), actualResultlist[i].Map.FirstOrDefault().ExchangeRate.CallMoneyDeposit); ;
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.lc.valueobjects.ExchangeRateVO")).GetXmlPropValue("oneDayDeposit"), actualResultlist[i].Map.FirstOrDefault().ExchangeRate.OneDayDeposit); ;
                Assert.Equal(innerEntry.FirstOrDefault().Element(XName.Get("com.fanap.business.lc.valueobjects.ExchangeRateVO")).GetXmlPropValue("sixMonthDeposit"), actualResultlist[i].Map.FirstOrDefault().ExchangeRate.SixMonthDeposit); 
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
