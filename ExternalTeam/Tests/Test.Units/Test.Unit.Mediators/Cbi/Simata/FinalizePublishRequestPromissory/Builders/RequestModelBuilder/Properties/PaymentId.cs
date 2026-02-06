using System.Collections.Generic;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.RequestModelBuilder.Properties
{
    public class PaymentId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PaymentId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PaymentId)}",c => null)
                    })),
                };
                return theoryData;
            }
        }       
    }
}
