//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Resalat.AcceptRequestCreateRealCustomer
//{
//   public class FlowTest : MediatorInitializer<Mediator.Hamyari.AcceptRequestCreateRealCustomer.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidData_Success()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""RequestVersion"":""309669"", 
//                                ""Comment"":""ESB dev test"",
//                                ""SerialNumber"":""2007/25693""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>(); 
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.ContentType = "text/plain;charset=utf-8";
//            DispatcherMessage.EndPointResponse = "295731";

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
//            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
//        }
//        [Fact]
//        public async Task Mediator_InvalidData_Unsuccess()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""RequestVersion"":""30966"", 
//                                ""Comment"":""ESB dev test"",
//                                ""SerialNumber"":""2007/25693""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.ContentType = "application/json";
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
//            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":26001,""Message"":""امکان تغییر وضعیت درخواست مورد نظر به وضعیت جدید مشخص شده وجود ندارد.""}";

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.Contains("RsCode :1942", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//    }
//}
