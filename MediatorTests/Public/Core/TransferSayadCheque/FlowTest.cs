using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.TransferSayadCheque.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.TransferSayadCheque
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.TransferSayadCheque.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.TransferSayadCheque.Mediator>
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
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                         <rsCode>CHQ_1</rsCode> <transactionCode>-1</transactionCode> <otherValues/>
                        <errorMessage>عملیات ثبت واگذاری با موفقیت انجام شد.</errorMessage>
                        <responseTimeMillis>12262</responseTimeMillis>
                        <requestDateTime>1400/10/01-11:26.21.772</requestDateTime> <responseDateTime>1400/10/01-11:26.34.034</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO> <rsCode>CHQ-101</rsCode> 
                        <transactionCode>-1</transactionCode> <otherValues/> 
                        <errorMessage>تصویر ظهر چک معتبر نمیباشد.</errorMessage>
                        <responseTimeMillis>4259</responseTimeMillis> <requestDateTime>1400/09/30-13:01.34.184</requestDateTime> 
                        <responseDateTime>1400/09/30-13:01.38.443</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
