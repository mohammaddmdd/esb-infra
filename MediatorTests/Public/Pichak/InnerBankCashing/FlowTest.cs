using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.InnerBankCashing
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.InnerBankCashing.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""sayadId"": ""{parameters[0]}"",
                        ""serialNo"": ""{parameters[1]}"",
                        ""fromIban"": ""{parameters[2]}"",
                        ""cashingAmount"": {parameters[3]},
                        ""cashingDueDate"": ""{parameters[4]}"",
                        ""chequeType"": {parameters[5]},
                        ""chequeMedia"": {parameters[6]},
                        ""requestDate"": ""{parameters[7]}"",
                        ""holders"": [
                            {{
                                ""shahabId"": ""{parameters[8]}"",
                                ""idCode"": ""{parameters[9]}"",
                                ""idType"": {parameters[10]}
                            }}
                        ],
                        ""holderIban"": ""{parameters[11]}"",
                        ""bounceCheque"": {parameters[12]},
                        ""chequeCarrier"": {{
                            ""shahabId"": ""{parameters[13]}"",
                            ""idCode"": ""{parameters[14]}"",
                            ""idType"": {parameters[15]}
                        }},
                        ""bankCashingResult"": {parameters[16]},
                        ""cashierBankCode"": ""{parameters[17]}"",
                        ""cashierBranchCode"": ""{parameters[18]}""
                    }}";
        }

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //sayadId,serialNo,fromIban,cashingAmount,cashingDueDate,chequeType,chequeMedia,requestDate,holders[0].shahabId,holders[0].idCode,holders[0].idType,holderIban,bounceCheque,chequeCarrier[0].shahabId,chequeCarrier[0].idCode,chequeCarrier[0].idType,bankCashingResult,cashierBankCode,cashierBranchCode
               
                //sayadId
                new object[] {GenerateDataModel("", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("837098000000000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445","0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //serialNo
                new object[] {GenerateDataModel("8370980000000686", "", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "023256580000000000000000000000000000", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //fromIban
                new object[] {GenerateDataModel("8370980000000686", "02325658", "", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "111", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //cashingAmount
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "10000000000000000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},

                //cashingDueDate
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "139811192000", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981911", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "a1398111", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //chequeType
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "10", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //chequeMedia
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},                //requestDate
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "20", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},                //requestDate
                
                //requestDate
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "1398092612150001", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "1398092612150a", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13982609121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //holders[0].shahabId
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "300000100642321900", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //holders[0].idCode
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //holders[0].idType
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //holderIban                
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR92016000000000071789144555", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //bounceCheque
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "15", "3000001006423219", "0079865321", "1", "3", "11", "1100115")},
                
                //chequeCarrier[0].shahabId
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "300000100642321900000", "0079865321", "1", "3", "11", "1100115")},
                
                //chequeCarrier[0].idCode
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445","0", "3000001006423219", "", "1", "3", "11", "1100115")},
                
                //chequeCarrier[0].idType
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "", "3", "11", "1100115")},
                
                //bankCashingResult
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "", "11", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "15", "11", "1100115")},

                //cashierBankCode
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "", "1100115")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "1", "1100115")},
                
                //cashierBranchCode
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "")},
                new object[] {GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1")}
            };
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "PichakSignHeaderPayload");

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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "PichakSignHeaderPayload");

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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "PichakSignHeaderPayload");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
             {"requestTraceId",new []{ "123456" } }
             };

            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @$"{{
                                                    ""resultCashing"": true,
                                                    ""cashingConflictList"": [
                                                        {{
                                                        ""errorCode"": ""CC102"",
                                                        ""errorMessage"": ""amount of this cheque is not valid""
                                                        }},
                                                        {{
                                                        ""errorCode"": ""CC119"",
                                                        ""errorMessage"": ""bank code is invalid""
                                                        }},
                                                        {{
                                                        ""errorCode"": ""CC104"",
                                                        ""errorMessage"": ""Serial No is not valid""
                                                        }}
                                                        ]
                                                    }}";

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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "PichakSignHeaderPayload");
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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateDataModel("8370980000000686", "02325658", "IR250160000000000712589439", "3000", "13981119", "2", "1", "13980926121500", "3000001006423219", "0079865321", "1", "IR920160000000000717891445", "0", "3000001006423219", "0079865321", "1", "3", "11", "1100115"));

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "PichakSignHeaderPayload");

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
