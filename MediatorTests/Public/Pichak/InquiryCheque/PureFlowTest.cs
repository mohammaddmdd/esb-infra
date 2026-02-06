using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.InquiryCheque
{
    public class PureFlowTest : MediatorInitializer<Mediator.Pichak.InquiryCheque.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
         (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public static IEnumerable<object[]> TestData;
        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""sayadId"": ""{parameters[0]}"",
                        ""shahabId"": ""{parameters[1]}"",
                        ""idType"": ""{parameters[2]}"",
                        ""idCode"": ""{parameters[3]}""
                    }}";
        }
        static PureFlowTest()
        {
            TestData = new List<object[]>
            {
                //sayadId,shahabId,idType,idCode
                //ValidData
                //new object[] {GenerateDataModel("2201000001060524", "1000005399896010", "1", "5399896011")},

                //sayadId
                new object[] {GenerateDataModel("", "1000005399896010", "1", "5399896011")},
                new object[] {GenerateDataModel("2201000001060524111111", "1000005399896010", "1", "5399896011")},

                //shahabId
                new object[] {GenerateDataModel("2201000001060524", "", "1", "5399896011")},
                new object[] {GenerateDataModel("2201000001060524", "1000005", "1", "5399896011")},

                //idType
                new object[] {GenerateDataModel("2201000001060524", "1000005399896010", "", "5399896011")},

                //idCode
                new object[] {GenerateDataModel("2201000001060524", "1000005399896010", "1", "")},
            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_ThrowException(string testData)
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "1234567";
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

        [Fact]
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "1234567";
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1000005399896010", "1", "5399896011"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @$"{{
                                                    ""IsSuccess"": true,
                                                    ""RsCode"": ""1"",
                                                    ""Message"": ""عملیات با موفقیت انجام شد""                                        
                                                    }}";

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode: 1", response);
        }

        [Fact]
        public async Task Mediator_ValidData_PichakSuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");

            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "1234567";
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1000005399896010", "1", "5399896011"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "1234567" } }
            };

            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @"{
                                                        ""sayadId"": ""2201000001060524"",
                                                        ""branchCode"": ""5702017"",
                                                        ""bankCode"": ""57"",
                                                        ""amount"": ""1000000000020"",
                                                        ""dueDate"": ""13980725"",
                                                        ""description"": "" توضیحات چک "",
                                                        ""serialNo"": ""0010203"",
                                                        ""seriesNo"": ""1500"",
                                                        ""fromIban"": ""IR520570020102000142136001"",
                                                        ""reason"": ""POSA"",
                                                        ""currency"": ""1"",
                                                        ""chequeStatus"": ""1"",
                                                        ""chequeType"": ""1"",
                                                        ""chequeMedia"": ""1"",
                                                        ""blockStatus"": ""0"",
                                                        ""guaranteeStatus"": ""1"",
                                                        ""locked"": ""0"",
                                                        ""holders"": [
                                                                        {
                                                                        ""idCode"": ""5399896011"",
                                                                        ""idType"": ""1"",
                                                                        ""name"": ""زمان احمدی ""
                                                                        }
                                                                     ],
                                                        ""signers"": [
                                                                       {
                                                                        ""name"": ""حسين دوست محمدي "",
                                                                        ""legalStamp"": ""0""
                                                                       }
                                                        ],
                                                        ""lockerBankCode"": """",
                                                        ""lockerBranchCode"": """"
                                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:1234567", response);
        }

        [Fact]
        public async Task Mediator_BadData_PichackFailedResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060529", "1000005399896010", "1", "5399896011"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                 {"requestTraceId",new []{ "1234567" } }
                 };
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""errorCode"": ""ICH104"",""errorMessage"": ""Owner customer has bounced cheque""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:2036", response);
            Assert.Contains(@"RequestTraceId:1234567", response);
        }

        [Fact]
        public async Task Mediator_InvalidData_PichackFailedValidation()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("22010000010", "1000005399896010", "1", "5399896011"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                 {"requestTraceId",new []{ "1234567" } }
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
            Assert.Contains(@"RequestTraceId:1234567", response);
        }
    }
}
