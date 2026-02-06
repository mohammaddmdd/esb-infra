using Mediator.In.Core.SearchPayaDetails.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchPayaDetails
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchPayaDetails.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchPayaDetails.Mediator>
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
            public async Task Mediator_WhenRecordNotFound()
            {
                DispatcherMessage.EndPointResponse = GenerateRecordNotFoundCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1122, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                            <achDetailsVOS>
                              <com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
                              <endNew>9809230572480005</endNew>
                              <destBankName>test</destBankName>
                              <destBankCode>test</destBankCode>
                              <execDate>1398/10/09</execDate>
                              <amount>22</amount>
                              <accsheb>IR530220170001010000464001</accsheb>
                              <bank>TTBIIRTHXXX</bank>
                              <branch>1</branch>
                              <state>sent</state>
                              <newFormatState>ACH_CT_WRITTEN_IN_FILE_STATE(Ù†ÙˆØ´ØªÙ‡ Ø´Ø¯Ù‡ Ø¯Ø± ÙØ§ÛŒÙ„)</newFormatState>
                              <srcComment>Ø¨Ø§Ø¨Øª Ù‚Ø¨ÙˆØ¶ ÙØ±ÙˆØ±Ø¯ÙŠÙ† 22</srcComment>
                              <datetime>1398/09/23-16:23.15.346</datetime>
                              <acc>1.10.2010.2</acc>
                              <sheb>IR020570000101000002010002</sheb>
                              <accname>Ø§Ù„Ù‡Ø§Ù… Ø®Ø¯Ø§Ø¨Ù†Ø¯Ù‡ Ù„Ùˆ</accname>
                              <branchId>0</branchId>
                            </com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
                            <com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
                              <destBankName>test</destBankName>
                              <destBankCode>test</destBankCode>
                              <endNew>9807070572915059</endNew>
                              <execDate>1398/07/07</execDate>
                              <amount>10</amount>
                              <accsheb>IR450570000101000002010004</accsheb>
                              <bank>BKBPIRT0XXX</bank>
                              <branch>1</branch>
                              <state></state>
                              <newFormatState>ACH_CT_INTERNAL_REGISTER_STATE(Ø«Ø¨Øª Ø´Ø¯Ù‡ Ø¯Ø§Ø®Ù„ÛŒ)</newFormatState>
                              <srcComment>Ø¨Ø§Ø¨Øª Ù‚Ø¨ÙˆØ¶ ÙØ±ÙˆØ±Ø¯ÙŠÙ† 95</srcComment>
                              <datetime>1398/07/07-10:16.57.356</datetime>
                              <acc>1.10.2010.2</acc>
                              <sheb>IR020570000101000002010002</sheb>
                              <accname>Ø§Ù„Ù‡Ø§Ù… Ø®Ø¯Ø§Ø¨Ù†Ø¯Ù‡ Ù„Ùˆ</accname>
                              <branchId>0</branchId>
                            </com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
                              </achDetailsVOS>
                              <rsCode>ACH_01</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>51917</responseTimeMillis>
                              <requestDateTime>1400/07/20-12:09.39.378</requestDateTime>
                              <responseDateTime>1400/07/20-12:10.31.295</responseDateTime>
                            </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";

        }
        private static string GenerateRecordNotFoundCoreResponse()
        {
            return @"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                     <achDetailsVOS/>
                      <rsCode>ACH_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>21232</responseTimeMillis>
                      <requestDateTime>1400/07/20-19:48.43.616</requestDateTime>
                      <responseDateTime>1400/07/20-19:49.04.848</responseDateTime>
                    </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }
    }
}
