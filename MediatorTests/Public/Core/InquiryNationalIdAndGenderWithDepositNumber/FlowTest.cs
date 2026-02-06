using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.InquiryNationalIdAndGenderWithDepositNumber
{
   public class FlowTest: MediatorInitializer<Mediator.Core.InquiryNationalIdAndGenderWithDepositNumber.Mediator>
    {

        [Fact]

        public async Task Mediator_ValidDepositNumberOrIban_SuccessResult()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':'IR560570000101000010006001'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositCustomersInfoVO>
                  <depositCustomerInfoList>
                    <com.fanap.business.deposit.valueobjects.DepositCustomerInfoVO>
                      <customerNumber>10006</customerNumber>
                      <fullName>منصوره صادقي</fullName>
                      <gender>زن</gender>
                      <nationalCode>0083063811</nationalCode>
                    </com.fanap.business.deposit.valueobjects.DepositCustomerInfoVO>
                  </depositCustomerInfoList>
                  <rsCode>DE_01</rsCode>
                  <transactionCode>-1</transactionCode>
                  <otherValues/>
                  <errorMessage></errorMessage>
                  <responseTimeMillis>5242</responseTimeMillis>
                  <requestDateTime>1399/05/13-15:13.33.649</requestDateTime>
                  <responseDateTime>1399/05/13-15:13.38.891</responseDateTime>
                </com.fanap.business.deposit.valueobjects.DepositCustomersInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }




        [Fact]

        public async Task Mediator_InValidDepositNumberOrIban_UnSuccessResult()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':'IR5605700001'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositCustomersInfoVO>
                 <rsCode>DE_44</rsCode>
                 <transactionCode>-1</transactionCode>
                 <otherValues/>
                 <errorMessage>سپرده ای با شبای IR5605700001 وجود ندارد.</errorMessage>
                 <responseTimeMillis>2855</responseTimeMillis>
                 <requestDateTime>1399/05/13-15:43.27.489</requestDateTime>
                 <responseDateTime>1399/05/13-15:43.30.344</responseDateTime>
                </com.fanap.business.deposit.valueobjects.DepositCustomersInfoVO>";




            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
