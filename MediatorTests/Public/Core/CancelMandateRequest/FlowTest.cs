using Mediator.In.Core.ViewMandateInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CancelMandateRequest
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.CancelMandateRequest.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.CancelMandateRequest.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        #region PrivateMethods
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.CancelMandateServiceVO>
                      <mandateRequestId>0009875553</mandateRequestId>
                      <cancelReason>خارج از گردش کاری</cancelReason>
                      <cancelReasonDescription>6</cancelReasonDescription>
                      <state>لغو شده</state>
                      <rsCode>DD_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>1700</responseTimeMillis>
                      <requestDateTime>1399/07/12-15:54.33.970</requestDateTime>
                      <responseDateTime>1399/07/12-15:54.35.670</responseDateTime>
                    </com.fanap.business.report.valueobjects.directdebit.CancelMandateServiceVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.CancelMandateServiceVO>
                      <rsCode>DD_101</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>با توجه به تغییرات روی وضعیت مجوز، امکان لغو آن وجود ندارد</errorMessage>
                      <responseTimeMillis>2366</responseTimeMillis>
                      <requestDateTime>1400/11/06-16:45.18.378</requestDateTime>
                      <responseDateTime>1400/11/06-16:45.20.744</responseDateTime>
                    </com.fanap.business.report.valueobjects.directdebit.CancelMandateServiceVO>";
        }
        #endregion
    }
}
