using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.InquiryArmedForcesPlansScore
{
    public class FlowTest : MediatorInitializer<Mediator.In.Bi.InquiryArmedForcesPlansScore.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""PlanCode"":"""",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}"},
            new object[] { @"{""PlanCode"":""5"",""CustomerNumber"":""1037601"",""DepositNumber"":""""}"},
           };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithInvalidDepositNumber_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PlanCode"":""5"",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                    ""Report"": [
                                                    {
                                                    ""FROM_DATE"": ""0"",
                                                    ""TO_DATE"": ""0"",
                                                    ""LAST_DEPOSIT_STATUS_ID"": ""0"",
                                                    ""LAST_DEPOSIT_STATUS"": "" "",
                                                    ""PERCENT"": ""0"",
                                                    ""WAITING_TERM"": ""0"",
                                                    ""LOAN_TYPE"": "" "",
                                                    ""LOAN_NAME"": "" "",
                                                    ""LOAN_RATE"": "" "",
                                                    ""RETURN_TERM"": ""0"",
                                                    ""TRANSFER_SCORE"": ""0"",
                                                    ""SCORE"": ""0"",
                                                    ""Is_Checked_branch"": ""0"",
                                                    ""ERROR_CODE"": ""1"",
                                                    ""ERROR_DESC"": ""کد طرح نامعتبر است""
                                                    }
                                                    ]
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ErrorCode : 1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PlanCode"":""5"",""CustomerNumber"":""1037601"",""DepositNumber"":""390.9012.1037601.1""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                    ""Report"": [
                                                     { ""FROM_DATE"": ""14000505"", ""TO_DATE"": ""14000505"", ""LAST_DEPOSIT_STATUS_ID"": ""18"", ""LAST_DEPOSIT_STATUS"": ""باز"", ""PERCENT"": ""0"", ""WAITING_TERM"": ""0"", ""LOAN_TYPE"": "" "", ""LOAN_NAME"": "" "", ""LOAN_RATE"": "" "", ""RETURN_TERM"": ""0"", ""TRANSFER_SCORE"": ""0"", ""SCORE"": ""450000000"", ""Is_Checked_branch"": ""1"", ""ERROR_CODE"": ""0"", ""ERROR_DESC"": ""موفق"" }
                                                    ]
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ErrorCode : 0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
