using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.UnlockCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.UnlockCheque.Mediator>
    {
        public static IEnumerable<object[]> _testData;
        static FlowTest()
        {
            _testData = new List<object[]>
            {
                new object[]{@"{ ""SayadId"": """", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", """": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": """", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": """", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": """" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": """", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": """", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": """", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101590"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""1398100110150000"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219000"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""83709800000006860000"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""11"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""1100115"", ""CashierBankCode"": ""1"", }"},
                new object[]{@"{ ""SayadId"": ""8370980000000686"", ""Holders"": [ { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" } ], ""ChequeCarrier"": { ""ShahabId"": ""3000001006423219"", ""IdCode"": ""0079865321"", ""IdType"": ""1"" },  ""RequestDate"": ""13981001101500"", ""CashierBranchCode"": ""110011"", ""CashierBankCode"": ""11"", }"},  
            };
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
        public async Task Mediator_HttpStatusOk_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = string.Empty;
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