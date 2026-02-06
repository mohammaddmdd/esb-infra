using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.RequestModelBuilder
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
                InvoiceId = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.StringMaker.Get(),
                RedirectUri = RandomGenerator.StringMaker.Get(),
                Token = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
