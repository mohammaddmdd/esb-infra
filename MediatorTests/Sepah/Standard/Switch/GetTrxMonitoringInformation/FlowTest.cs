using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.Switch.GetTrxMonitoringInformation
{
    public class FlowTest : MediatorInitializer<Mediator.In.Switch.GetTrxMonitoringInformation.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        public Mediator.Switch.Login.Mediator LoginMediator => (Mediator.Switch.Login.Mediator)Activator.CreateInstance(typeof(Mediator.Switch.Login.Mediator));

        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] { @"{""FromDate"": """", ""UntilDate"": ""20210830141000"""},
            new object[] { @"{""FromDate"": ""20210830141000"", ""UntilDate"": """""},
            new object[] { @"{""FromDate"": ""abc"", ""UntilDate"": ""20210830141000"""},
            new object[] { @"{""FromDate"": ""20210830141000"", ""UntilDate"": ""abc"""}
        };

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData100ResponseCode_ReturnSuccessfulResult()
        {
            await LoginMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""FromDate"": ""20210830141000"", ""UntilDate"": ""20210830141000""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                ""responseCode"": ""100"",
                ""data"": [
                    {
                        ""id"": 13142474030,
                        ""destbankid"": 502229,
                        ""auth_amt"": 10000,
                        ""apppan"": null,
                        ""rscode"": null,
                        ""terminal"": 224364,
                        ""received_dt"": 20210830141100,
                        ""ifx_type"": 246,
                        ""branchcode"": ""999"",
                        ""recvbankid"": 502229,
                        ""thirdpartycode00"": null,
                        ""isfully_reversed"": null,
                        ""life_cycle"": 5357166016,
                        ""trnseqcntr"": ""9151""
                    },
                    {
                        ""id"": 13142474042,
                        ""destbankid"": 502229,
                        ""auth_amt"": 0,
                        ""apppan"": null,
                        ""rscode"": ""128"",
                        ""terminal"": 224364,
                        ""received_dt"": 20210830141228,
                        ""ifx_type"": 270,
                        ""branchcode"": ""999"",
                        ""recvbankid"": 502229,
                        ""thirdpartycode00"": null,
                        ""isfully_reversed"": null,
                        ""life_cycle"": 5357166018,
                        ""trnseqcntr"": ""9156""
                    },
                    {
                        ""id"": 13142474044,
                        ""destbankid"": 502229,
                        ""auth_amt"": 0,
                        ""apppan"": null,
                        ""rscode"": ""129"",
                        ""terminal"": 224364,
                        ""received_dt"": 20210830141231,
                        ""ifx_type"": 197,
                        ""branchcode"": ""999"",
                        ""recvbankid"": 502229,
                        ""thirdpartycode00"": null,
                        ""isfully_reversed"": null,
                        ""life_cycle"": 5357166018,
                        ""trnseqcntr"": ""9157""
                    }
                ]
            }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidDataWith7005ResponseCode_ReturnUnsuccessfulResult()
        {
            await LoginMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""FromDate"": ""20210830141000"", ""UntilDate"": ""20210830141000""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{""responseCode"":""7005"",""data"":[""request interval is too short""],""totalCount"":null}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :3184", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
