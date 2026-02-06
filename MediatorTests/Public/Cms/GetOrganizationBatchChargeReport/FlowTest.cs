using Mediator.In.Cms.GetOrganizationBatchChargeReport.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetOrganizationBatchChargeReport
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.GetOrganizationBatchChargeReport.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowDataByModel), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidDataByModel_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowDataByString), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidDataByString_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.GetOrganizationBatchChargeReport.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<EsbResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Theory]
            [MemberData(nameof(DataGenerator.UnSuccessCmsResponseOutFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess(object inputReq)
            {
                DispatcherMessage.EndPointResponse = inputReq.ToString();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<EsbResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region CMS response
            private string GenerateSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <batchChargeList>
    <com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
      <batchId>61707706</batchId>
      <totalAmount>844747.0</totalAmount>
      <applyDate>1399/02/01</applyDate>
      <applyTime>20:42:27</applyTime>
      <accountNumber>1.1051.13542.7</accountNumber>
      <accountTypeDesc>1.1051.13542.7</accountTypeDesc>
    </com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
    <com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
      <batchId>61707734</batchId>
      <totalAmount>300.0</totalAmount>
      <applyDate>1399/02/04</applyDate>
      <applyTime>20:53:42</applyTime>
      <accountNumber>1.1051.13542.7</accountNumber>
      <accountTypeDesc>1.1051.13542.7</accountTypeDesc>
    </com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
    <com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
      <batchId>61707857</batchId>
      <totalAmount>982547.0</totalAmount>
      <applyDate>1399/03/01</applyDate>
      <applyTime>21:09:37</applyTime>
      <accountNumber>1.1051.13542.7</accountNumber>
      <accountTypeDesc>1.1051.13542.7</accountTypeDesc>
    </com.fanap.cms.service.valueobjects.OrganizationBatchCharge>
  </batchChargeList>
  <organizationName>سود ماه شمار فريبا 5</organizationName>
</com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>";
            }
            #endregion
        }
    }
}
