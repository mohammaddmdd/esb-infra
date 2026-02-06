using Mediator.Pichak.CancelCheque;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Pichak.CancelCheque.Models;

namespace MediatorTests.Public.Pichak.CancelCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.CancelCheque.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
            (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));
        
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //valid 
                //new object[] { new PureRequestModel() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },


                //SayadId
                new object[] { new InputRequest() { SayadId = string.Empty, CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },
                new object[] { new InputRequest() { SayadId = "209600000106052500000000000", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },

                //CancelDate
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "1398090523155600", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "13981505231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },

                //Canceller is null
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },

                //Canceller.IdCode
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },
                                
                //Canceller.ShahabId
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "20000105000044240000", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },

                //CancellerAgent.IdCode
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "", ShahabId = "1000002991095656", IdType = 1 } }.ToJson() },
                                
                //CancellerAgent.ShahabId
                new object[] { new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "10000029", IdType = 1 } }.ToJson() },

            };

        }
        public FlowTest()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.CancelCheque");
        }

        #region BadRequest

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_throwException(string testData)
        {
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        #endregion

        [Fact]
        public async Task Mediator_SuccessResponse()
        {
          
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };

            DispatcherMessage.IsSuccessStatusCode = true;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:123456", response);
        }


        [Fact]
        public async Task Mediator_PichackFailedResponse()
        {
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest() { SayadId = "2096000001060526", CancelDate = "13980905231556", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson());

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest() { SayadId = "2096000001060525", CancelDate = "13980905231557", CancelDescription = "جهت اصلاح مبلغ", Canceller = new PureCanceller() { IdCode = "10500004421", ShahabId = "2000010500004424", IdType = 2 }, CancellerAgent = new PureCancellerAgent() { IdCode = "2991095652", ShahabId = "1000002991095656", IdType = 1 } }.ToJson());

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

