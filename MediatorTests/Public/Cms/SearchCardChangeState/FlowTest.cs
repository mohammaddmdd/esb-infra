using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.Cms.SearchCardChangeState.Models;

namespace MediatorTests.Public.Cms.SearchCardChangeState
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.SearchCardChangeState.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.SearchCardChangeState.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenCardNumberInvalid_ReturnRsCode1651()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenInvalidCardNumber(); ;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.CardStateReportListVO>
    <rsCode>Success</rsCode>
    <serviceRsCode>1</serviceRsCode>
    <serviceRsCodeString>Success</serviceRsCodeString>
    <inputData>General</inputData>
    <message>عمليات با موفقيت انجام شد</message>
    <coreRSCode></coreRSCode>
    <cardStateReportVOService>
        <com.fanap.cms.service.valueobjects.CardStateReportVOService>
            <cardPAN>5022295400002274</cardPAN>
            <personnelUid>99990002</personnelUid>
            <applyDate>1401/01/16</applyDate>
            <applyTime>11:33:28</applyTime>
            <nextState>1</nextState>
            <nextStateCaption>فعال</nextStateCaption>
            <prevStateCaption></prevStateCaption>
            <changeStateCause>10</changeStateCause>
            <changeStateCauseCaption>صدور کارت</changeStateCauseCaption>
            <personnelName>مدير سيستم مدير سيستم</personnelName>
        </com.fanap.cms.service.valueobjects.CardStateReportVOService>
    </cardStateReportVOService>
</com.fanap.cms.service.valueobjects.CardStateReportListVO>";
            }

            private string GenerateUnSuccessResponseWhenInvalidCardNumber()
            {
                return @"<com.fanap.cms.service.valueobjects.CardStateReportListVO>
    <rsCode>BusinessException</rsCode>
    <serviceRsCode>1</serviceRsCode>
    <serviceRsCodeString>Success</serviceRsCodeString>
    <inputData>General</inputData>
    <message>کارت يافت نشد : شماره کارت = 5022295400002271</message>
    <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.CardStateReportListVO>";
            }
            #endregion
        }
    }
}
