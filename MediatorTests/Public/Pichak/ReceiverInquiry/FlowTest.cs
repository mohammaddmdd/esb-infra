using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Internal;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.ReceiverInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.ReceiverInquiry.Mediator>
    {
        public Mediator.Pichak.ReceiverInquiry.Mediator Mediator1 =>
            (Mediator.Pichak.ReceiverInquiry.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.ReceiverInquiry.Mediator));
        public Mediator.Pichak.ReceiverInquiry.Mediator Mediator2 =>
           (Mediator.Pichak.ReceiverInquiry.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.ReceiverInquiry.Mediator));
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
        (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        #region BadRequest

        [Theory]
        [InlineData("12345678912345678")]
        [InlineData("")]
        public async Task Mediator_BadRequest_SayadId(string sayadId)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": """ + sayadId + @""",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                          ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Theory]
        [InlineData("12345678912345678")]
        [InlineData("")]
        public async Task MediatorStart_BadRequest_SayadId(string sayadId)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": """ + sayadId + @""",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                          ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [InlineData("")]
        public async Task Mediator_BadRequest_IdCode(string idCode)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                          ""IdCode"": """ + idCode + @""",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [InlineData(10)]
        [InlineData(null)]
        public async Task Mediator_BadRequest_IdType(int idType)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": " + idType + @"
                                                                                        }
                                                                                     ]
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequest_ListCount()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        },
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        },
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        },
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        #endregion

        #region HeaderValidate

        [Fact]
        public async Task Mediator_Validate_AuthHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ReceiverInquiry");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var any = DispatcherMessage.RequestHeaders.Where(a =>
                {
                    var (key, _) = a;
                    return key == "Authorization";
                })
                .Any();

            Assert.True(any);

        }

        [Fact]
        public async Task Mediator_Validate_SignHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ReceiverInquiry");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var any = DispatcherMessage.RequestHeaders.Where(a =>
                {
                    var (key, _) = a;
                    return key == "x-jws-signature";
                })
                .Any();

            Assert.True(any);

        }

        #endregion

        [Fact]
        public async Task Mediator_SuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ReceiverInquiry");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };
            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @"{""receiversList"":[{""idCode"":""1"",""idType"":1,""receiverName"":"""",""inquiryResult"":""IRC102""},{""idCode"":""2"",""idType"":1,""receiverName"":"""",""inquiryResult"":""IRC100""},{""idCode"":""3"",""idType"":1,""receiverName"":"""",""inquiryResult"":""IRC103""}]}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }

        [Fact]
        public async Task Mediator_PichackFailedResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ReceiverInquiry");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""errorCode"": ""ICH104"",""errorMessage"": ""Owner customer has bounced cheque""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:2036", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }

        [Fact]
        public async Task Mediator_PichackFailedValidation()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ReceiverInquiry");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SayadId"": ""6635980000022494"",   
                                                                    ""ReceiversId"": [
                                                                                        {
                                                                                           ""IdCode"": ""0337733337"",          
                                                                                          ""IdType"": 1
                                                                                        }
                                                                                     ]
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{
                                                    ""errorCode"": ""SYS101"",
                                                    ""errorMessage"": {
                                                    ""accountOwners[0].idType"": ""must not be empty"",
                                                    ""accountOwners[0].shahabId"": ""shahab id is not valid""
                                                                      }
                                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1992", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }
    }
}
