using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.UpdateCustomerCellphoneAndVerifiedStatus
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.UpdateCustomerCellphoneAndVerifiedStatus.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""CustomerNumber"":"""",""CellPhoneNumber"":""09124452724""}"},
            new object[] { @"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""""}"},
            new object[] { @"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""09124452724444444""}"},
            new object[] { @"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""a9124452724""}"},
            new object[] { @"{""CustomerNumber"":""a274221"",""CellPhoneNumber"":""09124452724""}"},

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
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""09124452724""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                                                  <rsCode>CU_98</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage>بروز خطا در زیر سیستم سپرده(کد تایید نامعتبر است.)</errorMessage>
                                                  <responseTimeMillis>3978</responseTimeMillis>
                                                  <requestDateTime>1400/06/03-18:38.44.229</requestDateTime>
                                                  <responseDateTime>1400/06/03-18:38.48.207</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""09124452724""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>
                                                      <message>تغییر شماره تلفن همراه با موفقیت انجام شد.</message>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>126089</responseTimeMillis>
                                                      <requestDateTime>1400/06/01-18:33.11.758</requestDateTime>
                                                      <responseDateTime>1400/06/01-18:35.17.847</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.ReturnMessageForEsbService>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
