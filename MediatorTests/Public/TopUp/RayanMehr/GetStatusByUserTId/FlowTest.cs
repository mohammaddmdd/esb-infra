using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.GetStatusByUserTId
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrGetStatusByUserTId.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                            'UserTId': '1'
                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetStatusByOptionalMerchantDataResponse xmlns=""http://tempuri.org/"">
                            <GetStatusByOptionalMerchantDataResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                <a:OperationTransactionId>QohiF7teaJGPkNxNisFg</a:OperationTransactionId>
                                <a:ResultCode>0</a:ResultCode><a:StatusCode>1</a:StatusCode>
                                <a:TransactionId>3</a:TransactionId>
                                <a:TransactionResultCode>0</a:TransactionResultCode>
                                <a:TransactionStatusCode>1</a:TransactionStatusCode>
                                </GetStatusByOptionalMerchantDataResult></GetStatusByOptionalMerchantDataResponse>
                        </s:Body>
                    </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvaliUserTId_1038()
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
