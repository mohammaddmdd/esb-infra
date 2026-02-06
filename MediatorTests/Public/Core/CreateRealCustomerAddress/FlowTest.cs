using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CreateRealCustomerAddress
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CreateRealCustomerAddress.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""1472583698"", 
                                ""CustomerNumber"":""42227"" , 
                                ""PhoneNo"" : ""33367082"" , 
                                ""AddressType"":""محل کار"",
                                ""ProvinceCode"":""تهران"",
                                ""CityCode"":""تهران"",
                                ""Street"":""ولیعصر"",	
                                ""Alley"":""بهشت"",	
                                ""Plaque"":20,	
                                ""floor"":2,	
                                ""Unit"":3
                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>
                              <status>1</status>
                              <message>Done Successfully</message>
                              <rsCode>CU_01</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>24524</responseTimeMillis>
                              <requestDateTime>1399/04/30-18:06.52.583</requestDateTime>
                              <responseDateTime>1399/04/30-18:07.17.107</responseDateTime>
                            </com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_DuplicatePostalCode_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""1472583698"", 
                                ""CustomerNumber"":""42227"" , 
                                ""PhoneNo"" : ""33367082"" , 
                                ""AddressType"":""محل کار"",
                                ""ProvinceCode"":""تهران"",
                                ""CityCode"":""تهران"",
                                ""Street"":""ولیعصر"",	
                                ""Alley"":""بهشت"",	
                                ""Plaque"":20,	
                                ""floor"":2,	
                                ""Unit"":3
                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>
                                  <status>0</status>
                                  <rsCode>CU_98</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage>مشتری دارای آدرسی به کد پستی وارد شده است.</errorMessage>
                                  <responseTimeMillis>38969</responseTimeMillis>
                                  <requestDateTime>1399/04/30-18:03.19.784</requestDateTime>
                                  <responseDateTime>1399/04/30-18:03.58.753</responseDateTime>
                                </com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_EmptyAddressType_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""1472583698"", 
                                ""CustomerNumber"":""42227"" , 
                                ""PhoneNo"" : ""33367082"" , 
                                ""AddressType"":"" "",
                                ""ProvinceCode"":""تهران"",
                                ""CityCode"":""تهران"",
                                ""Street"":""ولیعصر"",	
                                ""Alley"":""بهشت"",	
                                ""Plaque"":20,	
                                ""floor"":2,	
                                ""Unit"":3
                                }");

            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_IfBankIsSepahOrResalatAndPhoneIsEmpty_ThrowsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""1472583698"", 
                                ""CustomerNumber"":""42227"" , 
                                ""PhoneNo"" : """" , 
                                ""AddressType"":""محل کار"",
                                ""ProvinceCode"":""تهران"",
                                ""CityCode"":""تهران"",
                                ""Street"":""ولیعصر"",	
                                ""Alley"":""بهشت"",	
                                ""Plaque"":20,	
                                ""floor"":2,	
                                ""Unit"":3
                                }");

            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
