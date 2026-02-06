//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.Cms.GetCardAccountDetailInfo
//{
//    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardAccountDetailInfo.Mediator>
//    {

//        [Fact]
//        public async Task Mediator_SuccessFull()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022296000005543'}");

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
//                         <rsCode>Success</rsCode>
//                         <inputData>General</inputData>
//                         <message>عمليات با موفقيت انجام شد</message>
//                         <coreRSCode></coreRSCode>
//                         <creditLimit>5.0E7</creditLimit>
//                         <openToBuy>4.9995848E7</openToBuy>
//                         <mainDebitAmt>4152.0</mainDebitAmt>
//                         <feeDebitAmt>1500.0</feeDebitAmt>
//                         <interestDebitAmt>5000.0</interestDebitAmt>
//                         <suspendDebitAmt>0.0</suspendDebitAmt>
//                         <totalDebitAmt>10652.0</totalDebitAmt>
//                         <expireDate>1400/09/10</expireDate>
//                         <mainFacilityAmt>0.0</mainFacilityAmt>
//                         <interestFacilityAmt>0.0</interestFacilityAmt>
//                         <surchargeFacilityAmt>0.0</surchargeFacilityAmt>
//                         <totalFacilityAmt>0.0</totalFacilityAmt>
//                         <discountAmount>0.0</discountAmount>
//                         <totalPayableAmount>10652.0</totalPayableAmount>
//                         <totalPayableAmountWithoutDiscount>10652.0</totalPayableAmountWithoutDiscount>
//                         <lastStatementTotalDebitAndTotalInstallmentAmt>0.0</lastStatementTotalDebitAndTotalInstallmentAmt>
//                         <nextStatementTotalDebitAndTotalInstallmentAmt>0.0</nextStatementTotalDebitAndTotalInstallmentAmt>
//            </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_CardNumberEmpty_1038()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':''}");

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });
//        }

//        [Fact]
//        public async Task Mediator_InvalidCardNumber()
//        {            
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'502229600000543'}");


//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
//                                                     <rsCode>InvalidInputData</rsCode>
//                                                     <inputData>CardPAN</inputData>
//                                                     <message>شماره کارت نامعتبر است</message>
//                                                     <coreRSCode></coreRSCode>
//                                                </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));

//        }

//        [Fact]
//        public async Task Mediator_InvalidUserName()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022296000005543'}");


//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
//                                                        <rsCode>LoginFailed</rsCode>
//                                                        <inputData>General</inputData>
//                                                        <message>کلمه کاربري و يا رمز عبور صحيح نمي باشد</message>
//                                                        <coreRSCode></coreRSCode>
//                                                  </com.fanap.cms.service.valueobjects.ResponseVO>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1015", DispatcherMessage.EndPointResponse.Replace('"', ' '));

//        }
//    }
//}
