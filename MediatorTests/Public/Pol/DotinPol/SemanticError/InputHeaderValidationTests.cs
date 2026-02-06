using System.Collections.Generic;
using UnitTest.Infrastructure;
using Xunit;
using System.Threading.Tasks;
using FluentAssertions;
using MediatorTests.Public.Pol.DotinPol.SemanticError.Helpers;
using System.Text;

namespace MediatorTests.Public.Pol.DotinPol.SemanticError
{
    public class InputHeaderValidationTests : MediatorInitializer<Mediator.Pol.PolSemanticError.Mediator>
    {
        [Theory]
        [InlineData("x-tx-id")]
        [InlineData("x-creditor-bic")]
        [InlineData("x-debtor-bic")]
        public async Task If_Required_Headers_Not_Set_It_Should_Async(string headerName)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("x-ip-date-time-gregorian", new string[] { "2021-04-14T13:56:30" });
            DispatcherMessage.RequestHeaders.Add("x-ip-date-time-solar", new string[] { "1400-01-25T13:56:30" });

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(RequestModelBuilder.BuildValidXml());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse.Should().Contain("StatusCode\":400");
        }

    }
}
