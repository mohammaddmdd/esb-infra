using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.Transfer
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.TransferCheque.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
        (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public static IEnumerable<object[]> TestData;
        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                            ""holder"":
                                {{
                                    ""shahabId"": ""{parameters[0]}"",
                                    ""idCode"": ""{parameters[1]}"",
                                    ""idType"": {parameters[2]}
                                }},
                            ""receivers"": [
                                {{
                                    ""name"": ""{parameters[3]}"",
                                    ""shahabId"": ""{parameters[4]}"",
                                    ""idCode"": ""{parameters[5]}"",
                                    ""idType"": {parameters[6]}
                                }}
                            ],
                            ""signers"": [
                                {{
                                    {{
                                        ""name"": ""{parameters[7]}"",
                                        ""shahabId"": ""{parameters[8]}"",
                                        ""idCode"": ""{parameters[9]}"",
                                        ""idType"": {parameters[10]}
                                    }},
                                    ""legalStamp"": ""{parameters[11]}"",
                                }}
                            ],
                            ""sayadId"": ""{parameters[12]}"",
                            ""acceptTransfer"": ""{parameters[13]}"",
                            ""giveBack"": ""{parameters[14]}"",
                            ""description"": ""{parameters[15]}"",
                            ""toIban"": ""{parameters[16]}"",
                            ""reason"": ""{parameters[17]}""
                        }}";
        }
        static FlowTest()
        {
            TestData = new List<object[]>
                    {
                        //holders[0].shahabId,holders[0].idCode,holders[0].idType,
                        //receivers[0].name,receivers[0].shahabId,receivers[0].idCode,receivers[0].idType,
                        //signers[0].name,signers[0].shahabId,signers[0].idCode,signers[0].idType,signers[0].legalStamp,
                        //sayadId,acceptTransfer,giveBack,description,tolban,reason 
                        //Valid
                        //new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                       //holders[0].shahabId
                        new object[] {GenerateDataModel(" ", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                        new object[] {GenerateDataModel("10000053998960102", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                
                        //holders[0].idCode
                        new object[] {GenerateDataModel("1000005399896010", " ","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                
                        //holders[0].idType
                        new object[] {GenerateDataModel("1000005399896010", "5399896011"," ", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                
                        //receivers[0].name
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " ", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //receivers[0].shahabId
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "20000105000044", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //receivers[0].idCode
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", " ", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //receivers[0].idType
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", " ", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //signers[0].name
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", " ", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //signers[0].shahabId
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", " ", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "100000539989601011111", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //signers[0].idCode
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", " ", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //signers[0].idType
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", " ", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //signers[0].legalStamp
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", " ", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "123", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //sayadId
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", " ", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526666", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //acceptTransfer
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", " ", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "111", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //giveBack
                        //new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "111", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001") },

                        //description
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", "", "IR520570020102000142136001") },

                        //toIban
                        new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001111") }

                        ////reason
                        //new object[] {GenerateDataModel("1000005399896010", "5399896011","1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001","111111") }
                };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_ThrowException(string testData)
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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

            //DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("1000005399896010", "5399896011", "1", " مسکن مهر مخابرات چابها ر", "2000010500004424", "10500004421", "2", " حسين دوست محمدي", "1000002991095656", "2991095652", "1", "زمان احمدی", "1000005399896010", "5399896011", "1", "0", "1873000001060526", "1", "0", " مسکن مهر مخابرات چابها ر ", "IR520570020102000142136001"));

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""

    }");
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @$"{{
                                                        ""RsCode"": ""1"",
                                                        ""IsSuccess"": true,
                                                        ""Message"": ""عملیات با موفقیت انجام شد"",
                                                        ""ResultCode"": ""1""
                                                        }}";
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains(@"RsCode: 1", response);
        }

        [Fact]
        public async Task Mediator_ValidData_PichakSuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""}");
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                 {"requestTraceId",new []{ "1234567" } }
                };

            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @$"{{
                                                    ""resultCode"": ""1""
                                                    }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:1234567", response);
        }

        [Fact]
        public async Task Mediator_ValidDataWithGiveBack1_PichakSuccessResponse()
        {
            var callerTerminalName = "internetBank";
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

            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                     ""sayadId"": ""8040000001095009"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""1"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""}");
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                 {"requestTraceId",new []{ "1234567" } }
                };

            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @$"{{
                                                    ""resultCode"": ""1""
                                                    }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"RequestTraceId:1234567", response);
        }

        [Fact]
        public async Task Mediator_BadData_PichackFailedResponse()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""

    }");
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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""

    }");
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

        #region HeaderValidate
        [Fact]
        public async Task Mediator_Validate_AuthHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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


            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""

    }");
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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.TransferCheque");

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


            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                                    ""sayadId"": ""1873000001060526"",
                                                                     ""holder"": {
                                                                                    ""idCode"": ""5399896011"",
                                                                     ""shahabId"": ""1000005399896010"",
                                                                     ""idType"": ""1""
                                                                     },
                                                                     ""receivers"": [
                                                                     {
                                                                                    ""name"": "" مسکن مهر مخابرات چابها ر"",
                                                                     ""idCode"": ""10500004421"",
                                                                     ""shahabId"": ""2000010500004424"",
                                                                     ""idType"": ""2""
                                                                     },
                                                                     {
                                                                                    ""name"": "" حسين دوست محمدي"",
                                                                     ""idCode"": ""2991095652"",
                                                                     ""shahabId"": ""1000002991095656"",
                                                                     ""idType"": ""1""
                                                                     }
                                                                     ],
                                                                     ""signers"": [
                                                                     {
                                                                                    ""signer"": {
                                                                                        ""name"": ""زمان احمدی"",
                                                                    ""idCode"": ""5399896011"",
                                                                    ""shahabId"": ""1000005399896010"",
                                                                    ""idType"": ""1""
                                                                                        },
                                                                     ""legalStamp"": ""0""
                                                                     }
                                                                     ],
                                                                     ""toIban"": ""IR520570020102000142136001"",
                                                                     ""acceptTransfer"": ""1"",
                                                                     ""GiveBack"": ""0"",
                                                                     ""description"": "" مسکن مهر مخابرات چابها ر ""

    }");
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
    }
}
