using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.AddHamyar
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.AddHamyar.Mediator>
    {
        [Fact]
        public async  Task Mediator_validData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""KanonCode"":""00"",
	                                ""DeskCode"":""300"",	
	                                ""hamyarCode"": ""202022"",   
	                                ""hamyarName"": ""تست دولوپ""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.ContentType = "text/plain; charset=utf-8";
            DispatcherMessage.EndPointResponse = "4672417604"; 

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("4672417604", DispatcherMessage.EndPointResponse);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_DuplicateData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""KanonCode"":""00"",
	                                ""DeskCode"":""300"",	
	                                ""hamyarCode"": ""202022"",   
	                                ""hamyarName"": ""تست دولوپ""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""IsSuccess"":false,""RsCode"":0,""Message"":"" این راهنما / همیار قرض‌الحسنه با این کد قبلا در این میزکار تعریف شده.""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }

}
