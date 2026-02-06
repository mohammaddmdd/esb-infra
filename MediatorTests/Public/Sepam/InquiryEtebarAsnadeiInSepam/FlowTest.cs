//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.Sepam.InquiryEtebarAsnadeiInSepam
//{
//    public class FlowTest : MediatorInitializer<Mediator.Sepam.InquiryEtebarAsnadeiInSepam.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidData_Success()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""EtebarAsnadeiCode"":""0000195641135115"",""NationalId"":""1930055315""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
//   <soapenv:Body>
//      <NS1:RESBLCSMSV1 xmlns:NS1=""http://isc.co.ir"">
//         <NS1:TRACKNO>SEPAMSEPB13990626120153909685</NS1:TRACKNO>
//         <NS1:LCNUMBER>2072798400144226</NS1:LCNUMBER>
//         <NS1:NATIONALID>10102762471</NS1:NATIONALID>
//         <NS1:LCInfo>اعتبار اسنادی مورد نظر در بانک مرکزی در وضعیت صادر شده است</NS1:LCInfo>
//         <NS1:LCSTATUS>1</NS1:LCSTATUS>
//         <NS1:RetCode>WBS001</NS1:RetCode>
//         <NS1:OPRDesc>PROCESS OK</NS1:OPRDesc>
//      </NS1:RESBLCSMSV1>
//   </soapenv:Body>
//</soapenv:Envelope>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_InvalidData_Unsuccess()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""EtebarAsnadeiCode"":""0000195641135005"",""NationalId"":""1930055315""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
//                                            <soapenv:Body>
//                                            <NS1:RESBLCSMSV1 xmlns:NS1=""http://isc.co.ir"">
//                                            <NS1:RetCode>WBS002</NS1:RetCode>
//                                            <NS1:OPRDesc>INVALID INPUT</NS1:OPRDesc>
//                                            </NS1:RESBLCSMSV1>
//                                            </soapenv:Body>
//                                            </soapenv:Envelope>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1066", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_ValidData_InvalidOutput_1016()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""EtebarAsnadeiCode"":""0000195641135005"",""NationalId"":""1930055315""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
//                                            <soapenv:Body>
//                                            <NS2:RESBLCSMSV1 xmlns:NS2=""http://isc.co.ir"">
//                                            <NS1:RetCode>WBS002</NS1:RetCode>
//                                            <NS1:OPRDesc>INVALID INPUT</NS1:OPRDesc>
//                                            </NS1:RESBLCSMSV1>
//                                            </soapenv:Body>
//                                            </soapenv:Envelope>";

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });
//        }


//    }
//}
