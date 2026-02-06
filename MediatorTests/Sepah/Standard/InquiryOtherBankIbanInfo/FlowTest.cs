using Mediator.InquiryOtherBankIbanInfo;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.InquiryOtherBankIbanInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.InquiryOtherBankIbanInfo.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.InquiryOtherBankIbanInfo.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResponseModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Equal("1", result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsInValid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResponseModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Equal("0", result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO> <paymentCode>1</paymentCode> <paymentCodeValid>true</paymentCodeValid> <referenceNumber>refNum</referenceNumber> <requestedIban>IR420120020000004634821788</requestedIban> <accountNumber>1.2.3.4</accountNumber> <accountStatus>02</accountStatus> <paymentID>1</paymentID> <paymentIDValid>true</paymentIDValid> <accountComment>accountComment</accountComment> <errorCode>noerror</errorCode> <accountOwner> <com.fanap.business.deposit.ibanInquiry.AccountOwnerVO> <firstName>کاربر</firstName> <lastName>داتین</lastName> </com.fanap.business.deposit.ibanInquiry.AccountOwnerVO> </accountOwner> <rsCode>DE_01</rsCode> <transactionCode>-1</transactionCode> <otherValues/> <errorMessage></errorMessage> <responseTimeMillis>5007</responseTimeMillis> <requestDateTime>1400/08/03-15:59.33.858</requestDateTime> <responseDateTime>1400/08/03-15:59.38.865</responseDateTime> </com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO>";
            }

            private string GenerateUnSuccessResponse()
            {
                return @"<com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO>
  <paymentCode></paymentCode>
  <paymentCodeValid></paymentCodeValid>
  <referenceNumber></referenceNumber>
  <requestedIban></requestedIban>
  <accountNumber></accountNumber>
  <accountStatus></accountStatus>
  <paymentID></paymentID>
  <paymentIDValid></paymentIDValid>
  <accountComment></accountComment>
  <errorCode></errorCode>
  <accountOwner/>
  <rsCode>DE_25</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره شبا صحیح نیست</errorMessage>
  <responseTimeMillis>39905</responseTimeMillis>
  <requestDateTime>1400/08/03-15:57.42.347</requestDateTime>
  <responseDateTime>1400/08/03-15:58.22.252</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO>";
            }
            #endregion
        }
    }
}
