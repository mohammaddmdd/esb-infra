using Mediator.IPG.ThidPartyPayment;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ipg.GetCardInformation
{
    public class FlowTest : MediatorInitializer<global::Mediator.IpgApi.GetCardInformation.Mediator>
    {
    }
}
