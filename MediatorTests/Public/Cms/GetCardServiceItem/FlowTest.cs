using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Cms.GetCardServiceItem.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardServiceItem
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.GetCardServiceItem.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.GetCardServiceItem.Mediator>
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
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseInValidCard();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenCardIsInCorrect_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseForInCorrectCard(); ;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            
            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.CardServiceTransactionLimitList>
  <rsCode>Success</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <cardServices class=""vector"">
    <com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
      <id>3040534259497</id>
      <amountOrCount>1000</amountOrCount>
      <cycleCount>1</cycleCount>
      <currencyDesc>ريال</currencyDesc>
      <valueOfOnUs>1000</valueOfOnUs>
      <cycle>2</cycle>
      <currency>364</currency>
      <type>7</type>
      <ifxTypeFilters>6-</ifxTypeFilters>
      <terminalTypeFilters>0-</terminalTypeFilters>
      <applyTransactionFilter>false</applyTransactionFilter>
    </com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
    <com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
      <id>3040534259531</id>
      <amountOrCount>20000</amountOrCount>
      <cycleCount>1</cycleCount>
      <currencyDesc>ريال</currencyDesc>
      <valueOfOnUs>20000</valueOfOnUs>
      <cycle>3</cycle>
      <currency>364</currency>
      <type>7</type>
      <ifxTypeFilters>52-</ifxTypeFilters>
      <terminalTypeFilters>1-2-</terminalTypeFilters>
      <applyTransactionFilter>false</applyTransactionFilter>
    </com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
    <com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
      <id>3040534259553</id>
      <amountOrCount>3000</amountOrCount>
      <cycleCount>1</cycleCount>
      <currencyDesc>ريال</currencyDesc>
      <valueOfOnUs>3000</valueOfOnUs>
      <cycle>3</cycle>
      <currency>364</currency>
      <type>7</type>
      <ifxTypeFilters>54-242-94-</ifxTypeFilters>
      <terminalTypeFilters>4-1-0-</terminalTypeFilters>
      <applyTransactionFilter>false</applyTransactionFilter>
    </com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO>
  </cardServices>
</com.fanap.cms.service.valueobjects.CardServiceTransactionLimitList>";
            }
            private string GenerateUnSuccessResponseForInCorrectCard()
            {
                return @"<com.fanap.cms.service.valueobjects.CardServiceTransactionLimitList>
  <rsCode>BusinessException</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>شماره کارت نامعتبر است</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.CardServiceTransactionLimitList>";
            }
            private string GenerateUnSuccessResponseInValidCard()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
  <rsCode>BusinessException</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>General</inputData>
  <message>اطلاعات ورودي صحيح نیست</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            #endregion
        }
    }
}
