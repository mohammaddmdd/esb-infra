//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;
//using System.Collections.Generic; 

//namespace MediatorTests.Public.SabteAhval.DeathInquiryDownlaod
//{
//    public class FlowTest : MediatorInitializer<Mediator.SabteAhval.DeathinquiryDownload.Mediator>
//    {
//        [Fact]
//        public async void DeathInquiryDownload_DownlaodRequest_SuccessTran()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
//                                    <Body>
//                                    <download xmlns='http://web'>
//                                    <string>ttaavon-bk</string>
//                                    <string0>T-V990311</string0>
//                                    </download>
//                                    </Body>
//                                    </Envelope>");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>(); 
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            DispatcherMessage.EndPointResponse = @"<env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
//                        <env:Header/>
//                        <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>
//                        <m:downloadResponse xmlns:m='http://web'>
//                        <result xmlns:n1='java:web.info' xsi:type='n1:TransferInfo'>
//                        <data xsi:type='xsd:base64Binary'> in2K/Zhw0KMTM5ODA4MDExMzk4MDgwMiwxMzY5MDUyMCwxNjkqKioqMTI0LDEzNTQwMzEwICzZhdmI2LPZitmiv2YjZhtmKDQoxMzk4MDgwMTEzOTgwODAyLNmG2KfZhdi52YTZiNmFICw0NTkqKioqMTQ5LDEzNTIxMDE1ICzYqtix2KfYqNmKDQo=</data>
//                        <errMsg xsi:nil='true'/><filename xsi:type='xsd:string'>123</filename>
//                        <index xsi:type='xsd:int'>1</index></result></m:downloadResponse></env:Body></env:Envelope>";

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.Contains("true", DispatcherMessage.EndPointResponse);

//        }
//        [Fact]
//        public void DeathInquiryDownload_DownloadRequest_UnsuccessTran()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
//                                    <Body>
//                                    <download xmlns='http://web'>
//                                    <string>ttaavon-bk</string>
//                                    <string0>T-V990311</string0>
//                                    </download>
//                                    </Body>
//                                    </Envelope>");
//            Task.Run(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            }).Wait();

//            DispatcherMessage.EndPointResponse = @"
//                            <env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
//                            <env:Header/>
//                            <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>
//                            <m:downloadResponse xmlns:m='http://web'>
//                            <result xmlns:n1='java:web.info' xsi:type='n1:TransferInfo'>
//                            <data xsi:nil='true'/>
//                            <errMsg xsi:type='xsd:string'>Invalid username/password.</errMsg>
//                            <filename xsi:nil='true'/>
//                            <index xsi:type='xsd:int'>0</index>
//                            </result>
//                            </m:downloadResponse>
//                            </env:Body>
//                            </env:Envelope>";

//            Task.Run(async () =>
//            {

//                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }).Wait();

//            Assert.Contains("false", DispatcherMessage.EndPointResponse);
//        }

//        [Fact]
//        public void DeathInquiryDownload_DownloadRequest_ExceptionOccure()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
//                                    <Body>
//                                    <download xmlns='http://web'>
//                                    <string>ttaavon-bk</string>
//                                    <string0>T-V990311</string0>
//                                    </download>
//                                    </Body>
//                                    </Envelope>");
//            Task.Run(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            }).Wait();

//            DispatcherMessage.EndPointResponse = @"
//                            <env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
//                            <env:Header/>
//                            <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>
//                            <m:downloadResponse xmlns:m='http://web'>
//                            <result xmlns:n1='java:web.info' xsi:type='n1:TransferInfo'>
//                            <errMsg xsi:type='xsd:string'>Invalid username/password.</errMsg>
//                            <filename xsi:nil='true'/>
//                            <index xsi:type='xsd:int'>0</index>
//                            </result>
//                            </m:downloadResponse>
//                            </env:Body>
//                            </env:Envelope>";
//            Task.Run(async () =>
//            {
//                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }).Wait();

//            Assert.Contains("false", DispatcherMessage.EndPointResponse);

//        }
//    }
//}
