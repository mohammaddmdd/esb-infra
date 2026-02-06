using ServiceBus.ApiGateway.BTM.Helpers;
using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cms.CreditCard.InsertCreditTransactionRequest.Builder.RequestModelBuilder.ExceptionProperties;

namespace Test.Unit.Mediators.Cms.CreditCard.InsertCreditTransactionRequest
{
    public class MediateInFlow : MediatorInitializer<Mediator.Cms.InsertCreditTransactionRequest.Mediator>
    {
        [Theory]
        [MemberData(nameof(TransactionRefNumber.InvalidModel), MemberType = typeof(TransactionRefNumber))]
        public async Task MediateInFlow_GenerateInvalidTransactionRefNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
