using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.ChequeUnblock
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.ChequeUnblock.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
          (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public static IEnumerable<object[]> TestData;

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""SayadId"": ""{parameters[0]}"",
                        ""UnblockerAgent"": {{
                        ""ShahabId"": ""{parameters[1]}"",
                        ""IdCode"": ""{parameters[2]}"",
                        ""IdType"": {parameters[3]}
                        }},
                        ""Unblocker"": {{
                        ""ShahabId"": ""{parameters[4]}"",
                        ""IdCode"": ""{parameters[5]}"",
                        ""IdType"": {parameters[6]}
                        }},
                        ""RequestDate"": ""{parameters[7]}"",
                        ""LetterNumber"": ""{parameters[8]}"",
                        ""LetterDate"": ""{parameters[9]}""
                      }}";
        }

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //sayadId,UnblockerAgent.ShahabId,UnblockerAgent.IdCode,UnblockerAgent.IdType,Unblocker.ShahabId,Unblocker.IdCode,Unblocker.IdType,RequestDate,LetterNumber,LetterDate

                //sayadId
                new object[] {GenerateDataModel("", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "13981119") },
                new object[] {GenerateDataModel("837090080000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "13981119") },

                //UnblockerAgent.ShahabId
                new object[] {GenerateDataModel("8370980000000688", "100000033773333337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "13981119") },


                //UnblockerAgent.IdCode
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "", "1", "2000000337733338", "337733338","2", "13980913103900","", "13981119") },

                //UnblockerAgent.IdType
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "", "2000000337733338", "337733338","2", "13980913103900","", "13981119") },

                //Unblocker.ShahabId
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "200000031137733338", "337733338","2", "13980913103900","", "13981119") },

                //Unblocker.IdCode
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "","2", "13980913103900","", "13981119") },

                //Unblocker.IdType
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","", "13980913103900","", "13981119") },

                //RequestDate
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "","", "13981119") },
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "139809131039a0","", "13981119") },
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "139809131039","", "13981119") },
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13981313103900","", "13981119") },

                //LetterNumber
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","123", "13981119") },

                //LetterDate
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "1398111900") },
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "1398111a") },
                new object[] {GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338","2", "13980913103900","", "13981419") },
            };
        }

        #region BadRequest

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_throwException(string testData)
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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


        #endregion


        #region HeaderValidate

        [Fact]
        public async Task Mediator_Validate_AuthHeader()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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


            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338", "2", "13980913103900", "", "13981119"));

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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338", "2", "13980913103900", "", "13981119"));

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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338", "2", "13980913103900", "", "13981119"));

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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338", "2", "13980913103900", "", "13981119"));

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
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.ChequeUnblock");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000688", "1000000337733337", "337733337", "1", "2000000337733338", "337733338", "2", "13980913103900", "", "13981119"));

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

