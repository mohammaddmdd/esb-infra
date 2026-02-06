using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Chakad.InquiryBranchFile.Shared;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Results;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;
using Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.ResponseModelBuilder;

using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.InquiryBranchFile.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_ChakadSuccessResponseModel_SuccessResult()
        {

            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { InquiryBranchFileConsts.RequestTraceId, new[] { RandomGenerator.StringMaker.GetNumeric(10) } } };
            DispatcherMessage.EndPointResponse = $@"{{
                        ""{Faker.Name.Last() + ".pdf"}"": ""{Faker.Lorem.Sentence(100)}"",
                    }}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            //actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedValidationModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_HasReturnedCheque(InputTest inputTest)
        {
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { InquiryBranchFileConsts.RequestTraceId, new[] { RandomGenerator.StringMaker.GetNumeric(10) } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("accountOwners[0].shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("shahabId"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("accountOwners[0].idType"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("idType"));
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_InvalidSubmittedData(InputTest inputTest)
        {
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { InquiryBranchFileConsts.RequestTraceId, new[] { RandomGenerator.StringMaker.GetNumeric(10) } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);


            // Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.Equal(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            
        }
       
    }
}
