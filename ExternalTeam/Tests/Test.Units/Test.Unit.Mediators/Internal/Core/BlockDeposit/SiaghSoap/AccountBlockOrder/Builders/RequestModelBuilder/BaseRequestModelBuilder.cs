using Mediator.Ex.In.Ahkam.AccountBlock.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };
                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {            
            return new InputRequest()
            {
                Organization = RandomGenerator.IntegerMaker.Get(1, 2).ToString(),
                LetterNumber = RandomGenerator.StringMaker.GetNumeric(16),                
                AccountNumber = "530570000102000002010004",
                PersonCode = RandomGenerator.StringMaker.GetNumeric(6),
                PersonType = RandomGenerator.IntegerMaker.Get(1, 4).ToString(),
                BlockAmount = RandomGenerator.IntegerMaker.Get(1, 100000),
                IsReal =false,
                DueDate = PersianDateTimeHelper.Now.AddDays(2).ToString("yyyy/MM/dd")
            };
        }
    }
}
