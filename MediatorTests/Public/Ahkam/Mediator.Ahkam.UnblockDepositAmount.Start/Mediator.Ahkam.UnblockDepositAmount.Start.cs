using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ahkam.UnblockDepositAmount.Start
{
    public class Mediator : MediatorInitializer<global::Mediator.Ahkam.UnblockDepositAmount.Start.Mediator>
    {
        [Fact]
        public async Task Mediator_InvalidOrganization_unsuccessErrorCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :3 , 
	                            ""AccountNumber"" :""390570000112010000002001"", 
	                            ""PersonType"":2 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""-----------18772"",
	                            ""IsReal"" :true}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_InvalidIban_uncuccessErrorCode0()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :2 , 
	                            ""AccountNumber"" :""3905700001120100000020"", 
	                            ""PersonType"":2 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""1234567890123456"",
	                            ""IsReal"" :true}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :3", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_InvalidBlockLetterNumber_UnsuccessErrorCode0()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :2 , 
	                            ""AccountNumber"" :""390570000112010000002001"", 
	                            ""PersonType"":2 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""-----------18772"",
	                            ""IsReal"" :true}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :2", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_FakeResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :2 , 
	                            ""AccountNumber"" :""390570000112010000002001"", 
	                            ""PersonType"":2 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""1877212345678998"",
	                            ""IsReal"" :false}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(string.IsNullOrEmpty(DispatcherMessage.EndPointResponse));
        }
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :2 , 
	                            ""AccountNumber"" :""390570000112010000002001"", 
	                            ""PersonType"":2 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""1234567890123456"",
	                            ""IsReal"" :true}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var extraValue = DispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");


            Assert.True(DispatcherMessage.EndPointResponse == null);
            Assert.Contains("IR390570000112010000002001", extraValue);

        }
    }
}
