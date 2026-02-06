using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.GetCustomerDepositInfoByCustomerNumber
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.GetCustomerDepositInfoByCustomerNumber.Mediator>
    {
        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] { @"{
    ""DepositNumberOrIban"": """",
    ""CustomerNumber"": ""10092"",
    ""Amount"": ""100""
}"},
            new object[] { @"{
    ""DepositNumberOrIban"": ""10.10092.2"",
    ""CustomerNumber"": """",
    ""Amount"": ""100""
}"},
            new object[] { @"{
    ""DepositNumberOrIban"": ""10.10092.2"",
    ""CustomerNumber"": ""abc10019"",
    ""Amount"": """"
}"}
        };

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidRequest_ThrowExceptionInFlow(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""DepositNumberOrIban"": ""10.10092.2"",
    ""CustomerNumber"": ""10092"",
    ""Amount"": ""100""
}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>15008</customerNumber>
  <customerTitle>علي حسيني</customerTitle>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.10.15008.45</depositNumber>
      <mainCustomerNumber>15008</mainCustomerNumber>
      <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي7- ريالی علي حسيني</depositTitle>
      <depositTypeNumber>10</depositTypeNumber>
      <depositTypeTitle>سرمايه گذاري كوتاه مدت حقيقي7-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>صاحب سپرده و امضاء</customerRelationWithDepositEnglish>
      <depositState>باز</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR050570000101000015008045</depositIban>
      <portion>50</portion>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
  </depositInfoVOs>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3432</responseTimeMillis>
  <requestDateTime>1400/05/09-18:38.36.606</requestDateTime>
  <responseDateTime>1400/05/09-18:38.40.038</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
