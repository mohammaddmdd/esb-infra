using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.GetOwnerAndSignerDeposit
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.GetOwnerAndSignerDeposit.Mediator>
    {

        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""DepositNumberOrIBAN"":""""}"},
        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumberOrIBAN"":""1.10.21.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositReturnVO>
                                                     <ownerAndSignerDepositVOS>
                                                       <com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO>
                                                         <topic>صاحب سپرده و امضاء</topic>
                                                         <customerRelations>
                                                           <com.fanap.business.deposit.service.valueobjects.CustomerRelationVO>
                                                             <customerName>غزاله جهاندوست</customerName>
                                                             <customerNumber>21</customerNumber>
                                                             <customerType>حقیقی</customerType>
                                                             <address>
                                                               <com.fanap.service.customer.serviceobjects.SharedAddress>
                                                                 <id>18424829348</id>
                                                                 <address>محل کار - تهران - تهران - آفريقا - کوچه -   پلاک 33 -   طبقه طبقه -   واحد واحد</address>
                                                                 <phoneNumber>76462143</phoneNumber>
                                                                 <cellphoneNo>09127186505</cellphoneNo>
                                                                 <email>gh.jahandoost@gmail.com</email>
                                                                 <postalCode>5555555555</postalCode>
                                                                 <type>
                                                                   <code>REAL_ADDRESS_WORK</code>
                                                                   <value>محل کار</value>
                                                                   <id>18288837457</id>
                                                                 </type>
                                                                 <state>
                                                                   <code>08</code>
                                                                   <id>18288838771</id>
                                                                   <name>تهران</name>
                                                                 </state>
                                                                 <city>
                                                                   <code>99999</code>
                                                                   <id>18288838772</id>
                                                                   <name>تهران</name>
                                                                 </city>
                                                                 <mainStreet>آفريقا</mainStreet>
                                                                 <alley>کوچه</alley>
                                                                 <plaque>33</plaque>
                                                                 <floor>طبقه</floor>
                                                                 <unit>واحد</unit>
                                                               </com.fanap.service.customer.serviceobjects.SharedAddress>
                                                               <com.fanap.service.customer.serviceobjects.SharedAddress>
                                                                 <id>18941687255</id>
                                                                 <address>محل سکونت - بفغق - اشتيان - ببببب - بببب -   پلاک 1222 -   طبقه ببب -   واحد ببب</address>
                                                                 <phoneNumber>77079806</phoneNumber>
                                                                 <cellphoneNo>09126866981</cellphoneNo>
                                                                 <postalCode>2111111111</postalCode>
                                                                 <type>
                                                                   <code>REAL_ADDRESS_HOME</code>
                                                                   <value>محل سکونت</value>
                                                                   <id>18288837458</id>
                                                                 </type>
                                                                 <state>
                                                                   <code>45365</code>
                                                                   <id>18449513063</id>
                                                                   <name>بفغق</name>
                                                                 </state>
                                                                 <city>
                                                                   <code>896</code>
                                                                   <id>18674421470</id>
                                                                   <name>اشتيان</name>
                                                                 </city>
                                                                 <mainStreet>ببببب</mainStreet>
                                                                 <alley>بببب</alley>
                                                                 <plaque>1222</plaque>
                                                                 <floor>ببب</floor>
                                                                 <unit>ببب</unit>
                                                                 <createChannel>
                                                                   <code>CREATE_ADDRESS_WITHOT_ADDRESS_INQUIRY</code>
                                                                   <value>ایجاد ادرس مشتری بدون استعلام آدرس</value>
                                                                   <id>18896460314</id>
                                                                 </createChannel>
                                                               </com.fanap.service.customer.serviceobjects.SharedAddress>
                                                             </address>
                                                             <nationality>ايران</nationality>
                                                             <universalId>1729043194</universalId>
                                                             <Shahab>212121212</Shahab>
                                                             <portion>50</portion>
                                                             <createDate>1397/08/26</createDate>
                                                             <createBranchCode>1</createBranchCode>
                                                             <mainCellPhoneNumber>09126360913</mainCellPhoneNumber>
                                                           </com.fanap.business.deposit.service.valueobjects.CustomerRelationVO>
                                                         </customerRelations>
                                                         <rsCode>-1</rsCode>
                                                         <transactionCode>-1</transactionCode>
                                                         <otherValues/>
                                                         <errorMessage></errorMessage>
                                                         <responseTimeMillis>0</responseTimeMillis>
                                                         <requestId></requestId>
                                                       </com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO>
                                                       <com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO>
                                                         <topic>وکیل</topic>
                                                         <customerRelations>
                                                           <com.fanap.business.deposit.service.valueobjects.CustomerRelationVO>
                                                             <customerName>elhaaam بندخااداا</customerName>
                                                             <customerNumber>2010</customerNumber>
                                                             <customerType>حقیقی</customerType>
                                                             <address>
                                                               <com.fanap.service.customer.serviceobjects.SharedAddress>
                                                                 <id>18424845078</id>
                                                                 <address>محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1</address>
                                                                 <phoneNumber>2533367082</phoneNumber>
                                                                 <cellphoneNo>09127186505</cellphoneNo>
                                                                 <email>elhamkhodabandelu@gmail.com</email>
                                                                 <postalCode>1915718181</postalCode>
                                                                 <type>
                                                                   <code>REAL_ADDRESS_HOME</code>
                                                                   <value>محل سکونت</value>
                                                                   <id>18288837458</id>
                                                                 </type>
                                                                 <state>
                                                                   <code>08</code>
                                                                   <id>18288838771</id>
                                                                   <name>تهران</name>
                                                                 </state>
                                                                 <city>
                                                                   <code>99999</code>
                                                                   <id>18288838772</id>
                                                                   <name>تهران</name>
                                                                 </city>
                                                                 <mainStreet>وليعصر</mainStreet>
                                                                 <alley>کوچه</alley>
                                                                 <plaque>38</plaque>
                                                                 <floor>3</floor>
                                                                 <unit>1</unit>
                                                               </com.fanap.service.customer.serviceobjects.SharedAddress>
                                                               <com.fanap.service.customer.serviceobjects.SharedAddress>
                                                                 <id>18891139853</id>
                                                                 <address>محل کار - تهران - تهران - 111 -   پلاک 12 -   طبقه 1</address>
                                                                 <phoneNumber>67777777777</phoneNumber>
                                                                 <cellphoneNo>09123462124</cellphoneNo>
                                                                 <postalCode>1111111111</postalCode>
                                                                 <type>
                                                                   <code>REAL_ADDRESS_WORK</code>
                                                                   <value>محل کار</value>
                                                                   <id>18288837457</id>
                                                                 </type>
                                                                 <state>
                                                                   <code>08</code>
                                                                   <id>18288838771</id>
                                                                   <name>تهران</name>
                                                                 </state>
                                                                 <city>
                                                                   <code>99999</code>
                                                                   <id>18288838772</id>
                                                                   <name>تهران</name>
                                                                 </city>
                                                                 <mainStreet>111</mainStreet>
                                                                 <plaque>12</plaque>
                                                                 <floor>1</floor>
                                                               </com.fanap.service.customer.serviceobjects.SharedAddress>
                                                             </address>
                                                             <nationality>ايران</nationality>
                                                             <universalId>0011501111</universalId>
                                                             <Shahab>3000000304339327</Shahab>
                                                             <createDate>1397/08/26</createDate>
                                                             <createBranchCode>1</createBranchCode>
                                                             <mainCellPhoneNumber>09129505165</mainCellPhoneNumber>
                                                           </com.fanap.business.deposit.service.valueobjects.CustomerRelationVO>
                                                         </customerRelations>
                                                         <rsCode>-1</rsCode>
                                                         <transactionCode>-1</transactionCode>
                                                         <otherValues/>
                                                         <errorMessage></errorMessage>
                                                         <responseTimeMillis>0</responseTimeMillis>
                                                         <requestId></requestId>
                                                       </com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO>
                                                     </ownerAndSignerDepositVOS>
                                                     <rsCode>DE_01</rsCode>
                                                     <transactionCode>-1</transactionCode>
                                                     <otherValues/>
                                                     <errorMessage></errorMessage>
                                                     <responseTimeMillis>29827</responseTimeMillis>
                                                  <requestDateTime>1400/06/07-10:15.56.312</requestDateTime>
                                                     <responseDateTime>1400/06/07-10:16.26.139</responseDateTime>
                                                   </com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositReturnVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumberOrIBAN"":""1.10.21.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositReturnVO>
                                                      <rsCode>DE_06</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>سپرده یافت نشد</errorMessage>
                                                      <responseTimeMillis>3760</responseTimeMillis>
                                                      <requestDateTime>1400/05/09-09:00.13.636</requestDateTime>
                                                      <responseDateTime>1400/05/09-09:00.17.396</responseDateTime>
                                                    </com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositReturnVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
