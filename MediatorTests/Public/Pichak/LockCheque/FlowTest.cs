using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.LockCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.LockCheque.Mediator>
    {
        public static IEnumerable<object[]> _testData;
        static FlowTest()
        {
            _testData = new List<object[]>
            {
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686000", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "30000010", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "301006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR25016000000000071258943900", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981519", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "", "14000221143459", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143480", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "", "1", "1100115", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115000", "11", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11000", "2", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "", "1", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1000", "2233652") },
                new object[]{GenerateDataModel("8370980000000686", "IR920160000000000717891445", "3000001006423219", "0079865321", "1", "3000001006423219", "0079865321", "1", "IR250160000000000712589439", "3000", "13981119", "14000221143459", "1", "1100115", "11", "2", "1", "") },
            };
        }

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""SayadId"": ""{parameters[0]}"",
                        ""HolderIban"": ""{parameters[1]}"",
                        ""Holders"": [
                            {{
                                ""ShahabId"": ""{parameters[2]}"",
                                ""IdCode"": ""{parameters[3]}"",
                                ""IdType"": ""{parameters[4]}""
                            }}
                        ],
                        ""ChequeCarrier"": {{
                            ""ShahabId"": ""{parameters[5]}"",
                            ""IdCode"": ""{parameters[6]}"",
                            ""IdType"": ""{parameters[7]}""
                        }},
                        ""FromIban"": ""{parameters[8]}"",
                        ""CashingAmount"": ""{parameters[9]}"",
                        ""CashingDueDate"": ""{parameters[10]}"",
                        ""RequestDate"": ""{parameters[11]}"",
                        ""BounceCheque"": {int.Parse(parameters[12])},
                        ""CashierBranchCode"": ""{parameters[13]}"",
                        ""CashierBankCode"": ""{parameters[14]}"",
                        ""ChequeType"": ""{parameters[15]}"",
                        ""ChequeMedia"": ""{parameters[16]}"",
                        ""SerialNo"": ""{parameters[17]}""
                    }}";
        }


        [Theory]
        [MemberData(nameof(_testData))]
        public async Task Mediator_InvalidData(string testData)
        {          
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_HttpStatusOk_ResultCashingFalse_NonEmptyConflictList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                       ""resultCashing"": false,
                                                       ""conflictList"": [
                                                           {
                                                               ""errorCode"": ""CC102"",
                                                               ""errorMessage"": ""amount of this cheque is not valid""
                                                           },
                                                           {
                                                               ""errorCode"": ""CC119"",
                                                               ""errorMessage"": ""bank code is invalid""
                                                           },
                                                           {
                                                               ""errorCode"": ""CC104"",
                                                               ""errorMessage"": ""Serial No is not valid""
                                                           }
                                                       ]
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_HttpStatusOk_ResultCashingTrue_NullConflictList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                       ""resultCashing"": true,
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_HttpStatusOk_ResultCashingTrue_EmptyConflictList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                       ""resultCashing"": true,
                                                       ""conflictList"": []
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedResponseModel()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                       ""errorCode"": ""ICH104"",
                                                       ""errorMessage"": ""Owner customer has bounced cheque""
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedValidationResponseModel()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                    ""errorMessage"": {
                                                        ""sayadId"": ""Sayad code is not valid"",
                                                        ""shahabId"": ""shahab id is not valid""
                                                    },
                                                    ""errorCode"": ""SYS101""
                                                }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }       
    }
}