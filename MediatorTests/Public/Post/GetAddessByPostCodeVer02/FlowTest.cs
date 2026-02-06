using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Post
{
    public class FlowTest : MediatorInitializer<Mediator.Post.GetAddessByPostCodeVer02.Mediator>
    {
        public Mediator.Post.GetToken.Mediator TokenMediator =>
    (Mediator.Post.GetToken.Mediator)Activator.CreateInstance(typeof(Mediator.Post.GetToken.Mediator));


        [Fact]
        public async Task GetToken_new_Success()
        {
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{ ""access_token"":"" unit test string generated base64 token"" , 
                  ""token_type"":""bearer"" , ""expires_in"": 1200  }";
            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("PostServiceToken")));
        }

        [Fact]
        public async Task GetToken_inRedisDb_Success()
        {
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(!string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("PostServiceToken")));
        }

        [Fact]
        public async Task GetToken_new_Failed()
        {
            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{ ""error"":""401"", ""error_description"": ""کد تایید منقضی شده است.""  }";
            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("کد تایید منقضی شده", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        /// post mediator 
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":123,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
   ""ResCode"": 0,
  ""ResMsg"":""موفق"",
    ""Data"":[
{
   ""ClientRowID"": 122,
   ""Postcode"": ""1634864331"",
   ""Succ"": true,
   ""Result"": {
       ""TraceID"": 445400576,
       ""ErrorCode"": 0,
       ""Province"": "" 16 تهران - منطقه"",
       ""TownShip"" : ""تهران"",
       ""Zone"":""مركزي"",
       ""Village"": """",
       ""LocalityType"" : ""شهر"",
       ""LocalityName"" : ""تهران"",
       ""LocalityCode"": 99999,
       ""SubLocality"" :""رسالت"",
       ""Street"" : ""خيابان كرمان"",
      ""Street2"" :"" خيابان شهيد برادران اردستاني"",
      ""HouseNumber"": 44.0,
      ""Floor"" : ""سوم"",
      ""SideFloor"": ""9"",
      ""BuildingName"" : ""ساختمان ميلاد نور"",
      ""Description"" :""بلوك شمالي"",
      ""PostCode"": ""1634864331""
        },
     ""Errors"": null}]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_DuplicateClientRow_throwException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":122,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_Failed()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":123,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                             ""Issuccess"":false,
                             ""ResCode"":-6,
                            ""ResMsg"":""داده های ارسالی معتبر نمیباشد"",
                             ""Data"": null}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Message : داده های ارسالی معتبر", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidResponse_throwsException()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":123,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                             ""Issuccess"":false,
                             ""ResCode"":null,
                            ""ResMsg"":""داده های ارسالی معتبر نمیباشد"",
                             ""Data"": null}";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }

        [Fact]
        public async Task Mediator_TokenExpires_Success()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.MediatorNamespaces = new System.Collections.Generic.List<string> { "Mediator.Post.GetToken", "Mediator.Post.GetAddessByPostCodeVer02" };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":123,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Message"": ""Authorization hasbeen denied for this request"",}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.MediatorIndex == 0);
        }



        [Fact]
        public async Task Mediator_ValidData_FailedWithData()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientBatchID"":31,
                             ""Postcodes"":[
                             {""ClientRowID"":122,""PostCode"":""1634864331""},
                             {""ClientRowID"":123,""PostCode"":""1634864341""}]}");
            DispatcherMessage.SetExtraValue("PostServiceToken", "bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""ResCode"": 12,
    ""ResMsg"": ""ناموفق"",
    ""Data"": [
        {
            ""ClientRowID"": 1233213,
            ""Postcode"": ""1634864321"",
            ""Succ"": false,
            ""Result"": null,
            ""Errors"": [
                {
                    ""ErrorCode"": 9040,
                    ""ErrorMessage"": ""خطای سرویس دهنده: کد پستی یافت نشد""
                }]}]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Message : ناموفق", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }



    }
}
