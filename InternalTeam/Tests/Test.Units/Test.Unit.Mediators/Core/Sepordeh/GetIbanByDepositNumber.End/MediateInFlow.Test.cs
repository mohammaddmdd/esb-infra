using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Core.Sepordeh.GetIbanByDepositNumber.End.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.GetIbanByDepositNumber.End
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.GetIbanByDepositNumber.End.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
        }

        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            var inquiryPodAccount = new PodResponseModel { IsSuccess = true, Message = RandomGenerator.StringMaker.Get(),ResultData=new ResultData { PodAccount=new PodAccount { Sheba=RandomGenerator.StringMaker.Get()} }, RsCode = RandomGenerator.IntegerMaker.Get() };

            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT", inquiryPodAccount.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(inquiryPodAccount.RsCode.ToSafeString(), actual.GetJsonPropValue("RsCode").ToSafeString());
            Assert.Equal(inquiryPodAccount.ResultData.PodAccount.Sheba.ToSafeString(), actual.GetJsonPropValue("Iban").ToSafeString());
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_InValidData_UnSuccess()
        {
            var inquiryPodAccount = new PodResponseModel { IsSuccess = false, Message = RandomGenerator.StringMaker.Get(), RsCode = RandomGenerator.IntegerMaker.Get() };
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT", inquiryPodAccount.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(inquiryPodAccount.RsCode.ToSafeString(), actual.GetJsonPropValue("RsCode").ToSafeString());
            Assert.Equal("application/json", DispatcherMessage.ContentType);

        }
    }
}
