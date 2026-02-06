using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Cms.GetCardAllDepositNumber.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardAllDepositNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.GetCardAllDepositNumber.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.GetCardAllDepositNumber.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenCardIsInValid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWithInvalidInputDataRsCode();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1675, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenCardIsInCorrect_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessWithUnsupportedServiceRsCode();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.CardDepositsVO>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <mainDepositNumber>202.9898.117117.3</mainDepositNumber>
  <subsidiaryAccountNumbers>
    <string>202.9897.117117.1</string>
    <string>202.9897.117117.2</string>
  </subsidiaryAccountNumbers>
</com.fanap.cms.service.valueobjects.CardDepositsVO>";
            }
            private string GenerateUnSuccessResponseWithInvalidInputDataRsCode()
            {
                return @"<com.fanap.cms.service.valueobjects.CardDepositsVO>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>CardPAN</inputData>
  <message>شماره کارت نامعتبر است</message>
  <coreRSCode></coreRSCode>
  <mainDepositNumber></mainDepositNumber>
  <subsidiaryAccountNumbers/>
</com.fanap.cms.service.valueobjects.CardDepositsVO>";
            }
            private string GenerateUnSuccessWithUnsupportedServiceRsCode()
            {
                return @"<com.fanap.cms.service.valueobjects.CardDepositsVO>
  <rsCode>UnsupportedService</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>CardPAN</inputData>
  <message>استفاده از سرويس برای کارت پیش پرداخته مجاز نیست</message>
  <coreRSCode></coreRSCode>
  <mainDepositNumber></mainDepositNumber>
  <subsidiaryAccountNumbers/>
</com.fanap.cms.service.valueobjects.CardDepositsVO>";
            }
            #endregion
        }
    }
}
