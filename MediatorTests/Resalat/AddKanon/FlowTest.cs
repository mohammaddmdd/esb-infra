using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.AddKanon
{
  public  class FlowTest : MediatorInitializer<global::Mediator.Hamyari.AddKanon.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""KanonCode"":""3001"",
	                                ""DeskCode"":""300"",	
	                                ""TrendCode"":""12"",	
	                                ""SupervisorCode"":""1"",	
	                                ""KanonName"":""تست دولوپ""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>(); 
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK; 
            await Mediator.MediateOutFlow (DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.EndPointResponse.Replace('"', ' ').Contains("RsCode :1", StringComparison.InvariantCulture)); 

        }
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""KanonCode"":""3001"",
	                                ""DeskCode"":""300"",	
	                                ""TrendCode"":""12"",	
	                                ""SupervisorCode"":""1"",	
	                                ""KanonName"":""تست دولوپ""}");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":12014,""Message"":""این کانون قبلا به میز کار 300 اختصاص داده شده است.""}"; 
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.EndPointResponse.Replace('"', ' ').Contains("300 اختصاص", StringComparison.InvariantCulture));

        }


    }
}
