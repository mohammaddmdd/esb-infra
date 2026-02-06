using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.AddHamyarQarzolhasne
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.AddHamyarQarzolhasne.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""deskCode"": ""300"",
                                        ""hamyarCode"": ""3001"",
                                        ""hamyarName"": ""همیارقرض الحسنه""}");

            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>(); 
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = "8562451";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.ContentType = "text/plain; charset=utf-8";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_DuplicateData_UnSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""deskCode"": ""300"",
                                        ""hamyarCode"": ""3001"",
                                        ""hamyarName"": ""همیارقرض الحسنه""}");
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":12007,""Message"":"" این راهنما / همیار قرض‌الحسنه با این کد قبلا در این میزکار تعریف شده.""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
