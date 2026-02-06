using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayad.GetChequeBookStatusByInquiryCode
{
   public class FlowTest : MediatorInitializer<Mediator.Sayad.GetChequeBookStatusByInquiryCode.Mediator>
    {
        private  const  string validRequest = @"{""RequestCode"":""1003-123456789""}"; 
        private  const  string EmptyRequestCode = @"{""RequestCode"":""""}";
        private  const  string InvalidCompanyCode= @"{""RequestCode"":""100325-1234567897""}";
        private const string MoreThan35Char = @"{""RequestCode"":""1003-12345678901234567890123456789012345""}";
        private const string OnePartrequestCode = @"{""RequestCode"":""123456789""}";

        public static  IEnumerable<object[]> InvalidDatas = new List<object[]>()
        {
            new object[]{EmptyRequestCode}, 
            new object[]{InvalidCompanyCode},
            new object[]{MoreThan35Char},
            new object[]{OnePartrequestCode},
        };

        [Theory]
        [MemberData(nameof(InvalidDatas))]
        public async Task Mediator_InvalidRequest_throwException1038(string input)
        {
            DispatcherMessage.Client.OrganizationCodes = new List<string>(){"1003"};
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

          await  Assert.ThrowsAsync<MediatorException>(async () =>
              {
                  await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService); 
              }); 
        }
    }
}
