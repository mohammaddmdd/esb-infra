using ServiceBus.ApiGateway.BTM.Helpers;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Models;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Shared;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.Seporde.NotRegisterDepositInfo.SabteAsnadGetBankCertInfo.GetBankCertInfoOrder
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Mediator>
    {

        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                { "Accept-Version", new string[] { "9" } }
            };

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

    }
}
