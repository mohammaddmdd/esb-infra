using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.Ipg.IssueLoanPrimaryAmountInvoice.Builders.RequestModelBuilder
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
                SubjectInvoiceId = RandomGenerator.StringMaker.GetNumeric(8),
                ContractId = RandomGenerator.StringMaker.Get(),
                PrimaryAmount = RandomGenerator.StringMaker.GetNumeric(4),
                AssuranceNumber = RandomGenerator.ListMaker.GetString(4)
            };
        }
    }
}
