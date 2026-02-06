using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.BTM.GetTransactionStatus
{
    public class FlowTests : MediatorInitializer<Mediator.BTM.GetTransactionStatus.Mediator>
    {
        [Fact]
        public async Task Mediator_InvaliTId_Exception()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""UID"":""C5163-Ea96beffc804b43beb586-2788""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        //[Fact]
        //public async Task Mediator_ValiTId_Success()
        //{
        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""UID"":""C5163-Ea96beffc804b43beb586fcd94df182c4-2788""}");

        //    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        //    Assert.Contains("RsCode : 1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        //}

    }
}
