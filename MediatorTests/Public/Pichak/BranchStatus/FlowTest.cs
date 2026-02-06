using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.BranchStatus
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.BranchStatus.Mediator>
    {
        [Theory]
        [InlineData("", "IR920160000000000717891492", "useridKarbar12", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "", "useridKarbar12", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492", "", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492", "useridKarbar12", "", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492", "useridKarbar12", "userIdBoss12", 300, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492", "useridKarbar12", "userIdBoss12", 3, "")]
        [InlineData("83709800000006880000", "IR920160000000000717891492", "useridKarbar12", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492000", "useridKarbar12", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]
        [InlineData("8370980000000688", "IR920160000000000717891492", "useridKarbar12", "userIdBoss12", 3, "بر اساس اشتباه کاربر")]       
        public async Task Mediator_InvalidData(string sayadId, string fromIban, string branchUserId1, string branchUserId2, int newStatus, string description)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""SayadId"": ""{sayadId}"",
                                                                        ""FromIban"": ""{fromIban}"",
                                                                        ""BranchUserId1"": ""{branchUserId1}"",
                                                                        ""BranchUserId2"": ""{branchUserId2}"",
                                                                        ""NewStatus"": {newStatus},
                                                                        ""Description"": ""{description}""
                                                                    }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_HttpStatusNoContent_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = string.Empty;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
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
                                                        ""errorCode"": ""SYS101"",
                                                        ""errorMessage"": {
                                                                    ""revoker.idType"": ""must not be empty"",
                                                                    ""Revoker.shahabId"": ""shahab id is not valid""
                                                        }
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
