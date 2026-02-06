using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.GetRealCustomerShahkarByNumber
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.GetRealCustomerShahkarByNumber.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CustomerNumber"":"""",""CellPhoneNumber"":""""}"},
            new object[] {@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""""}"},
            new object[] {@"{""CustomerNumber"":"""",""CellPhoneNumber"":""09124452724""}"},
            new object[] {@"{""CustomerNumber"":""a"",""CellPhoneNumber"":""09124452724""}"},
            new object[] {@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""a""}"},
            new object[] {@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""9152724""}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""274221"",""CellPhoneNumber"":""09124452724""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.RealCustomerShahkarInquiryVO>
  <shahkarInquiryId>054320210823165426279884</shahkarInquiryId>
  <cellPhoneNumber>09124452724</cellPhoneNumber>
  <customerNumber>274221</customerNumber>
  <message>درخواست با موفقیت ثبت شد</message>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>128702</responseTimeMillis>
  <requestDateTime>1400/06/01-16:51.14.819</requestDateTime>
  <responseDateTime>1400/06/01-16:53.23.522</responseDateTime>
</com.fanap.business.customer.valueobjects.RealCustomerShahkarInquiryVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenCustomerNumberIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""274227"",""CellPhoneNumber"":""09124452724""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.RealCustomerShahkarInquiryVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری ارسالی مربوط به مشتری حقیقی نمیباشد.
شماره مشتری ارسالی مربوط به مشتری حقیقی نمیباشد.</errorMessage>
  <responseTimeMillis>6802</responseTimeMillis>
  <requestDateTime>1400/06/03-17:31.43.201</requestDateTime>
  <responseDateTime>1400/06/03-17:31.50.003</responseDateTime>
</com.fanap.business.customer.valueobjects.RealCustomerShahkarInquiryVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1673", endpointResponse);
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
