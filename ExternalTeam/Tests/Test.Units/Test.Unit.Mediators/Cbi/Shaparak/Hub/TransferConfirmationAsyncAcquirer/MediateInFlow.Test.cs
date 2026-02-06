using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Mock;
using ServiceBus.ApiGateway.Core.Business.Cache;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Mediator> 
    {        
        [Theory]
        [MemberData(nameof(TransactionIdInputModels.InvalidModels), MemberType = typeof(TransactionIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ShaparakTIDInputModels.InvalidModels), MemberType = typeof(ShaparakTIDInputModels))]
        public async Task MediateInFlow_GenerateInvalidShaparakTID_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInputModels.InvalidModels), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);        

        [Theory]
        [MemberData(nameof(RegistrationDateInputModels.ValidModels), MemberType = typeof(RegistrationDateInputModels))]
        public async Task MediateInFlow_GenerateInvalidRegistrationDate_Success(InputTest inputTest) => await CreateSuccess(inputTest);


        #region PrivateMethods
        
        private async Task CreateUnSuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task CreateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);                       
        }

        #endregion  
    }
}
