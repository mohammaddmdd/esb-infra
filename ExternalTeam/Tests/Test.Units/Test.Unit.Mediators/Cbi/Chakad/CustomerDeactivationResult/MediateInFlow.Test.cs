using Mediator.Ex.Chakad.CustomerDeactivation.Result.Models;
using Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels;
using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.CustomerDeactivation.Result.Mediator>
    {

        [Fact]
        public async Task MediateInFlow_GenerateInvalidData_ThrowsException()
        {
            {
                try
                {
                    var response = $@"{RandomGenerator.StringMaker.Get()}";
                    DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response);
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }
                catch (Exception ex)
                {
                    await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                    var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                    Assert.False(actual.IsSuccess);
                    Assert.Equal("application/json", DispatcherMessage.ContentType);
                }
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateStatusNotOk_ThrowsException()
        {
            {
                try
                {
                    var response = BaseResponseModelBuilder.NotOkStatus();
                    DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }
                catch (Exception ex)
                {
                    await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                    var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                    Assert.False(actual.IsSuccess);
                    Assert.Equal("application/json", DispatcherMessage.ContentType);
                }
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateUnsuccessResult_Unsuccess()
        {

            var response = BaseResponseModelBuilder.Unsuccess();
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
            Assert.False(actual.IsSuccess);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.False(DispatcherMessage.FlowState);
            Assert.Equal(HttpStatusCode.BadRequest, DispatcherMessage.StatusCode);

        }
        [Fact]
        public async Task MediateInFlow_GenerateEmptyResult_Unsuccess()
        {
            try
            {
                var response = BaseResponseModelBuilder.EmptyResult();
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateSuccessResult_Success(InputTest inputTest)
        {
            var response = BaseResponseModelBuilder.SuccessResult();
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
            DispatcherMessage.ApiOptions.Add("BankId", RandomGenerator.StringMaker.GetNumeric(3));
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            var actualBodyBytes = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.CHAKAD.DEACTIVATION").JsonDeserialize<Result>();           
            var body = response.Body.JsonDeserialize<ResponseTest>().ResultData.First();
            CustomerResultTest customer = null;
            OrganizationResultTest organization = null;
            customer = CustomerResultTest.Create(body);
            var bankId = DispatcherMessage.ApiOptions["BankId"];
            var inputRequestOrder = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            var expectedBodyBytes = ResultTest.Create(customer, organization, inputRequestOrder, bankId);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);            
        }
        [Fact]
        public async Task MediateInFlow_GenerateUncompleteCustomer_unSuccess()
        {
            try
            {
                var response = BaseResponseModelBuilder.SuccessResultUncompleteCustomer();
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }

    }
}
