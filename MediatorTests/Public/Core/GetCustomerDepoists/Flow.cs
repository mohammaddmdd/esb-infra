using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;
using Mediator.Core.GetCustomerDeposits;

namespace MediatorTests.Public.Core.GetCustomerDepoists
{
    public class Flow : MediatorInitializer<Mediator.Core.GetCustomerDeposits.Mediator>
    {

        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<CustomerDepositsInfoVO>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Equal("1", result.RsCode);
            
        }

        [Fact]
        public async Task Mediator_InvalidData_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""customerNumber"":""A"",}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_EmptyData_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
""customerNumber"":"""",}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>10010</customerNumber>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.20.10010.1</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي پس انداز جاري- ريالي فاطمه حيدري</depositTitle>
      <depositTypeNumber>20</depositTypeNumber>
      <depositTypeTitle>پس انداز جاري-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>partialAmountBlockState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR250570000102000010010001</depositIban>
      <portion>100</portion>
      <isSpecial>false</isSpecial>
      <isLongTerm>false</isLongTerm>
      <fullName>سوده بالعيزلده</fullName>
      <individualOrSharedDeposit>انفرادی</individualOrSharedDeposit>
      <openingDate>1397/08/26</openingDate>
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
  <responseTimeMillis>17859</responseTimeMillis>
  <requestDateTime>1401/01/07-15:02.05.771</requestDateTime>
  <responseDateTime>1401/01/07-15:02.23.630</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
        }
    }
}
