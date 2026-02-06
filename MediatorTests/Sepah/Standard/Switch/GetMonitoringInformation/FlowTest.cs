using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;



namespace MediatorTests.Sepah.Standard.Switch.GetMonitoringInformation
{
    public class FlowTest : MediatorInitializer<Mediator.In.Switch.GetMonitoringInformation.Mediator>
    {
        [Fact]
        public async Task Mediator_ReturnSuccessfullResult()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""responseCode"":""100"",""data"":[{""code"":387951,""amount"":null,""dispenser"":""NO_ERROR"",""notea"":0,""noteb"":1648,""notec"":1930,""noted"":0,""description"":""هتل تاج محل - بانک"",""state"":""IN_SERIVCE"",""connection"":2,""paperj"":""1"",""knifej"":null,""printheadj"":""1"",""ribbonj"":""1"",""tot_journal"":""0"",""paperp"":""2"",""knifep"":""1"",""printheadp"":""1"",""ribbonp"":""1"",""tot_paper"":""0"",""device_stajournal"":null,""device_stapaper"":""0"",""error_severitycassettea"":""0"",""error_severitycassetteb"":""0"",""error_severitycassettec"":""0"",""error_severitycassetted"":""0"",""locatin_a"":""OUT"",""locatin_b"":""IN"",""locatin_c"":""IN"",""locatin_d"":""OUT"",""device_sta_a"":null,""device_sta_b"":null,""device_sta_c"":null,""device_sta_d"":null}],""totalCount"":null}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ReturnUnSuccessfullResult()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
{""responseCode"":""2002"",""data"":null,""totalCount"":null}
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
