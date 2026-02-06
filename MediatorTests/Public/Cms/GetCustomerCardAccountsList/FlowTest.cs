using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Cms.GetCustomerCardAccountsList
{
    public class FlowTest : MediatorInitializer<Mediator.In.Cms.GetCustomerCardAccountsList.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""NationalId"":""""}"},
            new object[] {@"{""NationalId"":""a""}"},
           
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""4051606805""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
           <com.fanap.ccms.valueobjects.service.response.cardaccount.CustomerCardAccountsResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <cardAccountVOS>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>2012406961</fileNumber>
      <cardAccountState>15</cardAccountState>
      <macnaCode>i1759</macnaCode>
      <creationDate>1398/02/23</creationDate>
      <expireDate>1399/07/28</expireDate>
      <mainCardPAN>5022296200000435</mainCardPAN>
      <creditLimit>5,000,000</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406964</fileNumber>
      <cardAccountState>9</cardAccountState>
      <macnaCode>1329</macnaCode>
      <creationDate>1398/01/25</creationDate>
      <expireDate>1399/01/25</expireDate>
      <mainCardPAN>5022296000001591</mainCardPAN>
      <creditLimit>30,000,001</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406965</fileNumber>
      <cardAccountState>15</cardAccountState>
      <macnaCode>1405</macnaCode>
      <creationDate>1398/01/31</creationDate>
      <expireDate>1399/01/31</expireDate>
      <mainCardPAN>5022296000001757</mainCardPAN>
      <creditLimit>30,000,001</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406967</fileNumber>
      <cardAccountState>12</cardAccountState>
      <macnaCode>i14786</macnaCode>
      <creationDate>1400/02/18</creationDate>
      <expireDate>1401/02/18</expireDate>
      <mainCardPAN></mainCardPAN>
      <creditLimit>500,000,000</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406961</fileNumber>
      <cardAccountState>15</cardAccountState>
      <macnaCode>1139</macnaCode>
      <creationDate>1398/01/17</creationDate>
      <expireDate>1399/01/17</expireDate>
      <mainCardPAN>5022296000001518</mainCardPAN>
      <creditLimit>100,000,000</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406968</fileNumber>
      <cardAccountState>12</cardAccountState>
      <macnaCode>i14793</macnaCode>
      <creationDate>1400/02/19</creationDate>
      <expireDate>1401/02/19</expireDate>
      <mainCardPAN></mainCardPAN>
      <creditLimit>500,000,000</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406966</fileNumber>
      <cardAccountState>15</cardAccountState>
      <macnaCode>i3379</macnaCode>
      <creationDate>1398/05/22</creationDate>
      <expireDate>1400/05/22</expireDate>
      <mainCardPAN>5022296300000152</mainCardPAN>
      <creditLimit>30,000,001</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406969</fileNumber>
      <cardAccountState>10</cardAccountState>
      <macnaCode>i14795</macnaCode>
      <creationDate>1400/02/19</creationDate>
      <expireDate>1401/02/19</expireDate>
      <mainCardPAN>5022295100002012</mainCardPAN>
      <creditLimit>500,000,000</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406963</fileNumber>
      <cardAccountState>9</cardAccountState>
      <macnaCode>1194</macnaCode>
      <creationDate>1398/01/19</creationDate>
      <expireDate>1399/01/19</expireDate>
      <mainCardPAN>5022296000001542</mainCardPAN>
      <creditLimit>30,000,001</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
    <com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
      <fileNumber>12406962</fileNumber>
      <cardAccountState>9</cardAccountState>
      <macnaCode>1181</macnaCode>
      <creationDate>1398/01/18</creationDate>
      <expireDate>1399/01/18</expireDate>
      <mainCardPAN>5022296000001534</mainCardPAN>
      <creditLimit>30,000,001</creditLimit>
    </com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO>
  </cardAccountVOS>
</com.fanap.ccms.valueobjects.service.response.cardaccount.CustomerCardAccountsResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NationalIdIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""4051805""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccount.CustomerCardAccountsResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <inputData>NationalId</inputData>
  <message>اطلاعات ورودي صحيح نیست</message>
  <coreRSCode></coreRSCode>
</com.fanap.ccms.valueobjects.service.response.cardaccount.CustomerCardAccountsResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("اطلاعات ورودي صحيح نیست", endpointResponse);
        }


        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
