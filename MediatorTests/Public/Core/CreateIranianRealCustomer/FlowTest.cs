using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CreateIranianRealCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CreateIranianRealCustomer.Mediator>
    {
        [Fact]
        public async Task Mediator_CreateRealCustomer_Sucessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": ""2260142109"",
                                   ""Birthdate"": ""1373/01/01"",
                                   ""CellPhoneNumber"": ""09128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                                         <customerNumber>153113</customerNumber>
                                                         <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                                         <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                                         <rsCode>CU_01</rsCode>
                                                         <transactionCode>-1</transactionCode>
                                                         <otherValues/>
                                                         <errorMessage></errorMessage>
                                                         <responseTimeMillis>44425</responseTimeMillis>
                                                         <requestDateTime>1399/12/06-16:46.33.288</requestDateTime>
                                                         <responseDateTime>1399/12/06-16:47.17.713</responseDateTime>
                                                       </com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_EmptyNationalCode_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": """",
                                   ""Birthdate"": ""1373/01/01"",
                                   ""CellPhoneNumber"": ""09128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InvalidCellPhoneNumber_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": ""2260142109"",
                                   ""Birthdate"": ""1373/01/01"",
                                   ""CellPhoneNumber"": ""9128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InvalidBirthDate_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": ""2260142109"",
                                   ""Birthdate"": ""13730101"",
                                   ""CellPhoneNumber"": ""09128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");


            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_InvalidNationalCode()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": ""2260142109"",
                                   ""Birthdate"": ""1373/01/01"",
                                   ""CellPhoneNumber"": ""09128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                                      <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                                      <rsCode>CU_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>کد ملي صحيح نمي باشد</errorMessage>
                                                      <responseTimeMillis>31758</responseTimeMillis>
                                                      <requestDateTime>1399/12/09-17:29.38.473</requestDateTime>
                                                      <responseDateTime>1399/12/09-17:30.10.231</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidPostalCode()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""NationalCode"": ""226014210"",
                                   ""Birthdate"": ""1373/01/01"",
                                   ""CellPhoneNumber"": ""09128695120"",
                                   ""PostalCode"": ""1234567890""
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                                      <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                                      <rsCode>CU_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>طول کد پستی باید 10 رقم باشد.</errorMessage>
                                                      <responseTimeMillis>995</responseTimeMillis>
                                                      <requestDateTime>1399/12/18-15:58.55.428</requestDateTime>
                                                      <responseDateTime>1399/12/18-15:58.56.424</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.SearchCustomerVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
