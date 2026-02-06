using Mediator.Ex.Pod.InquiryPodAccount.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.RequestModelBuilder
{
    public class AllPropertyEmpty: BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.OnePrarameterIsMandatory.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c => string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.CellphoneNumber)}",c => string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.DepositNumber)}",c => string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.NationalCode )}",c => string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.Sheba)}",c => string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.UserId)}",c => string.Empty)
                    })),
                };

                return theoryData;
            }
        }
    }
}
