//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
//using System.Threading.Tasks;

//namespace ServiceBus.ApiGateway.BTS.Controller
//{
//    [Route("BTM/Performance")]
//    [Route("BTS/Performance")]
//    [ApiController]
//    public class TestPerformanceController : ControllerBase
//    {
//        [Route("Test")]
//        [HttpGet]     
//        public async Task<string> Test(string command)
//        {
//            await Task.Delay(300); 
//            return @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
//  <cts>
//    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
//      <id>19128327801</id>
//      <transferMoneyBillNumber></transferMoneyBillNumber>
//      <endToEndId>140011180572155960</endToEndId>
//      <registerDate>1400/11/18</registerDate>
//      <address>محل کار - تهران - تهران - جردن - ناهيد شرقي -   پلاک 33 -   طبقه 7</address>
//      <customerNumber>10336</customerNumber>
//      <postalCode>0232324234</postalCode>
//      <mobileNumber>09126545365</mobileNumber>
//      <destinationIBAN>IR270220180205112452320001</destinationIBAN>
//      <transferDescription>test    شرح مبدا:     شرح مقصد:</transferDescription>
//      <nationalCode>2062368976</nationalCode>
//      <registrantBranchCode>100</registrantBranchCode>
//      <dueDate>1400/11/18</dueDate>
//      <amount>100</amount>
//      <sourceDepositNumber>201.10.10336.5</sourceDepositNumber>
//      <senderReturnDepositNumber>201.10.10336.5</senderReturnDepositNumber>
//      <registerTime>11:45.19.075</registerTime>
//      <receiverFullName>حاتمی</receiverFullName>
//      <fullName>سميه برحممدحاک</fullName>
//      <phoneNumber>09123651426، 09126545365</phoneNumber>
//      <depositIBAN>IR270570020101000010336005</depositIBAN>
//      <destinationBankCode>22</destinationBankCode>
//      <destinationBankName>توسعه تعاون</destinationBankName>
//      <detailType>مدیریت نقدینگی</detailType>
//      <state>ثبت شده</state>
//      <shahabCode>2000010320730275</shahabCode>
//      <nationality>ایران</nationality>
//      <isGroupCT>false</isGroupCT>
//      <rsCode>-1</rsCode>
//      <transactionCode>-1</transactionCode>
//      <otherValues/>
//      <errorMessage></errorMessage>
//      <responseTimeMillis>0</responseTimeMillis>
//      <requestId></requestId>
//    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
//  </cts>
//  <rsCode>ACH_01</rsCode>
//  <transactionCode>0.0.0.0:10003$87_1644234317910_admin_10.100.8.217_100</transactionCode>
//  <otherValues/>
//  <errorMessage></errorMessage>
//  <responseTimeMillis>16284</responseTimeMillis>
//  <requestDateTime>1400/11/18-11:45.04.287</requestDateTime>
//  <responseDateTime>1400/11/18-11:45.20.571</responseDateTime>
//</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
//        }
//    }
//}
