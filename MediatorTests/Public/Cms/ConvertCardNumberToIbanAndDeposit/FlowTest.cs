using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ConvertCardNumberToIbanAndDeposit
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.ConvertCardNumberToIbanAndDeposit.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.SetExtraValue("DepositNumber", "1.1051.13542.7");
            DispatcherMessage.SetExtraValue("Iban", "IR580570000110500013542207");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        //[Fact]
        //public async Task Mediator_NoExtraValues_UnSuccess()
        //{
        //    //DispatcherMessage.SetExtraValue("DepositNumber", "");
        //    //DispatcherMessage.SetExtraValue("Iban", "");

        //    await Assert.ThrowsAsync<MediatorException>(async () =>
        //    {
        //        await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    });
        //}


    }
}
