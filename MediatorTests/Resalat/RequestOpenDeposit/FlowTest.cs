using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.RequestOpenDeposit
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.RequestOpenDeposit.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""HamyarCode"":""300"", 
	                            ""DepositTypeCode"":""2222"",
	                            ""Amount"":""1000"",
	                            ""Deposit"":""1.1.9.8"",
	                            ""ProjectCode"":""2222"",
	                            ""CustomerNumbers"":[""1"",""2957311""]}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>(); 
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK; 
            DispatcherMessage.EndPointResponse= @"{""requestVersion"":310047,""serialNumber"":""2008 / 25779""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestVersion", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }

        [Fact]
        public async Task Mediator_InvalidData_Error()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""HamyarCode"":""301"", 
	                            ""DepositTypeCode"":""2222"",
	                            ""Amount"":""1000"",
	                            ""Deposit"":""1.1.9.8"",
	                            ""ProjectCode"":""2222"",
	                            ""CustomerNumbers"":[""1"",""2957311""]}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":12008,""Message"":""راهنمای مورد نظر یافت نشد.""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1914", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
