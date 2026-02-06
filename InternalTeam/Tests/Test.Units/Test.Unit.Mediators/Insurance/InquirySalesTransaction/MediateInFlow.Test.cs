using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Insurance.InquirySalesTransaction.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Insurance.InquirySalesTransaction.Builders.RequestModelBuilder.Properties;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Insurance.InquirySalesTransaction
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Insurance.InquirySalesTransaction.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeData();
        }


        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidDataTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidTransactionIdFormat), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidTransactionIdFormat_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.InvalidTransactionNumber.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                
            }
        }


        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            InputTest inputTest = BaseRequestModelBuilder.SuccessModel;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
 
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            var actualTransactionId = DispatcherMessage.DbRequest.Parameters.FirstOrDefault().Value;
            Assert.Equal(actualTransactionId, inputTest.RequestBody.GetJsonStrPropValue("TransactionId"));
            Assert.Equal(DispatcherMessage.DbRequest.MaxRetryCount, DispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoMaxRetryCount"].ToSafeInt());
            Assert.Equal(DispatcherMessage.DbRequest.ConnectionName, DispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoConnectionName"]);
            Assert.Equal(DispatcherMessage.DbRequest.TimeOut, DispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoTimeOutCommand"].ToSafeInt());
            Assert.Equal(DispatcherMessage.DbRequest.DbKind, DispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoDbKind"]);
            Assert.Equal(DispatcherMessage.DbRequest.UseSingletonConnection, DispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoUseSingletonConnection"].ToSafeBool());

        }




        #region PrivateMethods

        private void InitializeData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "In-Insurance-GetTrxInfoConnectionName",RandomGenerator.DoubleMaker.Get().ToSafeString()},
                { "In-Insurance-GetTrxInfoTimeOutCommand",RandomGenerator.DoubleMaker.Get().ToSafeString()},
                { "In-Insurance-GetTrxInfoMaxRetryCount",RandomGenerator.DoubleMaker.Get().ToSafeString()},
                { "In-Insurance-GetTrxInfoDbKind",RandomGenerator.DoubleMaker.Get().ToSafeString()},
                { "In-Insurance-GetTrxInfoUseSingletonConnection",RandomGenerator.DoubleMaker.Get().ToSafeString()},

             };
        }
   

        
        #endregion
    }
}
