using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.AcceptCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.AcceptCheque.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
           (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public static IEnumerable<object[]> TestData;
        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""sayadId"": ""{parameters[0]}"",
                        ""accept"": ""{parameters[1]}"",
                        ""acceptDescription"": ""{parameters[2]}"",
                        ""acceptor"":
                            {{
                                ""idCode"": ""{parameters[3]}"",
                                ""shahabId"": ""{parameters[4]}"",
                                ""idType"": {parameters[5]}
                            }},
                        ""acceptDate"": ""{parameters[6]}""
                    }}";
        }
        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //sayadId,accept,acceptDescription,acceptor[0].idCode,acceptor[0].shahabId,acceptor[0].idType,acceptDate

                //sayadId
                new object[] {GenerateDataModel(" ", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556")},
                new object[] {GenerateDataModel("220010000010605241", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556")},

                    //accept
                    new object[] {GenerateDataModel("2201000001060524", " ", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556")},
                    new object[] {GenerateDataModel("2201000001060524", "2", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556")},

                    //acceptor[0].idCode
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", " ", "1000005399896010", "1", "13980905231556")},


                    //acceptor[0].shahabId
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", " 134", "1", "13980905231556")},

                    //acceptor[0].idType
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", " ", "13980905231556")},

                    //acceptDate
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", " ")},
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "139809052315")},
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "1398090523150")},
                    new object[] {GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "1398090523155b")}
                };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_ThrowException(string testData)
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        #region HeaderValidate
        [Fact]
        public async Task Mediator_Validate_AuthHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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


            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var any = DispatcherMessage.RequestHeaders.Where(a =>
            {
                var (key, _) = a;
                return key == "Authorization";
            }).Any();

            Assert.True(any);
        }

        [Fact]
        public async Task Mediator_Validate_SignHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var any = DispatcherMessage.RequestHeaders.Where(a =>
            {
                var (key, _) = a;
                return key == "x-jws-signature";
            }).Any();

            Assert.True(any);
        }
        #endregion

        [Fact]
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060524", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "1234567" } }
            };

            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = string.Empty;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:1234567", response);
        }

        [Fact]
        public async Task Mediator_BadData_PichackFailedResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060529", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.AcceptCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("2201000001060529", "1", "تست ESB ", "5399896011", "1000005399896010", "1", "13980905231556"));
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
