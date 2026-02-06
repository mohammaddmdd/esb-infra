using Xunit;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Mediator>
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
        [Fact]
        public async Task MediateInFlow_GenerateSuccessResult_Success()
        {
            var response = BaseResponseModelBuilder.SuccessResult();
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", response.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualBodyBytes = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.CHAKAD.CUSTOMERINQUIRYSTATUS").JsonDeserialize<CustomerInquiryStatusInputRequest>();
            var body = response.Body.JsonDeserialize<BodyResultTest>().ResultData.First();
            var customers = new List<CustomerTest>
            {
                CustomerTest.Create(body)
            };
            var expectedBodyBytes = CustomerInquiryStatusInputRequestTest.Create(customers);
            var compareResult = ObjectComparer.Compare(actualBodyBytes.Customers.First(), expectedBodyBytes.Customers.First());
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
