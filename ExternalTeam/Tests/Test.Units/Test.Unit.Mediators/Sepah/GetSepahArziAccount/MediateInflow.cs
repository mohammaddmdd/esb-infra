using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Sepah.GetSepahArziAccount
{
    public class MediateInflow : MediatorInitializer<Mediator.Ex.Sepah.GetSepahArziAccount.Mediator>
    {
        public MediateInflow()
        {
            DispatcherMessage.MediatorNamespaces.Clear();
            DispatcherMessage.MediatorNamespaces.Add("MEDIATOR.EX.SEPAH.GETSEPAHARZIACCOUNT");
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountNumber_ThrowsException()
        {
            try
            {                
                DispatcherMessage.ApiOptions.Add("SepahApiKey", "456u89hGTPNSWrthaq234");
                //DispatcherMessage.RequestHeaders["SepahApiKey"] = new[] { sepahApiKey };

                var response = "{\"AccountNum\":\"5305700001020000020100044\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SEPAH.GETSEPAHARZIACCOUNT", response);

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(1038, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
