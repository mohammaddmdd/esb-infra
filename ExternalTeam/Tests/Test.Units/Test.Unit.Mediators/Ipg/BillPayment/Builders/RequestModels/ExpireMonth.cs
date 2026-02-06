using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ipg.BillPayment.Models;
using Xunit;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Ipg.BillPayment.Builders.RequestModels
{
    public class ExpireMonth : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                  

                    InputTest.Set(new [] { RsCodeResource.ExpMonthIsInvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.ExpireMonth)}", c => RandomGenerator.StringMaker.GetNumeric(1))
                    })),

                    InputTest.Set(new [] { RsCodeResource.ExpMonthIsInvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.ExpireMonth)}", c => RandomGenerator.StringMaker.GetNumeric(3))
                    })),
                };

                return theoryData;
            }
        }       
    }
}
