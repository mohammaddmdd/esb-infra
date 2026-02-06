using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.AddActivitySubject
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.AddActivitySubject.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CustomerNumber"":"""",""ActivitySubjectTypes"":""18616979024""}"},
            new object[] {@"{""CustomerNumber"":""273145"",""ActivitySubjectTypes"":""""}"},
            new object[] {@"{""CustomerNumber"":""a"",""ActivitySubjectTypes"":""18616979024""}"},
            new object[] {@"{""CustomerNumber"":""273145"",""ActivitySubjectTypes"":""a""}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""273145"",""ActivitySubjectTypes"":""18616979024""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <message>Done Successfully</message>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>4649</responseTimeMillis>
  <requestDateTime>1400/06/14-15:17.29.495</requestDateTime>
  <responseDateTime>1400/06/14-15:17.34.144</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        

        [Fact]
        public async Task Mediator_WhenCustomerNumberIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1"",""ActivitySubjectTypes"":""18616979024""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری نا معتبر است.</errorMessage>
  <responseTimeMillis>14976</responseTimeMillis>
  <requestDateTime>1400/06/28-11:02.00.283</requestDateTime>
  <responseDateTime>1400/06/28-11:02.15.259</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("شماره مشتری نا معتبر است", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenActivitySubjectIsDuplicate_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""273145"",""ActivitySubjectTypes"":""18616979024""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>موضوع فعالیت انتخاب شده تکراری می باشد</errorMessage>
  <responseTimeMillis>4399</responseTimeMillis>
  <requestDateTime>1400/06/28-11:09.04.244</requestDateTime>
  <responseDateTime>1400/06/28-11:09.08.643</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("موضوع فعالیت انتخاب شده تکراری می باشد", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenActivitySubjectIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""273145"",""ActivitySubjectTypes"":""1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>No row with the given identifier exists: [com.fanap.domain.shared.CategoryElement#1]</errorMessage>
  <responseTimeMillis>3791</responseTimeMillis>
  <requestDateTime>1400/06/28-11:07.12.564</requestDateTime>
  <responseDateTime>1400/06/28-11:07.16.355</responseDateTime>
</com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("No row with the given identifier exists", endpointResponse);
        }


        [Theory]
        [MemberData(nameof(invalidDatas))]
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
