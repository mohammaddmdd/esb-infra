using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchCustomerByNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchCustomerByNumber.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequestByExteraValue()
        {
            var customerNumber = "10002";

            DispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
                                                    <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
                                                      <birthCityName>تبريز</birthCityName>
                                                      <birthDate>1289/02/15</birthDate>
                                                      <customerId>10002</customerId>
                                                      <fatherName>جابر</fatherName>
                                                      <firstName>علي</firstName>
                                                      <genderType>MALE</genderType>
                                                      <identificationNumber>0</identificationNumber>
                                                      <lastName>عليزاده</lastName>
                                                      <nationalCode>120637947</nationalCode>
                                                      <birthCountry>hh</birthCountry>
                                                      <validateCustomer>NOTSENDED</validateCustomer>
                                                      <latinFirstName>gholi</latinFirstName>
                                                      <latinLastName>gholidooni</latinLastName>
                                                      <nationality>218</nationality>
                                                      <universalId>120637947</universalId>
                                                      <identificationDocumentExpirationDate>1398/04/20</identificationDocumentExpirationDate>
                                                      <identificationDocumentNumber>58</identificationDocumentNumber>
                                                      <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <postCode>1234569874</postCode>
                                                      <addressType>WORK</addressType>
                                                      <provinceCode>01</provinceCode>
                                                      <cityName>بابل</cityName>
                                                      <eparchyCode>94000</eparchyCode>
                                                      <serialNumber></serialNumber>
                                                      <seriNumber>11</seriNumber>
                                                      <cid>10002</cid>
                                                      <approveDate>1399/05/08</approveDate>
                                                      <approveType>MANUALLY</approveType>
                                                      <createBranchCode>1</createBranchCode>
                                                      <createDate>1396/03/06</createDate>
                                                      <createTime>16:12:20.270</createTime>
                                                      <customerType>ForeignRealCustomer</customerType>
                                                      <cellphoneNumber>09125467894</cellphoneNumber>
                                                      <shahab>1000000076860892</shahab>
                                                      <rsCode>-1</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>0</responseTimeMillis>
                                                      <requestId></requestId>
                                                    </searchCustomerVOs>
                                                    <rsCode>CU_01</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage></errorMessage>
                                                    <responseTimeMillis>3073</responseTimeMillis>
                                                    <requestDateTime>1399/05/08-15:07.59.974</requestDateTime>
                                                    <responseDateTime>1399/05/08-15:08.03.047</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerType")));
        }

        [Fact]
        public async Task Mediator_ValidRequestByBodybyte()
        {
            var customerNumber = "10002";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CustomerNumber"":"""+ customerNumber + @"""	                                                                  
                                                                    }");
            
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
                                                    <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
                                                      <birthCityName>تبريز</birthCityName>
                                                      <birthDate>1289/02/15</birthDate>
                                                      <customerId>10002</customerId>
                                                      <fatherName>جابر</fatherName>
                                                      <firstName>علي</firstName>
                                                      <genderType>MALE</genderType>
                                                      <identificationNumber>0</identificationNumber>
                                                      <lastName>عليزاده</lastName>
                                                      <nationalCode>120637947</nationalCode>
                                                      <birthCountry>hh</birthCountry>
                                                      <validateCustomer>NOTSENDED</validateCustomer>
                                                      <latinFirstName>gholi</latinFirstName>
                                                      <latinLastName>gholidooni</latinLastName>
                                                      <nationality>218</nationality>
                                                      <universalId>120637947</universalId>
                                                      <identificationDocumentExpirationDate>1398/04/20</identificationDocumentExpirationDate>
                                                      <identificationDocumentNumber>58</identificationDocumentNumber>
                                                      <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <postCode>1234569874</postCode>
                                                      <addressType>WORK</addressType>
                                                      <provinceCode>01</provinceCode>
                                                      <cityName>بابل</cityName>
                                                      <eparchyCode>94000</eparchyCode>
                                                      <serialNumber></serialNumber>
                                                      <seriNumber>11</seriNumber>
                                                      <cid>10002</cid>
                                                      <approveDate>1399/05/08</approveDate>
                                                      <approveType>MANUALLY</approveType>
                                                      <createBranchCode>1</createBranchCode>
                                                      <createDate>1396/03/06</createDate>
                                                      <createTime>16:12:20.270</createTime>
                                                      <customerType>ForeignRealCustomer</customerType>
                                                      <cellphoneNumber>09125467894</cellphoneNumber>
                                                      <shahab>1000000076860892</shahab>
                                                      <rsCode>-1</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>0</responseTimeMillis>
                                                      <requestId></requestId>
                                                    </searchCustomerVOs>
                                                    <rsCode>CU_01</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage></errorMessage>
                                                    <responseTimeMillis>3073</responseTimeMillis>
                                                    <requestDateTime>1399/05/08-15:07.59.974</requestDateTime>
                                                    <responseDateTime>1399/05/08-15:08.03.047</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerType")));
        }

        [Fact]
        public async Task Mediator_ValidRequestCustomerNotFound()
        {
            var customerNumber = "102";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CustomerNumber"":""" + customerNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
                                                      <rsCode>CU_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>شماره مشتری معتبر نیست</errorMessage>
                                                      <responseTimeMillis>3884</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:21.11.326</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:21.15.210</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerType")));
        }

        [Fact]
        public async Task Mediator_ValidRequestGneralVo()
        {
            var customerNumber = "sdsd";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CustomerNumber"":""" + customerNumber + @"""	                                                                  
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

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CustomerType")));
        }

        [Fact]
        public async Task Mediator_BadRequestInflow()
        {
            var customerNumber = "";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CustomerNumber"":""" + customerNumber + @"""	                                                                  
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_BadRequestOutflow()
        {
            var customerNumber = "";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CustomerNumber"":""" + customerNumber + @"""	                                                                  
                                                                    }");

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO1>                                                     
                                                    <com.fanap.business.deposit.valueobjects.GeneralVO1>";

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
