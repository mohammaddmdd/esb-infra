using Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetOrganizationBatchChargeDescriptions
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeDescReport>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <bonCardChargeDescVOList>
    <com.fanap.cms.service.valueobjects.OrganizationBonCardChargeDescVO>
      <id>61707751</id>
      <amount>300.0</amount>
      <personnelCode>99990002</personnelCode>
      <routingAccountTypeId>61707469</routingAccountTypeId>
      <cardPAN>5022294700001987</cardPAN>
      <reversed>false</reversed>
      <date class=""sql-timestamp"">2020-04-23 16:23:42.999</date>
        <openToBuy> 300.0 </openToBuy>
        <trxNumber> 0.0.0.0:8080$218365_1609521832668_99990002_10.20.12.13_995 </trxNumber>
         </com.fanap.cms.service.valueobjects.OrganizationBonCardChargeDescVO>
       </bonCardChargeDescVOList>
       <organizationName> سود ماه شمار فريبا 5 </organizationName>
          <routingAccountTypeId> 61707469 </routingAccountTypeId>
        </com.fanap.cms.service.valueobjects.OrganizationBatchChargeDescReport>";
            }
            private string GenerateUnSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeDescReport>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>CustomerNumber</inputData>
  <message>شماره مشتري نامعتبر است</message>
  <coreRSCode></coreRSCode>
  <bonCardChargeDescVOList/>
</com.fanap.cms.service.valueobjects.OrganizationBatchChargeDescReport>";
            }
            #endregion
        }
    }
}
