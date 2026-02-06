using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models;
using Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models;
using System;
using Test.Unit.Shared.Resources;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht
{
    public class MediateInFlowTest :MediatorInitializer<Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Fact]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow()
        {                        
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);            
                 
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
                        
            var expected = OutputRequestTest.Create(DispatcherMessage.ApiOptions["Ex-Samtak-Username"],DispatcherMessage.ApiOptions["Ex-Samtak-Password"]);
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        
        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add("Ex-Samtak-Username", RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add("Ex-Samtak-Password", RandomGenerator.StringMaker.Get());
        }

        #endregion
    }
}
