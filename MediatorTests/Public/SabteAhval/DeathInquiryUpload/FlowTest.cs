using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.SabteAhval.DeathInquiryUpload
{
    public class FlowTest : MediatorInitializer<Mediator.SabteAhval.DeathInquiryUpload.Mediator>
    {
        [Fact]
        public void DeathInquiryUpload_oneDayQuery_Success()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                'FileName' :'test1','index':1,'Data':'1398080113980801'}");

            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);

            DispatcherMessage.EndPointResponse = @"<env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                                                    <env:Header/>
                                                    <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>
                                                    <m:uploadResponse xmlns:m='http://web'>
                                                    <result xsi:type='xsd:string'/>
                                                    </m:uploadResponse>
                                                    </env:Body>
                                                    </env:Envelope>";

            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();

            Assert.Contains("true", DispatcherMessage.EndPointResponse);

        }
        [Fact]
        public void DeathInquiryUpload_OneDayQuery_Unsccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                'FileName' :'test1','index':1,'Data':'1398080113980801'}");

            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);

            DispatcherMessage.EndPointResponse = @"<env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                                                    <env:Header/>
                                                    <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>
                                                    <m:uploadResponse xmlns:m='http://web'>
                                                    <result xsi:type='xsd:string'>Invalid username/password.</result>
                                                     </m:uploadResponse>
                                                    </env:Body>
                                                    </env:Envelope>";


            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            }).Wait();
            Assert.Contains("0", DispatcherMessage.EndPointResponse);
        }
        [Fact]
        public void DeathInquiryUpload_OneDayQuery_UnccessfulException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                'FileName' :'test1','index':1,'Data':'1398080113980801'}");

            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);

            DispatcherMessage.EndPointResponse = @"<env:Envelope xmlns:env='http://schemas.xmlsoap.org/soap/envelope/' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:soapenc='http://schemas.xmlsoap.org/soap/encoding/' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                                                    <env:Header/>
                                                    <env:Body env:encodingStyle='http://schemas.xmlsoap.org/soap/encoding/'>

                                                    </env:Body>
                                                    </env:Envelope>";

            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            }).Wait();
            Assert.Contains("false", DispatcherMessage.EndPointResponse);
        }
    }
}
