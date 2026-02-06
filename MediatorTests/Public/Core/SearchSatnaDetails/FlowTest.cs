using Mediator.In.Core.SearchSatnaDetails.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchSatnaDetails
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchSatnaDetails.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchSatnaDetails.Mediator>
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
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess()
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
                return @"<com.fanap.business.satna.valueobjects.C2CReturnVOs>
                                <c2CReturnVOList>
                                  <com.fanap.business.satna.valueobjects.C2CReturnVO>
                                    <senderReturnDepositNumber>1.20.10504.1</senderReturnDepositNumber>
                                    <senderCustomerNumber>2305</senderCustomerNumber>
                                    <senderName>Ø§ÙƒØ¨Ø±</senderName>
                                    <senderLastName>ÙŠÙˆØ³Ù Ø²Ø§Ø¯Ù‡ Ø¬Ù‡Ø±Ù…ÙŠ</senderLastName>
                                    <cost>11</cost>
                                    <recieverName>1</recieverName>
                                    <recieverLastName>1</recieverLastName>
                                    <destBankName>ØªÙˆØ³Ø¹Ù‡ ØªØ¹Ø§ÙˆÙ†</destBankName>
                                    <destBranchName></destBranchName>
                                    <recieverDepositNumber>IR530220170001010000464001</recieverDepositNumber>
                                    <userReferenceNumber>140007140571230377</userReferenceNumber>
                                    <referenceNumber>0007140571230377</referenceNumber>
                                    <creationTime>16:32:43</creationTime>
                                    <creationDate>1400/07/14</creationDate>
                                    <userName>Ù…Ø¯ÙŠØ± Ø³ÙŠØ³ØªÙ…</userName>
                                    <statusCode>REGISTERED_IN_BRANCH</statusCode>
                                    <statusValue>Ø«Ø¨Øª Ø´Ø¯Ù‡ Ø¯Ø± Ø´Ø¹Ø¨Ù‡</statusValue>
                                    <transactionChannelType>TELLER</transactionChannelType>
                                    <transactionNumber>10.20.11.152:8080$692_1633525362842_admin_10.20.151.81_1</transactionNumber>
                                    <documentNumber>1-1400-1-IRR-2837940</documentNumber>
                                    <senderDepositNumber>1.20.10504.1</senderDepositNumber>
                                    <dueDate>1400/07/14</dueDate>
                                    <senderIban>IR100570000102000010504001</senderIban>
                                    <rsCode>SATNA_01</rsCode>
                                    <transactionCode>-1</transactionCode>
                                    <otherValues/>
                                    <errorMessage></errorMessage>
                                    <responseTimeMillis>0</responseTimeMillis>
                                    <requestId></requestId>
                                  </com.fanap.business.satna.valueobjects.C2CReturnVO>
                                  <com.fanap.business.satna.valueobjects.C2CReturnVO>
                                    <senderReturnDepositNumber>1.20.10504.1</senderReturnDepositNumber>
                                    <senderCustomerNumber>2305</senderCustomerNumber>
                                    <senderName>Ø§ÙƒØ¨Ø±</senderName>
                                    <senderLastName>ÙŠÙˆØ³Ù Ø²Ø§Ø¯Ù‡ Ø¬Ù‡Ø±Ù…ÙŠ</senderLastName>
                                    <cost>11</cost>
                                    <recieverName>1</recieverName>
                                    <recieverLastName>1</recieverLastName>
                                    <destBankName>ØªÙˆØ³Ø¹Ù‡ ØªØ¹Ø§ÙˆÙ†</destBankName>
                                    <destBranchName></destBranchName>
                                    <recieverDepositNumber>IR530220170001010000464001</recieverDepositNumber>
                                    <userReferenceNumber>140007140571230370</userReferenceNumber>
                                    <referenceNumber>0007140571230370</referenceNumber>
                                    <creationTime>16:17:08</creationTime>
                                    <creationDate>1400/07/14</creationDate>
                                    <userName>Ù…Ø¯ÙŠØ± Ø³ÙŠØ³ØªÙ…</userName>
                                    <statusCode>REGISTERED_IN_BRANCH</statusCode>
                                    <statusValue>Ø«Ø¨Øª Ø´Ø¯Ù‡ Ø¯Ø± Ø´Ø¹Ø¨Ù‡</statusValue>
                                    <transactionChannelType>TELLER</transactionChannelType>
                                    <transactionNumber>10.20.11.152:8080$677_1633524427694_admin_10.20.151.81_1</transactionNumber>
                                    <documentNumber>1-1400-1-IRR-2837938</documentNumber>
                                    <senderDepositNumber>1.20.10504.1</senderDepositNumber>
                                    <dueDate>1400/07/14</dueDate>
                                    <senderIban>IR100570000102000010504001</senderIban>
                                    <rsCode>SATNA_01</rsCode>
                                    <transactionCode>-1</transactionCode>
                                    <otherValues/>
                                    <errorMessage></errorMessage>
                                    <responseTimeMillis>0</responseTimeMillis>
                                    <requestId></requestId>
                                  </com.fanap.business.satna.valueobjects.C2CReturnVO>
                                </c2CReturnVOList>
                                <count>2</count>
                                <rsCode>SATNA_01</rsCode>
                                <transactionCode></transactionCode>
                                <otherValues/>
                                <errorMessage></errorMessage>
                                <responseTimeMillis>3947</responseTimeMillis>
                                <requestDateTime>1400/07/17-15:49.02.444</requestDateTime>
                                <responseDateTime>1400/07/17-15:49.06.391</responseDateTime>
                                </com.fanap.business.satna.valueobjects.C2CReturnVOs>
                                ";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>GE_100</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>unsuccessful parsing file = null, with message =  : markup not allowed inside attribute value - illegal &lt;  (position: TEXT seen ...arch-c2c-messages&quot; transactionId=&quot;&gt;\r\n                            &lt;... @5:30) 
                        ---- Debugging information ----
                        path                : /list/usecases 
                        message             :  : markup not allowed inside attribute value - illegal &lt;  (position: TEXT seen ...arch-c2c-messages&quot; transactionId=&quot;&gt;\r\n                            &lt;... @5:30)  
                        required-type       : java.util.ArrayList 
                        line number         : 5 
                        cause-message       :  : markup not allowed inside attribute value - illegal &lt;  (position: TEXT seen ...arch-c2c-messages&quot; transactionId=&quot;&gt;\r\n                            &lt;... @5:30)  
                        class               : java.util.List 
                        cause-exception     : com.thoughtworks.xstream.io.StreamException 
                        -------------------------------</errorMessage>
                          <responseTimeMillis>62</responseTimeMillis>
                          <requestDateTime>1400/07/17-16:09.48.463</requestDateTime>
                          <responseDateTime>1400/07/17-16:09.48.525</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.GeneralVO>";
            }
            #endregion
        }
    }
}
