using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.Core.InquiryInternalCheque.Models;
using Newtonsoft.Json;

namespace MediatorTests.Public.Core.InquiryInternalCheque
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.InquiryInternalCheque.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.InquiryInternalCheque.Mediator>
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
            public async Task Mediator_WhenDataIsInValid_RerurnUnSuccess()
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
                return @"<com.fanap.business.deposit.valueobjects.cheque.InquiryPichakChequeService>
                              <seri>1500</seri>
                              <serial>001030</serial>
                              <chequeOwnerCustomerVOList>
                                <com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                                  <name>هديه سادات</name>
                                  <lastName>خسروي</lastName>
                                  <idType>1</idType>
                                  <identificationCode>0079863442</identificationCode>
                                  <shahabCode>1000000079863447</shahabCode>
                                </com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                                <com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                                  <name>سفارتخانه دانمارک</name>
                                  <lastName>سفارتخانه دانمارک</lastName>
                                  <idType>4</idType>
                                  <identificationCode>0001444785</identificationCode>
                                  <shahabCode>4000000014447851</shahabCode>
                                </com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                                <com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                                  <name>بانک سپه واقعي--توروخدا دس نزن</name>
                                  <lastName>بانک سپه واقعي--توروخدا دس نزن</lastName>
                                  <idType>2</idType>
                                  <identificationCode>10862064732</identificationCode>
                                  <shahabCode>2000010862064736</shahabCode>
                                </com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO>
                              </chequeOwnerCustomerVOList>
                              <rsCode>CHQ_1</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>23792</responseTimeMillis>
                              <requestDateTime>1400/12/16-11:24.40.793</requestDateTime>
                              <responseDateTime>1400/12/16-11:25.04.585</responseDateTime>
                            </com.fanap.business.deposit.valueobjects.cheque.InquiryPichakChequeService>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.cheque.InquiryPichakChequeService>
                          <rsCode>CHQ_201</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage>شناسه ملی وارد شده با هیچکدام از صاحبان سپرده و امضا مطابقت ندارد</errorMessage>
                          <responseTimeMillis>24878</responseTimeMillis>
                          <requestDateTime>1400/12/16-13:22.12.967</requestDateTime>
                          <responseDateTime>1400/12/16-13:22.37.845</responseDateTime>
                        </com.fanap.business.deposit.valueobjects.cheque.InquiryPichakChequeService>";
            }
            #endregion
        }
    }
}
