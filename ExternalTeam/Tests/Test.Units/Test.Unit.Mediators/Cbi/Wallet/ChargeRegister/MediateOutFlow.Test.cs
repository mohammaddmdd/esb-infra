using Xunit;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Mediator.Ex.Wallet.ChargeRegister.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Wallet.ChargeRegister.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();

            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("Wallet", "0", 4129, 0);
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("Wallet", "10202", 4129, 0);
            var expected = ResultTest.Create(message, null);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
    }
}
