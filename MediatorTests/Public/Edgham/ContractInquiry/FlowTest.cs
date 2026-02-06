using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Edgham.ContractInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.In.Edgham.ContractInquiry.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[] {@"{""contractNumber"":""0082543021"",""contractBranchCode"":"""",""bankName"":""""}"},
            new object[] {@"{""contractNumber"":"""",""contractBranchCode"":"""",""bankName"":""KOWSAR""}"},
            new object[] {@"{""contractNumber"":""0082543021"",""contractBranchCode"":"""",""bankName"":""SEPAH""}"}
        };

        [Fact]
        public async Task Mediator_ValidData_IsSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""contractNumber"":""0082543021"",
    ""contractBranchCode"":null,
    ""bankName"":""KOWSAR""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
    ""uid"":""3b2597d0-c9c9-3290-9fea-2e4d66b2168b"",
    ""description"":""عملیات با موفقیت انجام شد"",
    ""statusCode"":""SUCCESSFUL"",
    ""bankExclusiveStatusCode"":null,
    ""bankExclusiveStatusName"":null,
    ""time"":""2021-07-07T13:55:10.305+0000"",
    ""data"": [
        {
            ""dueDate"":""2021-07-07T13:55:10.305+0000"",
            ""installmentAmount"":""123"",
            ""installmentRatioFromOrigin"":""456"",
            ""installmentRatioFromCommission"":""789"",
            ""delay"":""101112"",
            ""paidAmount"":""131415"",
            ""paymentDate"":""2021-07-07T13:55:10.305+0000""
        }
    ]
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidDataWhenServiceError_IsNotSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""contractNumber"":""0082543021"",
    ""contractBranchCode"":null,
    ""bankName"":""KOWSAR""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
    ""uid"":""3b2597d0-c9c9-3290-9fea-2e4d66b2168b"",
    ""description"":"""",
    ""statusCode"":""SERVICE_ERROR"",
    ""bankExclusiveStatusCode"":null,
    ""bankExclusiveStatusName"":null,
    ""time"":""2021-07-07T13:55:10.305+0000"",
    ""data"": null
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1197", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
