using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.CreateIdentificationDoc
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.CreateIdentificationDoc.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""CustomerNumber"":"""",""IdentificationType"":""18288800222"",""Signature"":""iVBORw0K""}"},
            new object[] { @"{""CustomerNumber"":""10006"",""IdentificationType"":"""",""Signature"":""iVBORw0K""}"},
            new object[] { @"{""CustomerNumber"":""10006"",""IdentificationType"":""18288800222"",""Signature"":""""}"},
            new object[] { @"{""CustomerNumber"":""aa"",""IdentificationType"":""18288800222"",""Signature"":""iVBORw0K""}"},
            new object[] { @"{""CustomerNumber"":""10006"",""IdentificationType"":""aa"",""Signature"":""iVBORw0K""}"},

        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyAndIncorrectData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1"",""IdentificationType"":""18288800222"",""Signature"":""iVBORw0K""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                     <rsCode>EXCEPTION</rsCode>
                                                     <transactionCode>-1</transactionCode>
                                                     <otherValues/>
                                                     <errorMessage>Could not use default value for primitive: [name = signature, Type = String, reqParam = signature] {valueRequired = true} in {sequence = create-identification-docs-to-customer-for-service, event = starter, page = start}</errorMessage>
                                                     <responseTimeMillis>36781</responseTimeMillis>
                                                     <requestDateTime>1400/06/21-15:37.16.970</requestDateTime>
                                                     <responseDateTime>1400/06/21-15:37.53.751</responseDateTime>
                                                   </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""10006"",""IdentificationType"":""18288800222"",""Signature"":""iVBORw0K""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.CustomerDocsVO>
                                                      <customerNumber>100</customerNumber>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>36250</responseTimeMillis>
                                                      <requestDateTime>1400/06/21-15:03.41.065</requestDateTime>
                                                      <responseDateTime>1400/06/21-15:04.17.315</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.CustomerDocsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithInvalidCustomerNumber_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""1000"",""IdentificationType"":""18288800222"",""Signature"":""iVBORw0K""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.CustomerDocsVO>
                                                    <rsCode>CU_98</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage>شماره مشتری نا معتبر است.</errorMessage>
                                                    <responseTimeMillis>14976</responseTimeMillis>
                                                    <requestDateTime>1400/06/28-11:02.00.283</requestDateTime>
                                                    <responseDateTime>1400/06/28-11:02.15.259</responseDateTime>
                                                  </com.fanap.business.customer.valueobjects.CustomerDocsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
