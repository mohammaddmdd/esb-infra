using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CreateCustomerJob
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.CreateCustomerJob.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] { @"{""CustomerNumber"": 10010, ""JobType"": """", ""Description"": ""test""}"},
            new object[] { @"{""CustomerNumber"": """", ""JobType"": 18288800398, ""Description"": ""test""}"}
        };

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": 10010, ""JobType"": 18288800398, ""Description"": ""test""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <message>Done Successfully</message>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>18689</responseTimeMillis>
  <requestDateTime>1400/06/15-15:53.56.932</requestDateTime>
  <responseDateTime>1400/06/15-15:54.15.621</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": 10010, ""JobType"": 18288800372, ""Description"": """"}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شغل انتخاب شده تکراری می باشد</errorMessage>
  <responseTimeMillis>4649</responseTimeMillis>
  <requestDateTime>1400/06/15-15:57.45.877</requestDateTime>
  <responseDateTime>1400/06/15-15:57.50.526</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
