using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetCustomerNumberByNationalId
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetCustomerNumberByNationalId.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestByExteraValue()
        {
            var nid = "120637947";
            var customerNumber = "10002";

            DispatcherMessage.SetExtraValue("NationalId", nid);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues>
                                                        <entry>
                                                          <string>customerNumber</string>
                                                          <string>{customerNumber}</string>
                                                        </entry>
                                                      </otherValues>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>22838</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:07.16.373</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:07.39.211</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerInformation")));
            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains($"CustomerNumber:{customerNumber}", response);
        }

        [Fact]
        public async Task Mediator_ValidRequestByBodybyte()
        {
            var nid = "120637947";
            var customerNumber = "10002";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""NationalId"":""" + nid + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues>
                                                        <entry>
                                                          <string>customerNumber</string>
                                                          <string>{customerNumber}</string>
                                                        </entry>
                                                      </otherValues>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>22838</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:07.16.373</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:07.39.211</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerInformation")));
            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains($"CustomerNumber:{customerNumber}", response);
        }

        [Fact]
        public async Task Mediator_InvalidNationalID()
        {
            var nid = "0794700179";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""NationalId"":""" + nid + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>CU_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>کد ملی مشتری نا معتبر است</errorMessage>
                                                      <responseTimeMillis>1887</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-16:56.52.729</requestDateTime>
                                                      <responseDateTime>1399/05/08-16:56.54.616</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerInformation")));
            Assert.Contains("RsCode:1673", response);
            Assert.Contains("IsSuccess:false", response);
        }

        [Fact]
        public async Task Mediator_GneralVo()
        {
            var nid = "0794700179";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""NationalId"":""" + nid + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>EXCEPTION</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>NumberFormatException while trying to cast sd to Long for customerNumber</errorMessage>
                                                      <responseTimeMillis>8658</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:23.38.339</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:23.46.997</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerInformation")));
            Assert.Contains("RsCode:0", response);
            Assert.Contains("IsSuccess:false", response);
        }

        [Fact]
        public async Task Mediator_BadRequestInflow()
        {
            var nid = "";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""NationalId"":""" + nid + @"""	                                                                  
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_BadRequestOutflow()
        {
            var nid = "2300942488";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""NationalId"":""" + nid + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO1>
                                                      <rsCode>EXCEPTION</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>NumberFormatException while trying to cast sd to Long for customerNumber</errorMessage>
                                                      <responseTimeMillis>8658</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:23.38.339</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:23.46.997</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO1>";

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
