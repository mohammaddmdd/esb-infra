using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.PayInvoiceByCredit.Models;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                InvoiceId = RandomGenerator.StringMaker.Get(),
                DelegatorId = RandomGenerator.ListMaker.GetString(3).ToArray(),
                DelegationHash= RandomGenerator.ListMaker.GetString(3).ToArray(),
                ForceDelegation=RandomGenerator.StringMaker.Get(),
                Wallet= "PODLAND_WALLET",
                Token=RandomGenerator.StringMaker.Get()
            };
        }
    }
}