using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.DeadCustomerDepositInfo.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = ResponseModelBuilder.OutFlowInvalidDataFailed;

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.False(DispatcherMessage.FlowState);
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = ResponseModelBuilder.OutFlowValidDataSuccess;

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            DispatcherMessage.MediatorNamespaces[0] = "Mediator.In.Core.DeadCustomerDepositInfo";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var responseDeadCustomerDepositInfo = DispatcherMessage.GetExtraValue<string>($"Response-Mediator.In.Core.DeadCustomerDepositInfo".ToUpper());
            Assert.NotEmpty(responseDeadCustomerDepositInfo);
            Assert.True(DispatcherMessage.FlowState);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
    }
}
