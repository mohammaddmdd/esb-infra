using MediatorTests.Public.Pol.DotinPol.SemanticError.Helpers;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using FluentAssertions;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.SemanticError
{

    public class FlowTes : MediatorInitializer<Mediator.Pol.PolSemanticError.Mediator>
    {

        [Fact]
        public async Task Given_Requeste_Xml_Is_Valid_Then_It_Pssed_To_Inflow_Then_EndpointModel_Should_Has_all_Extracted_Values()
        {
            PrereqiuisitProvider.Set(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(RequestModelBuilder.BuildValidXml());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var numberOfPropertiesShouldSendToCms = 43;
            DispatcherMessage.EndPointModel.QueryStrings.Count.Should().Be(numberOfPropertiesShouldSendToCms);

        }
    }
}
