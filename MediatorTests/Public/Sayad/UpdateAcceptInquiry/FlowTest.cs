using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayad.UpdateAcceptInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Sayad.UpdateAcceptInquiry.Mediator>
    {
        private const string ValidData = @"{
                ""RequestCode"":""1013-1234567"",
                ""InquiryTypeCode"":""200""}";
        private const string InvalidRequestCode = @"{
                ""RequestCode"":""1013-12345670000000000000000000000000000000000000"",
                ""InquiryTypeCode"":""200""}";
        private const string InvalidInquiryTypeCode = @"{
                ""RequestCode"":""1013-1234567"",
                ""InquiryTypeCode"":""2005""}";
        private const string EmptyRequestCode = @"{
                ""RequestCode"":"",
                ""InquiryTypeCode"":""200""}";
        private const string EmptyInquiryTypeCode = @"{
                ""RequestCode"":""1013-1234567"",
                ""InquiryTypeCode"":""}";
       

        public static IEnumerable<object[]> InvalidData  = new List<object[]>()
        {
            new object[]{InvalidRequestCode},
            new object[]{InvalidInquiryTypeCode},
            new object[]{EmptyRequestCode},
            new object[]{EmptyInquiryTypeCode},
            new object[]{ValidData},

        };

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidRequestData_ThrowException_1038(string requestData)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestData); 
            DispatcherMessage.Client.OrganizationCodes = new List<string>(){"1013"};

          await  Assert.ThrowsAsync<MediatorException>(async () =>
              {
                  await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService); 
              }); 

        }
    }
}
