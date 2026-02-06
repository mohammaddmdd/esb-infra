using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Core.CreateForeignRealCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CreateForeignRealCustomer.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""NationalCode"":3000058929,""Nationality"":""AFG"",""CellPhoneNumber"":""09128695120"",""PostalCode"":""1234567890""}"},
            new object[] {@"{""NationalCode"":""3000058929"",""Nationality"":""AFG"",""CellPhoneNumber"":09128695120,""PostalCode"":""1234567890""}"},
            new object[] {@"{""NationalCode"":""3000058929"",""Nationality"":""AFG"",""CellPhoneNumber"":""09128695120"",""PostalCode"":1234567890}"},
            new object[] {@"{""NationalCode"":""3000058929"",""Nationality"":""AFG"",""CellPhoneNumber"":""12128695120"",""PostalCode"":""1234567890""}"},

        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""3000058929"",""Nationality"":""AFG"",""CellPhoneNumber"":""09128695120"",""PostalCode"":""1234567890""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.customer.valueobjects.SearchCustomerVO>
  <customerNumber>158125</customerNumber>
  <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
  <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>5128</responseTimeMillis>
  <requestDateTime>1399/12/17-14:30.47.234</requestDateTime>
  <responseDateTime>1399/12/17-14:30.52.362</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""300005899"",""Nationality"":""AFG"",""CellPhoneNumber"":""09128695120"",""PostalCode"":""1234567890""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>EXCEPTION</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>کد ملی مشتری صحیح نمی باشد</errorMessage>
  <responseTimeMillis>31398</responseTimeMillis>
  <requestDateTime>1399/12/09-17:56.55.574</requestDateTime>
  <responseDateTime>1399/12/09-17:57.26.972</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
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
