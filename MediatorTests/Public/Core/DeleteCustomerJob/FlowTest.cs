using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.DeleteCustomerJob
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.DeleteCustomerJob.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""CustomerNumber"":"""",""JobType"":""123456789""}"},
            new object[] { @"{""CustomerNumber"":""10092"",""JobType"":""""}"},
            new object[] { @"{""CustomerNumber"":""a"",""JobType"":""123456789""}"},
            new object[] { @"{""CustomerNumber"":""10092"",""JobType"":""b""}"},
           };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""10092"",""JobType"":""123456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                                                  <message>Done Successfully</message>
                                                  <rsCode>CU_01</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage></errorMessage>
                                                  <responseTimeMillis>39499</responseTimeMillis>
                                                  <requestDateTime>1400/06/10-15:31.15.204</requestDateTime>
                                                  <responseDateTime>1400/06/10-15:31.54.703</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1111"",""JobType"":""123456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                  <rsCode>CU_98</rsCode>
                  <transactionCode>-1</transactionCode>
                  <otherValues/>
                  <errorMessage>شماره مشتری معتبر نیست</errorMessage>
                  <responseTimeMillis>23758</responseTimeMillis>
                  <requestDateTime>1400/06/10-16:25.25.839</requestDateTime>
                  <responseDateTime>1400/06/10-16:25.49.597</responseDateTime>
                </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}

