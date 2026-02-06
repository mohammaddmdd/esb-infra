//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.Cms.CancelPayment
//{
//    public class FlowTest : MediatorInitializer<Mediator.Cms.CancelPayment.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_SuccessFull()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
//                                                   'CardPAN':'5022296600000761',
//                                                  'PaymentRefNumber':'666624'
//                                                  }");

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
//                                                          <rsCode>Success</rsCode>
//                                                          <inputData>General</inputData>
//                                                          <message>عمليات با موفقيت انجام شد</message>
//                                                          <coreRSCode></coreRSCode>
//                                                   </com.fanap.cms.service.valueobjects.ResponseVO>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_CardPANEmpty_1038()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
//                          'CardPAN':'',
//                          'PaymentRefNumber':'666624'
//                    }");

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });
//        }

//        [Fact]
//        public async Task Mediator_PaymentRefNumberEmpty_1038()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
//                        'CardPAN':'5022296600000761',
//                        'PaymentRefNumber':''
//                    }");

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });
//        }

//        [Fact]
//        public async Task Mediator_CardPANIsInvalid()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
//                          'CardPAN':'50222966000007610',
//                          'PaymentRefNumber':'666624'
//                    }");


//               await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
//                                                          <rsCode>InvalidInputData</rsCode>
//                                                          <inputData>CardPAN</inputData>
//                                                          <message>شماره کارت نامعتبر است</message>
//                                                          <coreRSCode></coreRSCode>
//                                                  </com.fanap.cms.service.valueobjects.ResponseVO>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));

//        }

//        [Fact]
//        public async Task Mediator_PaymentRefNumberIsInvalid()
//        {

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
//                       'CardPAN':'5022296600000761',
//                        'PaymentRefNumber':'6666240'
//                    }");
//               await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
//                                                          <rsCode>InvalidInputData</rsCode>
//                                                          <inputData>ReferenceNumber</inputData>
//                                                          <message>پرداخت مورد نظر در سيستم يافت نشد</message>
//                                                          <coreRSCode></coreRSCode>
//                                                  </com.fanap.cms.service.valueobjects.ResponseVO>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1149", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }
//    }
//}
