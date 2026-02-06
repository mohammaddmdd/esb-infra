//using System;
//using System.Collections.Generic;
//using System.Text;
//using UnitTest.Infrastructure;
//using Mediator.Core.GetBailInfo;
//using System.Threading.Tasks;
//using Xunit;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Options;
//using static Mediator.Harim.General.v2.Mediator;
//using Mediator.Harim.General.v2.Shared;

//namespace MediatorTests.Public.Harim.General.v2
//{
//   public class FlowTest : MediatorInitializer<global::Mediator.Harim.General.v2.Mediator>
//    {
//        //Test Just implemented for Add SendSMS
//        [Fact]
//        public async Task Mediator_SendSMSFalse()
//        {
//            DispatcherMessage.MediatorNamespace = "MEDIATOR.HARIM.GENERAL.V2";
//            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
//            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
//            var CardNumber = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + "1000002939";

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{ 
//                        ""CardNumber"": ""{CardNumber}"",
//                        ""Amount"": ""100000"",
//                        ""TerminalTypeCode"": ""60"",
//                        ""Action"": ""50"",
//                        ""CardAcceptorUrl"": ""https://www.bpi.ir"",
//                        ""CardAcceptorEmail"": ""info@bpi.ir"",
//                        ""CardAcceptorTel"": ""88661258"",
//                        ""CardAcceptorName"": ""null"",
//                        ""PayeeCard"": """",
//                        ""acceptorTerminalId"":"" "",
//                        ""otpRequesterId"": "" "",
//                        ""SendSMS"": false
//                    }}");

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>
//                                                      <rsCode>Success</rsCode>
//                                                      <message>عمليات با موفقيت انجام شد</message>
//                                                      <inputData>General</inputData>
//                                                      <coreRSCode></coreRSCode>
//                                                      <mobileNumber>09019108977</mobileNumber>
//                                                      <dataValidUntilTimestamp>2020-10-10T14:21:00+0330</dataValidUntilTimestamp>
//                                                      <code>72843</code>
//                                                    </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>";
//            DispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("Otp :", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
//        }

//        [Fact]
//        public async Task Mediator_SendSMSTrue()
//        {
//            DispatcherMessage.MediatorNamespace = "MEDIATOR.HARIM.GENERAL.V2";
//            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
//            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
//            var CardNumber = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + "1000002939";

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{ 
//                        ""CardNumber"": ""{CardNumber}"",
//                        ""Amount"": ""100000"",
//                        ""TerminalTypeCode"": ""60"",
//                        ""Action"": ""50"",
//                        ""CardAcceptorUrl"": ""https://www.bpi.ir"",
//                        ""CardAcceptorEmail"": ""info@bpi.ir"",
//                        ""CardAcceptorTel"": ""88661258"",
//                        ""CardAcceptorName"": ""null"",
//                        ""PayeeCard"": """",
//                        ""acceptorTerminalId"":"" "",
//                        ""otpRequesterId"": "" "",
//                        ""SendSMS"": true
//                    }}");

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>
//                                                      <rsCode>Success</rsCode>
//                                                      <message>عمليات با موفقيت انجام شد</message>
//                                                      <inputData>General</inputData>
//                                                      <coreRSCode></coreRSCode>
//                                                      <mobileNumber>09019108977</mobileNumber>
//                                                      <dataValidUntilTimestamp>2020-10-10T14:21:00+0330</dataValidUntilTimestamp>
//                                                    </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>";
//            DispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("Otp :  }", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_WhenInputDoesNotSendSMThenDefaultIsTrue()
//        {
//            DispatcherMessage.MediatorNamespace = "MEDIATOR.HARIM.GENERAL.V2";
//            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
//            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
//            var CardNumber = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + "1000002939";

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{ 
//                        ""CardNumber"": ""{CardNumber}"",
//                        ""Amount"": ""100000"",
//                        ""TerminalTypeCode"": ""60"",
//                        ""Action"": ""50"",
//                        ""CardAcceptorUrl"": ""https://www.bpi.ir"",
//                        ""CardAcceptorEmail"": ""info@bpi.ir"",
//                        ""CardAcceptorTel"": ""88661258"",
//                        ""CardAcceptorName"": ""null"",
//                        ""PayeeCard"": """",
//                        ""acceptorTerminalId"":"" "",
//                        ""otpRequesterId"": "" "",
//                    }}");

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>
//                                                      <rsCode>Success</rsCode>
//                                                      <message>عمليات با موفقيت انجام شد</message>
//                                                      <inputData>General</inputData>
//                                                      <coreRSCode></coreRSCode>
//                                                      <mobileNumber>09019108977</mobileNumber>
//                                                      <dataValidUntilTimestamp>2020-10-10T14:21:00+0330</dataValidUntilTimestamp>
//                                                    </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>";
//            DispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("Otp :  }", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//    }
//}
