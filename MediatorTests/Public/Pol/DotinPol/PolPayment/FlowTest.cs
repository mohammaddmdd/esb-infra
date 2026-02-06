using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolPayment.Mediator>
    {
        [Theory]
        [InlineData("syntax-error")]
        [InlineData("semantic-error")]
        [InlineData("notification")]
        [InlineData("pacs.008")]
        [InlineData("pacs.004")]
        [InlineData("pacs.002")]
        public async Task Mediator_Success(string messageType)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-message-type",new string[]{ messageType } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-14T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RequestEntranceDateTime", (IDictionary<string, object>)DispatcherMessage.GetExtraValues());
        }

        [Theory]
        [InlineData("semantic-errorr", "2021-04-14T13:56:30")]
        [InlineData("notifications", "2021-04-14T13:56:30")]
        [InlineData("pacs.00", "")]
        [InlineData("", "2021-04-14T13:56:30")]
        [InlineData("", "")]
        public async Task Mediator_InvalidHeaders(string messageType, string gregorianDate)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-message-type",new string[]{ messageType } },
                {"x-ip-date-time-gregorian",new string[]{ gregorianDate } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));           
        }
    }
}
