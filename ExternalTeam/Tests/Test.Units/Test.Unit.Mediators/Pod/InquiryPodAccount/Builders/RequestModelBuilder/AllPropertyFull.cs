using Mediator.Ex.Pod.InquiryPodAccount.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.RequestModelBuilder
{
    public class AllPropertyFull : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NumberOfParametersExeeded.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c =>  RandomGenerator.StringMaker.Get(10)),
                         DestructionSetting.Set($"{nameof(InputRequest.CellphoneNumber)}",c =>  RandomGenerator.StringMaker.Get(10)),
                         DestructionSetting.Set($"{nameof(InputRequest.DepositNumber)}",c =>  RandomGenerator.StringMaker.Get(10)),
                         DestructionSetting.Set($"{nameof(InputRequest.NationalCode)}",c =>  RandomGenerator.StringMaker.Get(10)),
                         DestructionSetting.Set($"{nameof(InputRequest.Sheba)}",c =>  RandomGenerator.StringMaker.Get(10)),
                         DestructionSetting.Set($"{nameof(InputRequest.UserId)}",c =>  RandomGenerator.StringMaker.Get(10)),

                    })),
                };

                return theoryData;
            }
        }
    }
}
