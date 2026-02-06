using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetOrganizations
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetOrganizations.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[] {@"{""FirstResult"":"",""MaxResult"":""}"},
            new object[] {@"{""FirstResult"":0,""MaxResult"":""}"},
            new object[] {@"{""FirstResult"":"",""MaxResult"":1}"},
            new object[] {@"{""FirstResult"":""a"",""MaxResult"":0}"},
            new object[] {@"{""FirstResult"":0,""MaxResult"":""a""}"},
            new object[] {@"{""FirstResult"":0,""MaxResult"":1,""OrganizationCode"":""zz""}"}
        };

        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""OrganizationCode"": ""25"",
    ""CustomerNumber"": ""11566"",
    ""OrganizationName"": ""موسسه بن کارت - نسيم"",
    ""FirstResult"": 0,
    ""MaxResult"": 1
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ListOfOrganizationAccountsVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <organizationAccountsVOList class=""vector"">
    <com.fanap.cms.service.valueobjects.OrganizationAccountsVO>
      <accounts>
        <com.fanap.cms.service.valueobjects.OrganizationAccount>
          <accountNumber>202.1051.11566.1</accountNumber>
          <accountDesc>202.1051.11566.1</accountDesc>
        </com.fanap.cms.service.valueobjects.OrganizationAccount>
        <com.fanap.cms.service.valueobjects.OrganizationAccount>
          <accountNumber>103.26.10504.1</accountNumber>
          <accountDesc>103.26.10504.1</accountDesc>
        </com.fanap.cms.service.valueobjects.OrganizationAccount>
      </accounts>
      <organizationName>موسسه بن کارت - نسيم</organizationName>
      <customerNumber>11566</customerNumber>
      <organizationCode>25</organizationCode>
      <organizationState>1</organizationState>
    </com.fanap.cms.service.valueobjects.OrganizationAccountsVO>
  </organizationAccountsVOList>
</com.fanap.cms.service.valueobjects.ListOfOrganizationAccountsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenCustomerNumberIsWrong_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""FirstResult"":0,""MaxResult"":1,""OrganizationCode"":25,""CustomerNumber"":""115z"",""OrganizationName"":""موسسه بن کارت - نسيم""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ListOfOrganizationAccountsVO>
  <rsCode>InvalidInputData</rsCode>
  <inputData>CustomerNumber</inputData>
  <message>شماره مشتري وارد شده صحيح نيست</message>
  <coreRSCode></coreRSCode>
  <organizationAccountsVOList/>
</com.fanap.cms.service.valueobjects.ListOfOrganizationAccountsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("شماره مشتري وارد شده صحيح نيست", endpointResponse);
        }

        [Theory]
        [MemberData(nameof(InvalidData))]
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
