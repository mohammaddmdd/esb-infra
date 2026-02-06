using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CreateLegalCustomerAddress
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CreateLegalCustomerAddress.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""7456212514"", 
                                            ""CustomerNumber"":""10121"",
                                            ""PhoneNo"" : ""33367082"",
                                            ""AddressType"":""LEGAL_ADDRESS"",
                                            ""ProvinceCode"":""تهران"",
                                            ""CityCode"":""تهران"",
                                            ""Street"":""ولیعصر"",
                                            ""Alley"":""بهشت"",
                                            ""Plaque"":20,
                                            ""floor"":2,
                                            ""Unit"":3}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>
                              <status>1</status>
                              <message>Done Successfully</message>
                              <rsCode>CU_01</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage></errorMessage>
                              <responseTimeMillis>23836</responseTimeMillis>
                              <requestDateTime>1399/04/30-15:45.00.922</requestDateTime>
                              <responseDateTime>1399/04/30-15:45.24.758</responseDateTime>
                            </com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_DuplicatoePostalCode_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""7456212514"", 
                                            ""CustomerNumber"":""10121"",
                                            ""PhoneNo"" : ""33367082"",
                                            ""AddressType"":""LEGAL_ADDRESS"",
                                            ""ProvinceCode"":""تهران"",
                                            ""CityCode"":""تهران"",
                                            ""Street"":""ولیعصر"",
                                            ""Alley"":""بهشت"",
                                            ""Plaque"":20,
                                            ""floor"":2,
                                            ""Unit"":3}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>
                                          <status>0</status>
                                          <rsCode>CU_98</rsCode>
                                          <transactionCode>-1</transactionCode>
                                          <otherValues/>
                                          <errorMessage>مشتری دارای آدرسی به کد پستی وارد شده است.</errorMessage>
                                          <responseTimeMillis>18627</responseTimeMillis>
                                          <requestDateTime>1399/04/30-15:44.09.332</requestDateTime>
                                          <responseDateTime>1399/04/30-15:44.27.959</responseDateTime>
                                        </com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_ShortLengthPostalCode_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""7456212514"", 
                                            ""CustomerNumber"":""10121"",
                                            ""PhoneNo"" : ""333670"",
                                            ""AddressType"":""LEGAL_ADDRESS"",
                                            ""ProvinceCode"":""تهران"",
                                            ""CityCode"":""تهران"",
                                            ""Street"":""ولیعصر"",
                                            ""Alley"":""بهشت"",
                                            ""Plaque"":20,
                                            ""floor"":2,
                                            ""Unit"":3}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ifBankIsSepahOrResalatAndPhoneIsEmpty_ThrowsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"": ""7456212514"", 
                                            ""CustomerNumber"":""10121"",
                                            ""PhoneNo"" : """",
                                            ""AddressType"":""LEGAL_ADDRESS"",
                                            ""ProvinceCode"":""تهران"",
                                            ""CityCode"":""تهران"",
                                            ""Street"":""ولیعصر"",
                                            ""Alley"":""بهشت"",
                                            ""Plaque"":20,
                                            ""floor"":2,
                                            ""Unit"":3}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });


        }

    }
}
