using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.IsProductAvailable
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrIsProductAvailable.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                            'ProductId': 12
                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                               <s:Header>
                                  <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                     <u:Timestamp u:Id=""_0"">
                                        <u:Created>2020-11-19T11:20:21.724Z</u:Created>
                                        <u:Expires>2020-11-19T11:25:21.724Z</u:Expires>
                                     </u:Timestamp>
                                  </o:Security>
                               </s:Header>
                               <s:Body>
                                  <IsProductAvailableResponse xmlns=""http://tempuri.org/"">
                                     <IsProductAvailableResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                        <a:IsAvailable>true</a:IsAvailable>
                                        <a:ResultCode>0</a:ResultCode>
                                        <a:StatusCode>1</a:StatusCode>
                                     </IsProductAvailableResult>
                                  </IsProductAvailableResponse>
                               </s:Body>
                            </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidProductId_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
