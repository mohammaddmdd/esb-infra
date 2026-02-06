using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.RemoveCustomerAddress
{
   public class FlowTest : MediatorInitializer<Mediator.Core.RemoveCustomerAddress.Mediator>
    {
        [Fact]
        public async Task Mediator_HasOneAddress_CU98()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PostalCode"":""9112241100"", ""CustomerNumber"":43163}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>
                                  <status>0</status>
                                  <rsCode>CU_98</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage>با حذف آدرس های مشتری با کد پستی 9112241100کلیه آدرس های مشتری حذف میشود، حذف ادرس امکان پذیر نمیباشد</errorMessage>
                                  <responseTimeMillis>23759</responseTimeMillis>
                                  <requestDateTime>1399/04/29-13:46.44.025</requestDateTime>
                                  <responseDateTime>1399/04/29-13:47.07.784</responseDateTime>
                                </com.fanap.business.customer.valueobjects.EsbCustomerAddressVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }
    }
}
