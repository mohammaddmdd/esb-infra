using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayad.UpdateChequeSerial
{
    public class FlowTest : MediatorInitializer<Mediator.Sayad.UpdateChequeSerial.Mediator>
    {
        private const string ValidData = @"{
""RequestCode"":""1013-1234567"",
""InquiryandSerialNoCheques"":[
{""InquirySerial"":""1-7857"", 
""SeriesNO"":""456"", 
""SerialNO"":""12""
}],
""OwnerBranchCode"":""98854""}";
        private const string InvalidCompanyCode = @"{
""RequestCode"":""5163-1234567"",
""InquiryandSerialNoCheques"":[
{""InquirySerial"":""1-7857"", 
""SeriesNO"":""456"", 
""SerialNO"":""12""
}],
""OwnerBranchCode"":""98854""}";
        private const string EmptySerialInquiry = @"{
""RequestCode"":""1013-1234567"",
""InquiryandSerialNoCheques"":[
{""InquirySerial"":"""", 
""SeriesNO"":""456"", 
""SerialNO"":""12""
}],
""OwnerBranchCode"":""98854""}";
        private const string RequestCodeMoreThan35Char = @"{
""RequestCode"":""1013-123456789012345678901234567890123456"",
""InquiryandSerialNoCheques"":[
{""InquirySerial"":""1-7857"", 
""SeriesNO"":""456"", 
""SerialNO"":""12""
}],
""OwnerBranchCode"":""98854""}";
        private const string EmptyOwnerBranchCode = @"{
""RequestCode"":""1013-1234567"",
""InquiryandSerialNoCheques"":[
{""InquirySerial"":""1-7857"", 
""SeriesNO"":""456"", 
""SerialNO"":""12""
}],
""OwnerBranchCode"":""""}";

        public static  IEnumerable<object[]> InvalidData  = new List<object[]>()
        {
            //new object[]{InvalidCompanyCode},
            //new object[]{EmptySerialInquiry},
            //new object[]{RequestCodeMoreThan35Char},
            //new object[]{EmptyOwnerBranchCode},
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
